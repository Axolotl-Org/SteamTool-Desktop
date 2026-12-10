using System.IO.Compression;

namespace OpenSteamTool.Injector.Services;

/// <summary>
/// DLL 注入服务 - 从 ZIP 提取并部署 OpenSteamTool 的 DLL 文件
///
/// 部署规则:
///   1. ZIP 中所有 .dll 文件 → 全部复制到 Steam 根目录
///   2. 如果 bin/ 目录下存在同名 DLL → 也替换 bin/ 下的那份
///      （Steam 在 bin/ 里查找 DLL 进行劫持加载）
///   3. 非 .dll 文件 (.exp, .pdb, .toml 等) 忽略
/// </summary>
public static class DllInjector
{
    /// <summary>
    /// 需要处理的文件扩展名
    /// </summary>
    private static readonly HashSet<string> TargetExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".dll",
    };

    /// <summary>
    /// 部署结果
    /// </summary>
    public class DeployResult
    {
        public bool Success { get; set; }
        public List<string> DeployedFiles { get; set; } = [];
        public List<string> SkippedFiles { get; set; } = [];
        public List<string> Errors { get; set; } = [];

        public string Summary =>
            $"部署成功: {DeployedFiles.Count} 个文件，跳过: {SkippedFiles.Count} 个，错误: {Errors.Count} 个";
    }

    /// <summary>
    /// 从 ZIP 包提取并部署 DLL 文件到 Steam 目录
    /// </summary>
    /// <param name="zipPath">ZIP 文件路径</param>
    /// <param name="steamPath">Steam 安装目录</param>
    /// <param name="forceOverwrite">是否强制覆盖已存在的文件</param>
    /// <returns>部署结果</returns>
    public static DeployResult DeployFromZip(string zipPath, string steamPath, bool forceOverwrite = true)
    {
        var result = new DeployResult();

        if (!File.Exists(zipPath))
        {
            result.Errors.Add($"ZIP 文件不存在: {zipPath}");
            return result;
        }

        if (!Directory.Exists(steamPath))
        {
            result.Errors.Add($"Steam 目录不存在: {steamPath}");
            return result;
        }

        var rootDir = steamPath;
        var binDir = Path.Combine(steamPath, "bin");
        Directory.CreateDirectory(binDir);

        try
        {
            using var zip = ZipFile.OpenRead(zipPath);

            // 收集 ZIP 中的 DLL 文件（按文件名去重，不区分路径）
            var dllEntries = new Dictionary<string, ZipArchiveEntry>(StringComparer.OrdinalIgnoreCase);
            foreach (var entry in zip.Entries)
            {
                var ext = Path.GetExtension(entry.FullName);
                if (!TargetExtensions.Contains(ext)) continue;
                if (string.IsNullOrEmpty(entry.Name)) continue;   // 跳过目录条目

                var fileName = Path.GetFileName(entry.FullName);
                dllEntries.TryAdd(fileName, entry);
            }

            if (dllEntries.Count == 0)
            {
                result.Errors.Add("ZIP 中未找到 .dll 文件");
                return result;
            }

            // 逐个 DLL 部署
            foreach (var (fileName, entry) in dllEntries)
            {
                // 目标 1: Steam 根目录
                var rootTarget = Path.Combine(rootDir, fileName);
                // 目标 2: bin/ 目录（如果存在同名 DLL 则也要替换）
                var binTarget = Path.Combine(binDir, fileName);

                var deployedTo = new List<string>();

                // 部署到根目录
                var ok1 = DeploySingle(entry, fileName, rootTarget, forceOverwrite, result, deployedTo, isPrimary: true);
                if (!ok1) continue;  // 根目录失败就不再试 bin

                // 如果 bin/ 已存在同名 DLL，也替换过去
                if (File.Exists(binTarget))
                {
                    DeploySingle(entry, fileName, binTarget, forceOverwrite, result, deployedTo, isPrimary: false);
                }

                if (deployedTo.Count > 0)
                {
                    var destLabel = deployedTo.Count == 2
                        ? $"{deployedTo[0]} + {deployedTo[1]}"
                        : deployedTo[0];
                    result.DeployedFiles.Add($"{fileName} → {destLabel}");
                }
            }
        }
        catch (Exception ex)
        {
            result.Errors.Add($"读取 ZIP 失败: {ex.Message}");
        }

        result.Success = result.Errors.Count == 0;
        return result;
    }

    /// <summary>
    /// 把单个 ZIP entry 复制到目标文件
    /// </summary>
    /// <param name="entry">ZIP 条目</param>
    /// <param name="fileName">文件名（用于日志）</param>
    /// <param name="targetPath">完整目标路径</param>
    /// <param name="forceOverwrite">是否强制覆盖</param>
    /// <param name="result">结果对象（写 SkippedFiles / Errors）</param>
    /// <param name="deployedTo">成功部署到哪些标签（写 DeployedFiles 汇总用）</param>
    /// <param name="isPrimary">是否为根目录（影响跳过标签）</param>
    /// <returns>true 表示写入成功（或跳过是因为 forceOverwrite=false 且目标已存在）</returns>
    private static bool DeploySingle(
        ZipArchiveEntry entry,
        string fileName,
        string targetPath,
        bool forceOverwrite,
        DeployResult result,
        List<string> deployedTo,
        bool isPrimary)
    {
        // 判断覆盖策略
        if (File.Exists(targetPath) && !forceOverwrite)
        {
            var label = isPrimary ? "根目录" : "bin/";
            result.SkippedFiles.Add($"{fileName} ({label} 已存在，未启用覆盖)");
            return true;
        }

        try
        {
            // 如果目标文件存在，先尝试删除；删不掉就改名成 .old 兜底
            if (File.Exists(targetPath))
            {
                try { File.Delete(targetPath); }
                catch (IOException)
                {
                    try { File.Move(targetPath, targetPath + ".old"); }
                    catch { /* 忽略，后面 File.Create 会失败 */ }
                }
            }

            using var entryStream = entry.Open();
            using var fileStream = File.Create(targetPath);
            entryStream.CopyTo(fileStream);

            deployedTo.Add(isPrimary ? "根目录" : "bin/");
            return true;
        }
        catch (Exception ex)
        {
            var label = isPrimary ? "根目录" : "bin/";
            result.Errors.Add($"{fileName} → {label}: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// 默认的 OpenSteamTool DLL 名称（用于首次运行或无法获取 ZIP 信息时的兜底显示）
    /// </summary>
    private static readonly string[] DefaultDllNames =
    [
        "OpenSteamTool.dll",
        "dwmapi.dll",
        "winmm.dll",
    ];

    /// <summary>
    /// 从 ZIP 包中提取所有 .dll 文件名（去重）
    /// </summary>
    public static List<string> ExtractDllNamesFromZip(string zipPath)
    {
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        if (!File.Exists(zipPath))
            return names.ToList();

        try
        {
            using var zip = ZipFile.OpenRead(zipPath);
            foreach (var entry in zip.Entries)
            {
                var ext = Path.GetExtension(entry.FullName);
                if (string.Equals(ext, ".dll", StringComparison.OrdinalIgnoreCase) && !string.IsNullOrEmpty(entry.Name))
                {
                    names.Add(Path.GetFileName(entry.FullName));
                }
            }
        }
        catch
        {
            // 读取失败时静默忽略
        }

        return names.ToList();
    }

    /// <summary>
    /// 检查指定 DLL 列表的部署状态
    /// 对每个 DLL 同时检查 Steam 根目录和 bin/ 目录
    /// </summary>
    public static Dictionary<string, (bool Root, bool Bin)> CheckDeploymentStatus(string steamPath, IEnumerable<string>? dllNames = null)
    {
        var result = new Dictionary<string, (bool, bool)>(StringComparer.OrdinalIgnoreCase);
        var rootDir = steamPath;
        var binDir = Path.Combine(steamPath, "bin");

        var names = dllNames?.ToList() ?? DefaultDllNames.ToList();

        foreach (var name in names)
        {
            var rootFile = Path.Combine(rootDir, name);
            var binFile = Path.Combine(binDir, name);
            result[name] = (File.Exists(rootFile), File.Exists(binFile));
        }

        return result;
    }
}
