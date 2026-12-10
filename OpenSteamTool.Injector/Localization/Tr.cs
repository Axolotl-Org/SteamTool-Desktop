namespace OpenSteamTool.Injector.Localization;

public enum Lang
{
    Zh,
    En
}

public static class Tr
{
    public static Lang Current { get; private set; } = Lang.Zh;

    public static event Action? LanguageChanged;

    public static void SetLang(Lang lang)
    {
        if (Current != lang)
        {
            Current = lang;
            LanguageChanged?.Invoke();
        }
    }

    private static string T(string zh, string en) => Current == Lang.Zh ? zh : en;

    // === 窗体标题 & Tab ===
    public static string AppTitle => T("OpenSteamTool Injector", "OpenSteamTool Injector");
    public static string TabOverview => T("概览", "Overview");
    public static string TabInject => T("DLL 注入", "DLL Inject");
    public static string TabLua => T("Lua 脚本", "Lua Scripts");
    public static string TabSearch => T("游戏搜索", "Game Search");
    public static string TabInfo => T("下载 & 信息", "Download & Info");

    // === 状态栏 ===
    public static string StatusReady => T("就绪", "Ready");
    public static string StatusDetectingSteam => T("正在检测 Steam 安装...", "Detecting Steam installation...");
    public static string StatusDetectedSteam => T("检测到 Steam: {0}", "Detected Steam: {0}");
    public static string StatusSteamNotFound => T("未检测到 Steam 安装，请手动指定路径或下载安装", "Steam installation not found, please specify path manually or download");
    public static string StatusSteamPathSet => T("Steam 路径已设置: {0}", "Steam path set: {0}");
    public static string StatusRefreshed => T("状态已刷新", "Status refreshed");
    public static string StatusLuaRefreshed => T("Lua 脚本列表已刷新", "Lua script list refreshed");
    public static string StatusLuaDirReset => T("已恢复默认 Lua 目录（Steam/config/lua）", "Restored default Lua directory (Steam/config/lua)");
    public static string StatusLuaDirSet => T("Lua 目录已设置: {0}", "Lua directory set: {0}");
    public static string StatusDeploysDone => T("部署完成！", "Deploy done!");
    public static string StatusDeployErrors => T("部署有错误", "Deploy has errors");
    public static string StatusStoppingSteam => T("正在停止 Steam...", "Stopping Steam...");
    public static string StatusSteamStopped => T("Steam 已停止", "Steam stopped");
    public static string StatusStartFailed => T("启动 Steam 失败", "Failed to start Steam");
    public static string StatusStopFailed => T("停止 Steam 失败", "Failed to stop Steam");
    public static string StatusStartingSteam => T("正在启动 Steam...", "Starting Steam...");
    public static string StatusInjectVerified => T("注入验证完成 ✓", "Injection verified ✓");
    public static string StatusDeployingDll => T("正在部署 DLL 文件...", "Deploying DLL files...");
    public static string StatusSearching => T("正在搜索「{0}」...", "Searching \"{0}\"...");
    public static string StatusSearchDone => T("搜索完成，找到 {0} 个游戏", "Search done, found {0} games");
    public static string StatusSearchFailed => T("搜索失败", "Search failed");
    public static string StatusImportDone => T("导入完成: 成功 {0}，失败 {1}", "Import done: success {0}, failed {1}");
    public static string StatusDeleted => T("已删除: {0}", "Deleted: {0}");
    public static string StatusOpenedEditor => T("已打开编辑器: {0}", "Opened editor: {0}");
    public static string StatusScriptCreated => T("✓ 已创建脚本: {0}", "✓ Created script: {0}");
    public static string StatusFetchingMetadata => T("正在获取 {0} 个游戏的元数据（depots/密钥/token）...", "Fetching metadata for {0} games (depots/keys/tokens)...");

