namespace OpenSteamTool.Injector.Services;

/// <summary>
/// Lua 脚本管理服务
/// </summary>
public static class LuaManager
{
    /// <summary>
    /// Lua 脚本在 Steam 中的目标目录
    /// </summary>
    public static string GetLuaDirectory(string steamPath) =>
        Path.Combine(steamPath, "config", "stplug-in");

    /// <summary>
    /// 确保 Lua 目录存在
    /// </summary>
    public static string EnsureLuaDirectory(string steamPath)
    {
        var luaDir = GetLuaDirectory(steamPath);
        Directory.CreateDirectory(luaDir);
        return luaDir;
    }

    /// <summary>
    /// 确保指定的 Lua 目录存在（接受绝对路径）
    /// </summary>
    public static string EnsureLuaDirectoryByPath(string luaDir)
    {
        Directory.CreateDirectory(luaDir);
        return luaDir;
    }

    /// <summary>
    /// 获取 Steam Lua 目录中所有 Lua 脚本
    /// </summary>
    public static List<LuaScriptInfo> GetInstalledScripts(string steamPath)
    {
        var luaDir = GetLuaDirectory(steamPath);
        if (!Directory.Exists(luaDir))
            return [];

        return Directory.GetFiles(luaDir, "*.lua")
            .Select(f => new LuaScriptInfo(
                FileName: Path.GetFileName(f),
                FullPath: f,
                SizeBytes: new FileInfo(f).Length,
                LastModified: File.GetLastWriteTime(f)
            ))
            .OrderBy(s => s.FileName, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    /// <summary>
    /// 从本地目录导入 Lua 脚本
    /// </summary>
    public static List<(string FileName, bool Success, string? Error)> ImportScripts(
        IEnumerable<string> sourceFiles, string steamPath, bool overwrite = true)
    {
        var results = new List<(string, bool, string?)>();
        var targetDir = EnsureLuaDirectory(steamPath);

        foreach (var sourceFile in sourceFiles)
        {
            var fileName = Path.GetFileName(sourceFile);
            var targetFile = Path.Combine(targetDir, fileName);

            try
            {
                if (File.Exists(targetFile) && !overwrite)
                {
                    results.Add((fileName, false, "已存在且未启用覆盖"));
                    continue;
                }

                File.Copy(sourceFile, targetFile, overwrite);
                results.Add((fileName, true, null));
            }
            catch (Exception ex)
            {
                results.Add((fileName, false, ex.Message));
            }
        }

        return results;
    }

    /// <summary>
    /// 从本地目录导入 Lua 脚本到指定绝对路径目录
    /// </summary>
    public static List<(string FileName, bool Success, string? Error)> ImportScriptsTo(
        IEnumerable<string> sourceFiles, string luaDir, bool overwrite = true)
    {
        EnsureLuaDirectoryByPath(luaDir);
        var results = new List<(string, bool, string?)>();

        foreach (var sourceFile in sourceFiles)
        {
            var fileName = Path.GetFileName(sourceFile);
            var targetFile = Path.Combine(luaDir, fileName);

            try
            {
                if (File.Exists(targetFile) && !overwrite)
                {
                    results.Add((fileName, false, "已存在且未启用覆盖"));
                    continue;
                }

                File.Copy(sourceFile, targetFile, overwrite);
                results.Add((fileName, true, null));
            }
            catch (Exception ex)
            {
                results.Add((fileName, false, ex.Message));
            }
        }

        return results;
    }

    /// <summary>
    /// 删除指定的 Lua 脚本
    /// </summary>
    public static bool DeleteScript(string steamPath, string fileName)
    {
        var targetFile = Path.Combine(GetLuaDirectory(steamPath), fileName);
        if (!File.Exists(targetFile))
            return false;

        try
        {
            File.Delete(targetFile);
            return true;
        }
        catch
        {
            return false;
        }
    }

    /// <summary>
    /// 创建示例 Lua 脚本内容（仅 AppId + 可选密钥 + token，降级方案）
    /// </summary>
    public static string GenerateSampleScript(int appId, string? depotKey = null, string? token = null)
    {
        var lines = new List<string>();

        if (!string.IsNullOrEmpty(depotKey))
            lines.Add($"addappid({appId}, 0, \"{depotKey}\")");
        else
            lines.Add($"addappid({appId})");

        if (!string.IsNullOrEmpty(token))
            lines.Add($"addtoken({appId}, \"{token}\")");

        return string.Join(Environment.NewLine, lines);
    }

    /// <summary>
    /// 解析 Lua 脚本中的 AppId 配置
    /// </summary>
    public static List<(int AppId, string RawLine)> ParseScriptAppIds(string luaContent)
    {
        var results = new List<(int, string)>();

        // 匹配 addappid(数字) 或 addappid(数字, ...)
        var matches = System.Text.RegularExpressions.Regex.Matches(
            luaContent,
            @"addappid\s*\(\s*(\d+)",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        foreach (System.Text.RegularExpressions.Match match in matches)
        {
            if (int.TryParse(match.Groups[1].Value, out var appId))
            {
                // 找到完整行
                var lineStart = luaContent.LastIndexOf('\n', match.Index);
                if (lineStart < 0) lineStart = 0; else lineStart++;
                var lineEnd = luaContent.IndexOf('\n', match.Index);
                if (lineEnd < 0) lineEnd = luaContent.Length;
                var rawLine = luaContent[lineStart..lineEnd].Trim();

                results.Add((appId, rawLine));
            }
        }

        return results;
    }
}

/// <summary>
/// Lua 脚本信息
/// </summary>
public record LuaScriptInfo(
    string FileName,
    string FullPath,
    long SizeBytes,
    DateTime LastModified)
{
    public string SizeDisplay => SizeBytes >= 1024
        ? $"{SizeBytes / 1024.0:F1} KB"
        : $"{SizeBytes} B";
}
