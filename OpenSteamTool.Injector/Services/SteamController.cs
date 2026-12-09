using System.Diagnostics;

namespace OpenSteamTool.Injector.Services;

/// <summary>
/// Steam 进程控制服务
/// 
/// Steam 是多进程架构，包含：
///   - steam.exe          主进程
///   - steamwebhelper.exe CEF 子进程（可能多个）
///   - steamservice.exe   Windows 服务进程
///   - steamerrorreporter.exe
/// 
/// 停止 Steam 必须同时杀掉进程树，否则子进程会重新拉起主进程。
/// </summary>
public static class SteamController
{
    /// <summary>
    /// Steam 相关进程名列表
    /// </summary>
    private static readonly string[] SteamProcessNames =
    [
        "steam",
        "steamwebhelper",
        "steamservice",
        "steamerrorreporter",
        "steam_osx",
    ];

    /// <summary>
    /// 检查 Steam 是否正在运行（任意相关进程存在即视为运行中）
    /// </summary>
    public static bool IsSteamRunning()
    {
        try
        {
            foreach (var name in SteamProcessNames)
            {
                if (Process.GetProcessesByName(name).Length > 0)
                    return true;
            }
            return false;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// 获取所有 Steam 相关进程
    /// </summary>
    public static List<Process> GetAllSteamProcesses()
    {
        var result = new List<Process>();
        foreach (var name in SteamProcessNames)
        {
            try
            {
                result.AddRange(Process.GetProcessesByName(name));
            }
            catch
            {
                // 忽略
            }
        }
        return result;
    }

    /// <summary>
    /// 关闭 Steam 进程（优先优雅关闭，失败则强制终止进程树）
    /// </summary>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>是否全部成功终止</returns>
    public static async Task<bool> StopSteamAsync(CancellationToken cancellationToken = default)
    {
        var allProcs = GetAllSteamProcesses();
        if (allProcs.Count == 0)
            return true;

        // 找出主进程（steam.exe）的 PID，用于 taskkill /T
        var mainPids = allProcs
            .Where(p => string.Equals(p.ProcessName, "steam", StringComparison.OrdinalIgnoreCase))
            .Select(p => p.Id)
            .ToList();

        // 第一轮: 优雅关闭（CloseMainWindow）— 给主进程发消息让它正常退出
        foreach (var proc in allProcs)
        {
            try { proc.CloseMainWindow(); }
            catch { /* 忽略 */ }
        }

        // 等待最多 8 秒让优雅关闭生效
        using var gracefulCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        gracefulCts.CancelAfter(TimeSpan.FromSeconds(8));

        while (!gracefulCts.IsCancellationRequested)
        {
            if (!IsSteamRunning())
                return true;

            await Task.Delay(300, gracefulCts.Token);
        }

        // 第二轮: 使用 taskkill /F /T 强制终止进程树（最可靠的方式）
        // /F = force, /T = terminate process tree
        if (mainPids.Count > 0)
        {
            foreach (var pid in mainPids)
            {
                try
                {
                    using var taskkill = new Process();
                    taskkill.StartInfo = new ProcessStartInfo
                    {
                        FileName = "taskkill.exe",
                        Arguments = $"/F /T /PID {pid}",
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        WindowStyle = ProcessWindowStyle.Hidden
                    };
                    taskkill.Start();
                    await taskkill.WaitForExitAsync(cancellationToken);
                }
                catch
                {
                    // taskkill 可能因为进程刚好退出而失败，忽略
                }
            }
        }

        // 第三轮: 用 /IM 按映像名兜底杀剩余进程（处理脱离主进程树的 steamservice 等）
        foreach (var name in SteamProcessNames)
        {
            try
            {
                using var taskkill = new Process();
                taskkill.StartInfo = new ProcessStartInfo
                {
                    FileName = "taskkill.exe",
                    Arguments = $"/F /IM {name}.exe",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    WindowStyle = ProcessWindowStyle.Hidden
                };
                taskkill.Start();
                await taskkill.WaitForExitAsync(cancellationToken);
            }
            catch
            {
                // 忽略
            }
        }

        // 最终等待 & 验证
        await Task.Delay(1000, cancellationToken);
        return !IsSteamRunning();
    }

    /// <summary>
    /// 启动 Steam
    /// </summary>
    public static async Task<bool> StartSteamAsync(string steamPath, CancellationToken cancellationToken = default)
    {
        try
        {
            var steamExe = Path.Combine(steamPath, "steam.exe");
            if (!File.Exists(steamExe))
                return false;

            using var process = new Process();
            process.StartInfo = new ProcessStartInfo
            {
                FileName = steamExe,
                UseShellExecute = true,
                WorkingDirectory = steamPath
            };

            process.Start();

            // 等待 Steam 进程出现（最多 20 秒，Steam 启动较慢）
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            cts.CancelAfter(TimeSpan.FromSeconds(20));

            while (!cts.IsCancellationRequested)
            {
                if (IsSteamRunning())
                    return true;

                await Task.Delay(500, cts.Token);
            }

            return IsSteamRunning();
        }
        catch
        {
            return false;
        }
    }
}