    // === 概览页 ===
    public static string LangLabel => T("语言:", "Language:");
    public static string SteamStatusLabel => T("Steam 状态:", "Steam Status:");
    public static string SteamPathLabel => T("安装路径:", "Install Path:");
    public static string Browse => T("浏览...", "Browse...");
    public static string Apply => T("应用", "Apply");
    public static string GrpDllStatus => T("DLL 部署状态", "DLL Deployment Status");
    public static string RefreshStatus => T("刷新状态", "Refresh Status");

    // === 概览页状态值 ===
    public static string Unknown => T("未知", "Unknown");
    public static string NotDetected => T("未检测", "Not Detected");
    public static string Installed => T("✓ 已安装", "✓ Installed");
    public static string InvalidPath => T("✗ 路径无效", "✗ Invalid Path");
    public static string NotRunning => T("未运行", "Not Running");
    public static string Running => T("● 运行中", "● Running");

    // === DLL 状态标签模板 ===
    public static string DllFmt => T("{0} → 根目录:{1} bin/:{2}", "{0} → Root:{1} bin/:{2}");
    public static string DllNotFound => T("{0} → 未检测", "{0} → Not Detected");
    public static string DllFallbackOst => T("OpenSteamTool.dll → 根目录: 未知", "OpenSteamTool.dll → Root: Unknown");
    public static string DllFallbackDwmapi => T("dwmapi.dll → 根目录 / bin/: 未知", "dwmapi.dll → Root / bin/: Unknown");
    public static string DllFallbackWinmm => T("winmm.dll → 根目录 / bin/: 未知", "winmm.dll → Root / bin/: Unknown");

    // === 注入页 ===
    public static string ZipPathLabel => T("ZIP 包:", "ZIP Package:");
    public static string ForceOverwrite => T("强制覆盖已有文件", "Force Overwrite Existing Files");
    public static string Deploy => T("🚀 部署 DLL", "🚀 Deploy DLL");
    public static string GrpResult => T("部署日志", "Deploy Log");
    public static string GrpControlSteam => T("Steam 控制 & 注入检测", "Steam Control & Inject Check");
    public static string SteamProcessLabel => T("Steam 进程:", "Steam Process:");
    public static string StartSteam => T("启动 Steam", "Start Steam");
    public static string StopSteam => T("停止 Steam", "Stop Steam");
    public static string TestInject => T("🔄 停止并重启 Steam 以验证注入", "🔄 Stop and restart Steam to verify injection");
    public static string Help => T("💬 需要帮助？", "💬 Need Help?");

    // === 注入页日志 ===
    public static string LogStart => T("开始部署...", "Starting deploy...");
    public static string LogZip => T("ZIP: {0}", "ZIP: {0}");
    public static string LogTarget => T("目标 Steam: {0}", "Target Steam: {0}");
    public static string LogCantStop => T("⚠ 无法完全停止 Steam，可能部分文件被锁定", "⚠ Cannot fully stop Steam, some files may be locked");
    public static string LogStopped => T("✓ Steam 已停止", "✓ Steam stopped");
    public static string LogDeployFile => T("✓ 部署: {0}", "✓ Deployed: {0}");
    public static string LogSkipFile => T("⊘ 跳过: {0}", "⊘ Skipped: {0}");
    public static string LogErrorFile => T("✗ 错误: {0}", "✗ Error: {0}");
    public static string LogSummary => T("--- {0} ---", "--- {0} ---");
    public static string LogTestHeader => T("=== 注入验证测试 ===", "=== Injection Verification Test ===");
    public static string LogStep1 => T("步骤 1: 停止 Steam...", "Step 1: Stop Steam...");
    public static string LogStep2 => T("步骤 2: 启动 Steam...", "Step 2: Start Steam...");
    public static string LogWait5s => T("✓ Steam 已启动（等待 5 秒让 DLL 加载）", "✓ Steam started (waiting 5s for DLL load)");
    public static string LogStep3 => T("步骤 3: 检查注入是否成功...", "Step 3: Check if injection succeeded...");
    public static string LogInjectOk => T("✓ Steam 运行中 + DLL 文件已就位", "✓ Steam running + DLL files in place");
    public static string LogInjectHint => T("✓ 注入应该成功！如果 Steam 正常启动，说明 hook 工作正常", "✓ Injection should succeed! If Steam starts normally, the hook works");
    public static string LogSteamNotRunning => T("✗ Steam 没有在运行", "✗ Steam is not running");
    public static string LogDllMissing => T("⚠ Steam 运行中，但 DLL 文件缺失", "⚠ Steam running, but DLL files missing");
    public static string LogStarted => T("✓ Steam 已启动", "✓ Steam started");
    public static string LogStartFailed => T("✗ 启动 Steam 失败", "✗ Failed to start Steam");

