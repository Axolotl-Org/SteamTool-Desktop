using Microsoft.Win32;

namespace OpenSteamTool.Injector.Services;

/// <summary>
/// Steam 安装检测服务
/// </summary>
public static class SteamDetector
{
    /// <summary>
    /// 通过注册表查找 Steam 安装路径
    /// </summary>
    public static string? FindSteamPathFromRegistry()
    {
        // 定义要检查的注册表基键和子路径
        var checks = new (RegistryKey Base, string SubPath)[]
        {
            (Registry.CurrentUser, @"Software\Valve\Steam"),
            (Registry.LocalMachine, @"Software\Valve\Steam"),
            (Registry.LocalMachine, @"Software\WOW6432Node\Valve\Steam"),
        };

        foreach (var (baseKey, subPath) in checks)
        {
            try
            {
                using var key = baseKey.OpenSubKey(subPath);
                var installPath = key?.GetValue("SteamPath") as string;
                if (!string.IsNullOrEmpty(installPath))
                {
                    installPath = installPath.Replace('/', '\\');
                    if (Directory.Exists(installPath))
                    {
                        var steamExe = Path.Combine(installPath, "steam.exe");
                        if (File.Exists(steamExe))
                        {
                            return installPath;
                        }
                    }
                }
            }
            catch
            {
                // 忽略访问错误
            }
        }

        return null;
    }

    /// <summary>
    /// 检测 Steam 是否已安装
    /// </summary>
    public static bool IsSteamInstalled(out string? steamPath)
    {
        steamPath = FindSteamPathFromRegistry();
        return !string.IsNullOrEmpty(steamPath);
    }

    /// <summary>
    /// 验证指定路径是否为有效的 Steam 安装目录
    /// </summary>
    public static bool ValidateSteamPath(string path)
    {
        if (string.IsNullOrWhiteSpace(path) || !Directory.Exists(path))
            return false;

        var steamExe = Path.Combine(path, "steam.exe");
        var binDir = Path.Combine(path, "bin");
        var configDir = Path.Combine(path, "config");

        return File.Exists(steamExe) && Directory.Exists(binDir) && Directory.Exists(configDir);
    }
}