    // === Lua 页 ===
    public static string LuaDirLabel => T("Lua 目录:", "Lua Directory:");
    public static string ApplyShort => T("✓ 应用", "✓ Apply");
    public static string Refresh => T("刷新", "Refresh");
    public static string Open => T("打开", "Open");
    public static string GrpScripts => T("已安装脚本", "Installed Scripts");
    public static string GrpQuickAdd => T("快速创建脚本", "Quick Create Script");
    public static string GrpScriptContent => T("脚本内容预览", "Script Content Preview");
    public static string ImportScript => T("📥 导入脚本", "📥 Import Script");
    public static string EditScript => T("✏️ 编辑", "✏️ Edit");
    public static string DeleteScript => T("🗑️ 删除", "🗑️ Delete");
    public static string CreateScript => T("📝 创建脚本", "📝 Create Script");

    // === ListView 列 ===
    public static string ColFileName => T("文件名", "File Name");
    public static string ColSize => T("大小", "Size");
    public static string ColModified => T("修改时间", "Modified");
    public static string ColGameName => T("游戏名称", "Game Name");
    public static string ColPrice => T("价格", "Price");
    public static string ColDeveloper => T("开发商", "Developer");

    // === 搜索页 ===
    public static string SearchKeywordLabel => T("搜索游戏:", "Search Games:");
    public static string Search => T("🔍 搜索", "🔍 Search");
    public static string AllowOverwrite => T("允许覆盖已存在的 AppId 脚本", "Allow Overwrite Existing AppId Scripts");
    public static string GrpSearchResults => T("搜索结果", "Search Results");
    public static string AddSelected => T("➕ 添加选中游戏", "➕ Add Selected Games");
    public static string AddAll => T("📥 批量添加全部", "📥 Batch Add All");
    public static string Searching => T("搜索中...", "Searching...");
    public static string SearchResultCount => T("找到 {0} 个结果", "Found {0} results");

    // === 对话框标题 ===
    public static string DlgNotConfigured => T("未配置", "Not Configured");
    public static string DlgNotConfiguredSteam => T("未配置 Steam 路径", "Steam Path Not Configured");
    public static string DlgInvalidPath => T("路径无效", "Invalid Path");
    public static string DlgZipInvalid => T("ZIP 无效", "Invalid ZIP");
    public static string DlgSteamRunning => T("Steam 正在运行", "Steam is Running");
    public static string DlgDeploySuccess => T("部署成功", "Deploy Success");
    public static string DlgPartialFail => T("部分失败", "Partial Failure");
    public static string DlgConfirmDelete => T("确认删除", "Confirm Delete");
    public static string DlgConfirmCreate => T("确认创建", "Confirm Create");
    public static string DlgCreateSuccess => T("创建成功", "Create Success");
    public static string DlgImportPartial => T("部分导入失败", "Partial Import Failure");
    public static string DlgImportSuccess => T("导入成功", "Import Success");
    public static string DlgBatchAdd => T("批量添加", "Batch Add");
    public static string DlgAddSuccess => T("添加成功", "Add Success");
    public static string DlgInjectVerify => T("注入验证", "Injection Verification");
    public static string DlgStartFailed => T("启动失败", "Start Failed");
    public static string DlgPartialProblem => T("部分问题", "Partial Problem");
    public static string DlgOpenFailed => T("打开失败", "Open Failed");
    public static string DlgError => T("错误", "Error");
    public static string DlgTip => T("提示", "Tip");
    public static string DlgAppIdInvalid => T("AppId 无效", "Invalid AppId");
    public static string DlgDllNotDeployed => T("DLL 未完全部署", "DLL Not Fully Deployed");
    public static string DlgSteamNotFound => T("未检测到 Steam", "Steam Not Detected");

    // === 对话框消息 ===
    public static string MsgSetSteamPath => T("请先在「概览」页设置有效的 Steam 安装路径。", "Please set a valid Steam install path in Overview tab first.");
    public static string MsgInputSteamPath => T("请输入 Steam 安装路径。", "Please input Steam install path.");
    public static string MsgInvalidSteamPath => T("该路径不是有效的 Steam 安装目录。请确保 steam.exe、bin/ 和 config/ 都存在。", "This path is not a valid Steam install directory. Make sure steam.exe, bin/ and config/ exist.");
    public static string MsgSelectZip => T("请选择有效的 OpenSteamTool ZIP 发布包。", "Please select a valid OpenSteamTool ZIP package.");
    public static string MsgSteamRunningConfirm => T("Steam 正在运行中。继续部署可能会遇到文件锁定问题。\n是否先关闭 Steam 再继续？", "Steam is running. Continuing deploy may encounter file lock issues.\nClose Steam first and continue?");
    public static string MsgDeploySuccess => T("部署成功完成！\n\n{0}", "Deploy completed successfully!\n\n{0}");
    public static string MsgDeployPartial => T("部署完成，但存在错误：\n\n{0}", "Deploy done with errors:\n\n{0}");
    public static string MsgDllNotDeployedConfirm => T("以下 DLL 尚未部署：\n{0}\n\n是否仍要继续重启 Steam？", "The following DLLs are not deployed:\n{0}\n\nStill restart Steam?");
    public static string MsgInjectVerifyOk => T("Steam 已成功重启，DLL 注入应该已生效。\n\n如果 Steam 正常启动且 Lua 脚本生效，说明注入成功！", "Steam restarted successfully, DLL injection should be in effect.\n\nIf Steam starts normally and Lua scripts work, injection succeeded!");
    public static string MsgSteamStartFailed => T("Steam 未能成功启动。请检查 DLL 文件是否有损坏或版本不兼容。", "Steam failed to start. Check if DLL files are corrupted or incompatible.");
    public static string MsgInjectPartial => T("Steam 已启动，但 DLL 文件未完全部署。请检查部署步骤。", "Steam started, but DLL files are not fully deployed. Check deploy steps.");
    public static string MsgOpenFail => T("无法打开浏览器：{0}\n\n请手动访问:\nhttps://github.com/Axolotl-Org/steamtool-desktop/issues", "Cannot open browser: {0}\n\nPlease visit manually:\nhttps://github.com/Axolotl-Org/steamtool-desktop/issues");
    public static string MsgLuaDirNotSet => T("请先设置有效的 Lua 脚本目录。", "Please set a valid Lua scripts directory first.");
    public static string MsgCantOpenDir => T("无法打开目录: {0}", "Cannot open directory: {0}");
    public static string MsgPathInvalid => T("路径格式不合法：{0}\n\n{1}", "Invalid path format: {0}\n\n{1}");
    public static string MsgDirInvalid => T("无法访问该目录：{0}\n\n{1}", "Cannot access this directory: {0}\n\n{1}");
    public static string MsgCantReadFile => T("(无法读取文件)", "(Cannot read file)");
    public static string MsgConfirmDeleteScript => T("确定要删除脚本「{0}」吗？", "Confirm delete script \"{0}\"?");
    public static string MsgDeleteFailed => T("删除失败: {0}", "Delete failed: {0}");
    public static string MsgCantOpenEditor => T("无法打开编辑器: {0}", "Cannot open editor: {0}");
    public static string MsgInputAppId => T("请输入有效的 AppId（正整数）。", "Please input a valid AppId (positive integer).");
    public static string MsgConfirmCreateScript => T("将创建脚本:\n{0}\n\n内容:\n{1}\n\n是否继续？", "Will create script:\n{0}\n\nContent:\n{1}\n\nContinue?");
    public static string MsgScriptCreatedDetail => T("✓ 脚本已创建！\n\n路径: {0}\n\nOpenSteamTool 会自动热重载，无需重启 Steam。", "✓ Script created!\n\nPath: {0}\n\nOpenSteamTool auto-reloads, no Steam restart needed.");
    public static string MsgCreateFailed => T("创建失败: {0}", "Create failed: {0}");
    public static string MsgInputSearchKeyword => T("请输入搜索关键词。", "Please input search keyword.");
    public static string MsgSelectGameFirst => T("请先选择要添加的游戏。", "Please select games to add first.");
    public static string MsgNoSearchResults => T("搜索结果为空，请先搜索游戏。", "Search results empty, please search first.");
    public static string MsgConfirmBatchAdd => T("即将批量添加 {0} 个游戏的 Lua 脚本。\n是否继续？", "Will batch-add {0} Lua scripts for games.\nContinue?");
    public static string MsgBatchSummary => T("成功创建 {0} 个脚本", "Successfully created {0} scripts");
    public static string MsgBatchSkip => T("，跳过 {0} 个已存在", ", skipped {0} existing");
    public static string MsgBatchFail => T("，{0} 个失败", ", {0} failed");
    public static string MsgBatchMetaFail => T("，{0} 个元数据获取失败（降级生成）", ", {0} metadata fetch failed (fallback)");
    public static string MsgMetaFetchedFallback => T("App {0}: 元数据获取失败，使用降级方案 ({1})", "App {0}: metadata fetch failed, using fallback ({1})");
    public static string MsgBatchPartialDetail => T("{0}\n\n失败详情:\n{1}", "{0}\n\nFail details:\n{1}");
    public static string MsgBatchSuccessDetail => T("✓ {0}！\n\n脚本已创建在:\n{1}\n\nOpenSteamTool 会自动热重载。", "✓ {0}!\n\nScripts created at:\n{1}\n\nOpenSteamTool auto-reloads.");

    // === Steam 设置对话框 ===
    public static string SetupDlgTitle => T("未检测到 Steam", "Steam Not Detected");
    public static string SetupDlgInfo => T("未检测到 Steam 安装。您可以：", "Steam installation not found. You can:");
    public static string SetupManual => T("📂 手动指定安装路径", "📂 Specify Install Path Manually");
    public static string SetupDownload => T("🌐 前往 Steam 官网下载", "🌐 Download from Steam Website");
    public static string SetupSkip => T("暂时跳过", "Skip for Now");
    public static string SetupSelectDirDesc => T("选择 Steam 安装目录（应包含 steam.exe）", "Select Steam install directory (must contain steam.exe)");

    // === FolderBrowserDialog ===
    public static string FbdSelectSteamDir => T("选择 Steam 安装目录", "Select Steam install directory");
    public static string FbdSelectLuaDir => T("选择 Lua 脚本存放目录", "Select Lua scripts directory");

    // === OpenFileDialog ===
    public static string OfdFilterZip => T("ZIP 压缩包 (*.zip)|*.zip", "ZIP Archives (*.zip)|*.zip");
    public static string OfdTitleZip => T("选择 OpenSteamTool 发布包", "Select OpenSteamTool Package");
    public static string OfdFilterLua => T("Lua 脚本 (*.lua)|*.lua", "Lua Scripts (*.lua)|*.lua");
    public static string OfdTitleLuaImport => T("选择 Lua 脚本导入", "Select Lua Scripts to Import");

    // === 嵌入 HTML 占位 ===
    public static string HtmlNotFound => T("(未找到嵌入的信息资源)", "(Embedded info resource not found)");
    public static string HtmlLoadFail => T("(加载信息失败: {0})", "(Failed to load info: {0})");

    // === 帮助对话框 ===
    public static string MsgImportPartial => T("{0}: {1}", "{0}: {1}");
}
