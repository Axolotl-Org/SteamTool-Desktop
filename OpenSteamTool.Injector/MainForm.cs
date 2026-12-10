using System.Diagnostics;
using System.IO;
using System.Text.Json;
using OpenSteamTool.Injector.Localization;
using OpenSteamTool.Injector.Services;

namespace OpenSteamTool.Injector;

public partial class MainForm : Form
{
    /// <summary>
    /// 当前 Steam 路径（用户确认后）
    /// </summary>
    private string? _steamPath;

    /// <summary>
    /// 打开的 Lua 脚本文件路径（用于保存编辑）
    /// </summary>
    private string? _currentEditingLuaPath;

    /// <summary>
    /// 用户自定义的 Lua 脚本目录（null 或空表示使用默认 Steam/config/lua）
    /// </summary>
    private string? _customLuaDir;

    /// <summary>
    /// 防止两个 Lua 目录 TextBox 互相同步时无限循环
    /// </summary>
    private bool _suppressLuaDirSync;

    /// <summary>
    /// 上次部署的 ZIP 包路径
    /// </summary>
    private string? _lastZipPath;

    /// <summary>
    /// 上次部署的 ZIP 包中包含的 DLL 列表
    /// </summary>
    private List<string> _lastDllNames = [];

    /// <summary>
    /// 获取当前生效的 Lua 脚本目录
    /// </summary>
    private string GetCurrentLuaDir()
    {
        if (!string.IsNullOrEmpty(_customLuaDir))
            return _customLuaDir;
        if (!string.IsNullOrEmpty(_steamPath))
            return LuaManager.GetLuaDirectory(_steamPath);
        return "";
    }

    /// <summary>
    /// 配置文件路径
    /// </summary>
    private static string GetConfigPath() => Path.Combine(AppContext.BaseDirectory, "st-desktop.json");

    /// <summary>
    /// 配置数据结构
    /// </summary>
    private class AppConfig
    {
        public string? CustomLuaDir { get; set; }
        public string? LastZipPath { get; set; }
        public List<string>? LastDllNames { get; set; }
        public string? Language { get; set; }
    }

    /// <summary>
    /// 从配置文件加载所有设置
    /// </summary>
    private void LoadConfig()
    {
        var path = GetConfigPath();
        if (!File.Exists(path)) return;

        try
        {
            var json = File.ReadAllText(path);
            var config = JsonSerializer.Deserialize<AppConfig>(json);
            if (config == null) return;

            // 语言
            if (!string.IsNullOrEmpty(config.Language) &&
                Enum.TryParse<Lang>(config.Language, true, out var lang))
            {
                Tr.SetLang(lang);
            }

            // Lua 目录
            if (!string.IsNullOrEmpty(config.CustomLuaDir) && Directory.Exists(config.CustomLuaDir))
                _customLuaDir = config.CustomLuaDir;

            // 上次 ZIP
            if (!string.IsNullOrEmpty(config.LastZipPath))
                _lastZipPath = config.LastZipPath;

            // 上次 DLL 列表
            if (config.LastDllNames != null && config.LastDllNames.Count > 0)
                _lastDllNames = config.LastDllNames;
        }
        catch
        {
            // 配置文件损坏时静默忽略
        }
    }

    /// <summary>
    /// 保存所有配置到文件
    /// </summary>
    private void SaveConfig()
    {
        try
        {
            var config = new AppConfig
            {
                CustomLuaDir = _customLuaDir,
                LastZipPath = _lastZipPath,
                LastDllNames = _lastDllNames.Count > 0 ? _lastDllNames : null,
                Language = Tr.Current.ToString(),
            };
            File.WriteAllText(GetConfigPath(), JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch
        {
            // 写入失败时静默忽略
        }
    }

    public MainForm()
    {
        InitializeComponent();
        Tr.LanguageChanged += ApplyLocalization;
    }

    private void MainForm_Load(object sender, EventArgs e)
    {
        // 加载配置（含语言偏好）
        LoadConfig();

        // 应用本地化（依赖 LoadConfig 加载的语言）
        ApplyLocalization();

        // 同步语言 ComboBox 选中项（不触发事件）
        if (Tr.Current == Lang.Zh) cmbLang.SelectedIndex = 0;
        else cmbLang.SelectedIndex = 1;

        // 自动检测 Steam
        DetectAndSetSteamPath();

        // 初始化 ZIP 路径（优先使用上次 ZIP，否则找默认包）
        TrySetDefaultZipPath();

        // 加载嵌入的 HTML 信息页（由 Python 在构建时从 Markdown 转换）
        LoadInfoHtml();

        // 刷新所有状态
        RefreshAllStatus();
    }

    private void CmbLang_SelectedIndexChanged(object sender, EventArgs e)
    {
        var newLang = cmbLang.SelectedIndex == 0 ? Lang.Zh : Lang.En;
        if (Tr.Current != newLang)
        {
            Tr.SetLang(newLang);
            SaveConfig();
        }
    }

    /// <summary>
    /// 将所有 UI 控件的文字设置为当前语言
    /// </summary>
    private void ApplyLocalization()
    {
        Text = Tr.AppTitle;

        // Tabs
        tabOverview.Text = Tr.TabOverview;
        tabInject.Text = Tr.TabInject;
        tabLua.Text = Tr.TabLua;
        tabSearch.Text = Tr.TabSearch;
        tabInfo.Text = Tr.TabInfo;

        // 状态栏初始文字
        statusLabel.Text = Tr.StatusReady;

        // === 概览页 ===
        lblLang.Text = Tr.LangLabel;
        cmbLang.Items.Clear();
        cmbLang.Items.Add(Tr.Current == Lang.Zh ? "中文" : "Chinese");
        cmbLang.Items.Add(Tr.Current == Lang.Zh ? "English" : "英语");
        lblSteamStatus.Text = Tr.SteamStatusLabel;
        lblSteamPath.Text = Tr.SteamPathLabel;
        btnBrowseSteam.Text = Tr.Browse;
        btnApplySteamPath.Text = Tr.Apply;
        grpDllStatus.Text = Tr.GrpDllStatus;
        btnRefreshStatus.Text = Tr.RefreshStatus;

        // === 注入页 ===
        lblZipPath.Text = Tr.ZipPathLabel;
        btnBrowseZip.Text = Tr.Browse;
        chkForceOverwrite.Text = Tr.ForceOverwrite;
        btnDeploy.Text = Tr.Deploy;
        grpResult.Text = Tr.GrpResult;
        grpControlSteam.Text = Tr.GrpControlSteam;
        lblSteamRunning.Text = Tr.SteamProcessLabel;
        btnStartSteam.Text = Tr.StartSteam;
        btnStopSteam.Text = Tr.StopSteam;
        btnTestInject.Text = Tr.TestInject;
        btnHelp.Text = Tr.Help;

        // === Lua 页 ===
        lblLuaDir.Text = Tr.LuaDirLabel;
        btnBrowseLuaDir.Text = Tr.Browse;
        btnApplyLuaDir.Text = Tr.ApplyShort;
        btnRefreshLua.Text = Tr.Refresh;
        btnOpenLuaDir.Text = Tr.Open;
        grpScripts.Text = Tr.GrpScripts;
        grpQuickAdd.Text = Tr.GrpQuickAdd;
        grpScriptContent.Text = Tr.GrpScriptContent;
        btnImportLua.Text = Tr.ImportScript;
        btnEditLua.Text = Tr.EditScript;
        btnDeleteLua.Text = Tr.DeleteScript;
        btnQuickAddCreate.Text = Tr.CreateScript;
        lblQuickAddAppId.Text = "AppId:";
        lblQuickAddDepotKey.Text = "DepotKey:";
        lblQuickAddToken.Text = "Token:";
        colFileName.Text = Tr.ColFileName;
        colSize.Text = Tr.ColSize;
        colModified.Text = Tr.ColModified;

        // === 搜索页 ===
        lblSearchKeyword.Text = Tr.SearchKeywordLabel;
        btnSearchGame.Text = Tr.Search;
        chkAddExisting.Text = Tr.AllowOverwrite;
        lblLuaDirSearch.Text = Tr.LuaDirLabel;
        btnBrowseLuaDirSearch.Text = Tr.Browse;
        btnApplyLuaDirSearch.Text = Tr.ApplyShort;
        grpSearchResults.Text = Tr.GrpSearchResults;
        colSearchName.Text = Tr.ColGameName;
        colSearchAppId.Text = "AppId";
        colSearchPrice.Text = Tr.ColPrice;
        colSearchDeveloper.Text = Tr.ColDeveloper;
        btnAddSelectedGame.Text = Tr.AddSelected;
        btnAddAllGames.Text = Tr.AddAll;

        // 语言切换后刷新动态状态文字
        RefreshAllStatus();
    }

    /// <summary>
    /// 从嵌入资源加载 info.html（由 Python 在构建时从 Markdown 转换）
    /// </summary>
    private void LoadInfoHtml()
    {
        // 拦截所有外部链接，用系统默认浏览器打开，避免在控件内导航
        txtInfo.Navigating += (s, e) =>
        {
            var url = e.Url;
            if (url == null) return;
            // 只拦截外部协议，跳过 about:blank 等内部导航
            if (url.Scheme is "http" or "https" or "mailto" or "ftp")
            {
                e.Cancel = true;
                try
                {
                    Process.Start(new ProcessStartInfo(url.AbsoluteUri) { UseShellExecute = true });
                }
                catch { }
            }
        };

        try
        {
            var assembly = typeof(MainForm).Assembly;
            var resourceName = "OpenSteamTool.Injector.Resources.info.html";

            using var stream = assembly.GetManifestResourceStream(resourceName);
            if (stream != null)
            {
                using var reader = new StreamReader(stream);
                txtInfo.DocumentText = reader.ReadToEnd();
            }
            else
            {
                txtInfo.DocumentText = $"<html><body><p>{Tr.HtmlNotFound}</p></body></html>";
            }
        }
        catch (Exception ex)
        {
            txtInfo.DocumentText = $"<html><body><p>{string.Format(Tr.HtmlLoadFail, ex.Message)}</p></body></html>";
        }
    }

    #region 工具方法

    private void SetStatus(string message)
    {
        statusLabel.Text = message;
    }

    private void Log(string message)
    {
        txtDeployLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {message}{Environment.NewLine}");
    }

    private void ClearLog()
    {
        txtDeployLog.Clear();
    }

    private bool EnsureSteamPath()
    {
        if (!string.IsNullOrEmpty(_steamPath) && Directory.Exists(_steamPath))
            return true;

        MessageBox.Show(this, Tr.MsgSetSteamPath, Tr.DlgNotConfiguredSteam,
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        tabControl.SelectedIndex = 0;
        return false;
    }

    private void RefreshAllStatus()
    {
        RefreshSteamStatusDisplay();
        RefreshDllStatusDisplay();
        RefreshLuaDisplay();
        RefreshSteamRunningStatus();
    }

    #endregion

    #region Steam 检测与路径

    private void DetectAndSetSteamPath()
    {
        SetStatus(Tr.StatusDetectingSteam);

        if (SteamDetector.IsSteamInstalled(out var detectedPath))
        {
            _steamPath = detectedPath;
            txtSteamPath.Text = detectedPath;
            SetStatus(string.Format(Tr.StatusDetectedSteam, detectedPath));
        }
        else
        {
            SetStatus(Tr.StatusSteamNotFound);
            // 显示欢迎/引导对话框
            ShowSteamSetupDialog();
        }
    }

    private void ShowSteamSetupDialog()
    {
        using var form = new Form
        {
            Text = Tr.SetupDlgTitle,
            StartPosition = FormStartPosition.CenterParent,
            FormBorderStyle = FormBorderStyle.FixedDialog,
            MaximizeBox = false,
            MinimizeBox = false,
            ClientSize = new Size(420, 180),
            BackColor = Color.White
        };

        var lblInfo = new Label
        {
            AutoSize = false,
            Location = new Point(20, 20),
            Size = new Size(380, 60),
            Text = Tr.SetupDlgInfo,
            Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold)
        };

        var btnManual = new Button
        {
            Text = Tr.SetupManual,
            Location = new Point(20, 95),
            Size = new Size(180, 35),
            DialogResult = DialogResult.Yes
        };

        var btnDownload = new Button
        {
            Text = Tr.SetupDownload,
            Location = new Point(220, 95),
            Size = new Size(180, 35),
            DialogResult = DialogResult.No
        };

        var btnClose = new Button
        {
            Text = Tr.SetupSkip,
            Location = new Point(140, 140),
            Size = new Size(140, 28),
            DialogResult = DialogResult.Cancel
        };

        form.Controls.AddRange([lblInfo, btnManual, btnDownload, btnClose]);
        form.AcceptButton = btnManual;
        form.CancelButton = btnClose;

        var result = form.ShowDialog(this);

        if (result == DialogResult.Yes)
        {
            // 手动指定
            using var fbd = new FolderBrowserDialog
            {
                Description = Tr.SetupSelectDirDesc
            };

            if (fbd.ShowDialog(this) == DialogResult.OK)
            {
                if (SteamDetector.ValidateSteamPath(fbd.SelectedPath))
                {
                    _steamPath = fbd.SelectedPath;
                    txtSteamPath.Text = fbd.SelectedPath;
                    SetStatus(string.Format(Tr.StatusSteamPathSet, fbd.SelectedPath));
                }
                else
                {
                    MessageBox.Show(this,
                        Tr.MsgInvalidSteamPath,
                        Tr.DlgInvalidPath, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        else if (result == DialogResult.No)
        {
            // 下载
            try
            {
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://store.steampowered.com/about/",
                    UseShellExecute = true
                });
            }
            catch { }
        }
    }

    private void RefreshSteamStatusDisplay()
    {
        if (string.IsNullOrEmpty(_steamPath))
        {
            lblSteamStatusValue.Text = Tr.NotDetected;
            lblSteamStatusValue.ForeColor = Color.Orange;
            return;
        }

        if (SteamDetector.ValidateSteamPath(_steamPath))
        {
            lblSteamStatusValue.Text = Tr.Installed;
            lblSteamStatusValue.ForeColor = Color.Green;
        }
        else
        {
            lblSteamStatusValue.Text = Tr.InvalidPath;
            lblSteamStatusValue.ForeColor = Color.Red;
        }
    }

    private void TrySetDefaultZipPath()
    {
        // 优先使用上次成功部署的 ZIP
        if (!string.IsNullOrEmpty(_lastZipPath) && File.Exists(_lastZipPath))
        {
            txtZipPath.Text = _lastZipPath;
            return;
        }

        // 尝试找默认的 ZIP
        string[] candidates =
        [
            Path.Combine(AppContext.BaseDirectory, "OpenSteamTool-plus.zip"),
            Path.Combine(AppContext.BaseDirectory, "OpenSteamTool-plus-Release.zip"),
            Path.Combine(Environment.CurrentDirectory, "OpenSteamTool-plus.zip"),
            Path.Combine(Environment.CurrentDirectory, "OpenSteamTool-plus-Release.zip"),
        ];

        foreach (var c in candidates)
        {
            if (File.Exists(c))
            {
                txtZipPath.Text = c;
                return;
            }
        }

        // 也尝试父目录中的 ZIP
        try
        {
            var parentDir = Directory.GetParent(AppContext.BaseDirectory);
            if (parentDir != null)
            {
                var zipInParent = Directory.GetFiles(parentDir.FullName, "*.zip")
                    .FirstOrDefault(f => f.Contains("OpenSteamTool", StringComparison.OrdinalIgnoreCase));
                if (zipInParent != null)
                    txtZipPath.Text = zipInParent;
            }
        }
        catch { }
    }

    #endregion

    #region 概览页事件

    private void BtnBrowseSteam_Click(object sender, EventArgs e)
    {
        using var fbd = new FolderBrowserDialog
        {
            Description = Tr.FbdSelectSteamDir,
            ShowNewFolderButton = false
        };

        if (!string.IsNullOrEmpty(_steamPath) && Directory.Exists(_steamPath))
            fbd.InitialDirectory = _steamPath;

        if (fbd.ShowDialog(this) == DialogResult.OK)
        {
            txtSteamPath.Text = fbd.SelectedPath;
        }
    }

    private void BtnApplySteamPath_Click(object sender, EventArgs e)
    {
        var path = txtSteamPath.Text.Trim();
        if (string.IsNullOrEmpty(path))
        {
            MessageBox.Show(this, Tr.MsgInputSteamPath, Tr.DlgTip,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!SteamDetector.ValidateSteamPath(path))
        {
            MessageBox.Show(this,
                Tr.MsgInvalidSteamPath,
                Tr.DlgInvalidPath, MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        _steamPath = path;
        SetStatus(string.Format(Tr.StatusSteamPathSet, path));
        RefreshAllStatus();
    }

    private void BtnRefreshStatus_Click(object sender, EventArgs e)
    {
        RefreshAllStatus();
        SetStatus(Tr.StatusRefreshed);
    }

    private void RefreshDllStatusDisplay()
    {
        if (string.IsNullOrEmpty(_steamPath))
        {
            // 显示占位（根据上次 ZIP 的 DLL 列表动态生成）
            var names = _lastDllNames.Count > 0 ? _lastDllNames : ["OpenSteamTool.dll", "dwmapi.dll", "winmm.dll"];
            UpdateDllStatusLabels(names, null);
            return;
        }

        // 有上次 DLL 列表就用，否则尝试从当前 ZIP 提取，最后兜底用默认
        IEnumerable<string>? dllNames = null;
        if (_lastDllNames.Count > 0)
        {
            dllNames = _lastDllNames;
        }
        else if (!string.IsNullOrEmpty(txtZipPath.Text) && File.Exists(txtZipPath.Text))
        {
            var extracted = DllInjector.ExtractDllNamesFromZip(txtZipPath.Text);
            if (extracted.Count > 0) dllNames = extracted;
        }

        var status = DllInjector.CheckDeploymentStatus(_steamPath, dllNames);
        UpdateDllStatusLabels(status.Keys.ToList(), status);
    }

    /// <summary>
    /// 根据状态字典更新概览页的 DLL 状态标签
    /// </summary>
    private void UpdateDllStatusLabels(List<string> names, Dictionary<string, (bool Root, bool Bin)>? status)
    {
        // 获取需要更新的标签
        var allLabels = new (Label Label, string FallbackText)[]
        {
            (lblOpenSteamToolStatus, Tr.DllFallbackOst),
            (lblDwmapiStatus, Tr.DllFallbackDwmapi),
            (lblWinmmStatus, Tr.DllFallbackWinmm),
        };

        for (int i = 0; i < allLabels.Length; i++)
        {
            var (label, fallback) = allLabels[i];
            if (i < names.Count)
            {
                var name = names[i];
                if (status != null && status.TryGetValue(name, out var s))
                {
                    label.Text = FormatStatus(name, s);
                    label.ForeColor = PickColor(s);
                }
                else
                {
                    label.Text = string.Format(Tr.DllNotFound, name);
                    label.ForeColor = Color.Orange;
                }
            }
            else
            {
                // 多余的标签隐藏
                label.Text = "";
                label.ForeColor = Color.Gray;
            }
        }
    }

    /// <summary>
    /// 格式化单条 DLL 状态文字
    /// </summary>
    private string FormatStatus(string name, (bool Root, bool Bin) s) =>
        string.Format(Tr.DllFmt, name, Tick(s.Root), Tick(s.Bin));

    private static string Tick(bool ok) => ok ? "✓" : "✗";

    private static Color PickColor((bool Root, bool Bin) s) =>
        s.Root && s.Bin ? Color.Green : (s.Root || s.Bin ? Color.Orange : Color.Red);

    #endregion

    #region 注入页事件

    private void BtnBrowseZip_Click(object sender, EventArgs e)
    {
        using var ofd = new OpenFileDialog
        {
            Filter = Tr.OfdFilterZip,
            Title = Tr.OfdTitleZip
        };

        if (!string.IsNullOrEmpty(txtZipPath.Text) && File.Exists(txtZipPath.Text))
        {
            try { ofd.InitialDirectory = Path.GetDirectoryName(txtZipPath.Text); }
            catch { }
        }

        if (ofd.ShowDialog(this) == DialogResult.OK)
        {
            txtZipPath.Text = ofd.FileName;
        }
    }

    private void BtnDeploy_Click(object sender, EventArgs e)
    {
        if (!EnsureSteamPath()) return;

        var zipPath = txtZipPath.Text.Trim();
        if (string.IsNullOrEmpty(zipPath) || !File.Exists(zipPath))
        {
            MessageBox.Show(this, Tr.MsgSelectZip, Tr.DlgZipInvalid,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        ClearLog();
        Log(Tr.LogStart);
        Log(string.Format(Tr.LogZip, zipPath));
        Log(string.Format(Tr.LogTarget, _steamPath));

        // 如果 Steam 正在运行，提示先关闭
        if (SteamController.IsSteamRunning())
        {
            var confirm = MessageBox.Show(this,
                Tr.MsgSteamRunningConfirm,
                Tr.DlgSteamRunning,
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            if (confirm == DialogResult.Cancel)
                return;

            if (confirm == DialogResult.Yes)
            {
                SetStatus(Tr.StatusStoppingSteam);
                if (!SteamController.StopSteamAsync().Result)
                {
                    Log(Tr.LogCantStop);
                }
                else
                {
                    Log(Tr.LogStopped);
                }
            }
        }

        SetStatus(Tr.StatusDeployingDll);

        var result = DllInjector.DeployFromZip(zipPath, _steamPath!, chkForceOverwrite.Checked);

        // 显示日志
        foreach (var f in result.DeployedFiles) Log(string.Format(Tr.LogDeployFile, f));
        foreach (var f in result.SkippedFiles) Log(string.Format(Tr.LogSkipFile, f));
        foreach (var e2 in result.Errors) Log(string.Format(Tr.LogErrorFile, e2));

        Log(string.Format(Tr.LogSummary, result.Summary));

        // 记录这次使用的 ZIP 和 DLL 列表到配置（便于下次启动时正确显示状态）
        _lastZipPath = zipPath;
        _lastDllNames = DllInjector.ExtractDllNamesFromZip(zipPath);
        SaveConfig();

        if (result.Success)
        {
            SetStatus(Tr.StatusDeploysDone);
            MessageBox.Show(this, string.Format(Tr.MsgDeploySuccess, result.Summary), Tr.DlgDeploySuccess,
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        else
        {
            SetStatus(Tr.StatusDeployErrors);
            MessageBox.Show(this, string.Format(Tr.MsgDeployPartial, result.Summary), Tr.DlgPartialFail,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        RefreshDllStatusDisplay();
    }

    private async void BtnStopSteam_Click(object sender, EventArgs e)
    {
        SetStatus(Tr.StatusStoppingSteam);
        Enabled = false;

        try
        {
            var success = await SteamController.StopSteamAsync();
            if (success)
            {
                Log(Tr.LogStopped);
                SetStatus(Tr.StatusSteamStopped);
            }
            else
            {
                Log(Tr.LogCantStop);
                SetStatus(Tr.StatusStopFailed);
            }
        }
        finally
        {
            Enabled = true;
            RefreshSteamRunningStatus();
        }
    }

    private async void BtnStartSteam_Click(object sender, EventArgs e)
    {
        if (!EnsureSteamPath()) return;

        SetStatus(Tr.StatusStartingSteam);
        Enabled = false;

        try
        {
            var success = await SteamController.StartSteamAsync(_steamPath!);
            if (success)
            {
                Log(Tr.LogStarted);
                SetStatus(Tr.StatusStartingSteam);
            }
            else
            {
                Log(Tr.LogStartFailed);
                SetStatus(Tr.StatusStartFailed);
            }
        }
        finally
        {
            Enabled = true;
            RefreshSteamRunningStatus();
        }
    }

    private async void BtnTestInject_Click(object sender, EventArgs e)
    {
        if (!EnsureSteamPath()) return;

        // 验证 DLL 是否已部署（根目录有即可，bin/ 里的同名 DLL 会被自动替换）
        var status = DllInjector.CheckDeploymentStatus(_steamPath!);
        var allDeployed = status.Values.All(v => v.Root);
        if (!allDeployed)
        {
            var missing = status.Where(kv => !kv.Value.Root).Select(kv => kv.Key);
            var confirm = MessageBox.Show(this,
                string.Format(Tr.MsgDllNotDeployedConfirm, string.Join("\n", missing)),
                Tr.DlgDllNotDeployed,
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;
        }

        ClearLog();
        Log(Tr.LogTestHeader);
        Log(Tr.LogStep1);
        SetStatus(Tr.StatusStoppingSteam);
        Enabled = false;

        try
        {
            // 停止
            await SteamController.StopSteamAsync();
            await Task.Delay(500);
            Log(Tr.LogStopped);

            // 启动
            Log(Tr.LogStep2);
            SetStatus(Tr.StatusStartingSteam);

            await SteamController.StartSteamAsync(_steamPath!);
            Log(Tr.LogWait5s);
            await Task.Delay(5000);

            // 检测
            Log(Tr.LogStep3);
            SetStatus(Tr.StatusDeployingDll);

            bool steamRunning = SteamController.IsSteamRunning();

            // 验证 DLL 文件存在
            var deploymentStatus = DllInjector.CheckDeploymentStatus(_steamPath!);
            bool dllOk = deploymentStatus.GetValueOrDefault("OpenSteamTool.dll").Root &&
                         deploymentStatus.GetValueOrDefault("dwmapi.dll").Root;

            if (steamRunning && dllOk)
            {
                Log(Tr.LogInjectOk);
                Log(Tr.LogInjectHint);
                SetStatus(Tr.StatusInjectVerified);

                MessageBox.Show(this,
                    Tr.MsgInjectVerifyOk,
                    Tr.DlgInjectVerify, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (!steamRunning)
            {
                Log(Tr.LogSteamNotRunning);
                MessageBox.Show(this, Tr.MsgSteamStartFailed,
                    Tr.DlgStartFailed, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                Log(Tr.LogDllMissing);
                MessageBox.Show(this,
                    Tr.MsgInjectPartial,
                    Tr.DlgPartialProblem, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
        finally
        {
            Enabled = true;
            RefreshSteamRunningStatus();
        }
    }

    private void RefreshSteamRunningStatus()
    {
        var running = SteamController.IsSteamRunning();
        lblSteamRunningValue.Text = running ? Tr.Running : Tr.NotRunning;
        lblSteamRunningValue.ForeColor = running ? Color.Green : Color.Gray;
    }

    private void BtnHelp_Click(object sender, EventArgs e)
    {
        try
        {
            Process.Start(new ProcessStartInfo
            {
                FileName = "https://github.com/Axolotl-Org/steamtool-desktop/issues",
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show(this,
                string.Format(Tr.MsgOpenFail, ex.Message),
                Tr.DlgOpenFailed, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    #endregion

    #region Lua 页事件

    private void RefreshLuaDisplay()
    {
        var luaDir = GetCurrentLuaDir();

        if (string.IsNullOrEmpty(luaDir))
        {
            txtLuaDir.Text = "";
            txtLuaDirSearch.Text = "";
            listScripts.Items.Clear();
            return;
        }

        // 同步两个输入框（避免 TextChanged 事件来回触发）
        if (txtLuaDir.Text != luaDir) txtLuaDir.Text = luaDir;
        if (txtLuaDirSearch.Text != luaDir) txtLuaDirSearch.Text = luaDir;

        listScripts.Items.Clear();

        if (!Directory.Exists(luaDir)) return;

        var scripts = Directory.GetFiles(luaDir, "*.lua")
            .Select(f => new LuaScriptInfo(
                FileName: Path.GetFileName(f),
                FullPath: f,
                SizeBytes: new FileInfo(f).Length,
                LastModified: File.GetLastWriteTime(f)
            ))
            .OrderBy(s => s.FileName, StringComparer.OrdinalIgnoreCase)
            .ToList();

        foreach (var s in scripts)
        {
            var item = new ListViewItem(s.FileName);
            item.SubItems.Add(s.SizeDisplay);
            item.SubItems.Add(s.LastModified.ToString("yyyy-MM-dd HH:mm:ss"));
            item.Tag = s.FullPath;
            listScripts.Items.Add(item);
        }
    }

    private void BtnRefreshLua_Click(object sender, EventArgs e)
    {
        RefreshLuaDisplay();
        SetStatus(Tr.StatusLuaRefreshed);
    }

    private void BtnOpenLuaDir_Click(object sender, EventArgs e)
    {
        var luaDir = GetCurrentLuaDir();
        if (string.IsNullOrEmpty(luaDir))
        {
            MessageBox.Show(this, Tr.MsgLuaDirNotSet, Tr.DlgNotConfigured,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            Directory.CreateDirectory(luaDir);
            Process.Start(new ProcessStartInfo
            {
                FileName = luaDir,
                UseShellExecute = true
            });
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, string.Format(Tr.MsgCantOpenDir, ex.Message), Tr.DlgError,
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void TxtLuaDir_TextChanged(object sender, EventArgs e)
    {
        if (_suppressLuaDirSync) return;
        _suppressLuaDirSync = true;
        txtLuaDirSearch.Text = txtLuaDir.Text;
        _suppressLuaDirSync = false;
    }

    private void TxtLuaDirSearch_TextChanged(object sender, EventArgs e)
    {
        if (_suppressLuaDirSync) return;
        _suppressLuaDirSync = true;
        txtLuaDir.Text = txtLuaDirSearch.Text;
        _suppressLuaDirSync = false;
    }

    private void BtnBrowseLuaDir_Click(object sender, EventArgs e)
    {
        using var fbd = new FolderBrowserDialog
        {
            Description = Tr.FbdSelectLuaDir,
            ShowNewFolderButton = true
        };

        var currentDir = GetCurrentLuaDir();
        if (!string.IsNullOrEmpty(currentDir) && Directory.Exists(currentDir))
            fbd.InitialDirectory = currentDir;

        if (fbd.ShowDialog(this) == DialogResult.OK)
        {
            _suppressLuaDirSync = true;
            txtLuaDir.Text = fbd.SelectedPath;
            txtLuaDirSearch.Text = fbd.SelectedPath;
            _suppressLuaDirSync = false;
            ApplyLuaDirectory(fbd.SelectedPath);
        }
    }

    private void BtnApplyLuaDir_Click(object sender, EventArgs e)
    {
        var oldPath = GetCurrentLuaDir();
        var path = txtLuaDir.Text.Trim();
        if (!ApplyLuaDirectory(path))
        {
            RestoreLuaDirTextBoxes(oldPath);
        }
    }

    private void BtnBrowseLuaDirSearch_Click(object sender, EventArgs e)
    {
        using var fbd = new FolderBrowserDialog
        {
            Description = Tr.FbdSelectLuaDir,
            ShowNewFolderButton = true
        };

        var currentDir = GetCurrentLuaDir();
        if (!string.IsNullOrEmpty(currentDir) && Directory.Exists(currentDir))
            fbd.InitialDirectory = currentDir;

        if (fbd.ShowDialog(this) == DialogResult.OK)
        {
            _suppressLuaDirSync = true;
            txtLuaDir.Text = fbd.SelectedPath;
            txtLuaDirSearch.Text = fbd.SelectedPath;
            _suppressLuaDirSync = false;
            ApplyLuaDirectory(fbd.SelectedPath);
        }
    }

    private void BtnApplyLuaDirSearch_Click(object sender, EventArgs e)
    {
        var oldPath = GetCurrentLuaDir();
        var path = txtLuaDirSearch.Text.Trim();
        if (!ApplyLuaDirectory(path))
        {
            RestoreLuaDirTextBoxes(oldPath);
        }
    }

    /// <summary>
    /// 将两个 Lua 目录输入框恢复成指定旧值（UI 层回滚）
    /// </summary>
    private void RestoreLuaDirTextBoxes(string oldPath)
    {
        _suppressLuaDirSync = true;
        txtLuaDir.Text = oldPath;
        txtLuaDirSearch.Text = oldPath;
        _suppressLuaDirSync = false;
    }

    /// <summary>
    /// 应用用户设置的 Lua 目录：空字符串 → 恢复默认；有值 → 作为自定义目录
    /// 返回 true 表示成功，false 表示路径非法/无法访问
    /// </summary>
    private bool ApplyLuaDirectory(string path)
    {
        if (string.IsNullOrEmpty(path))
        {
            // 空 → 恢复默认 Steam 路径
            _customLuaDir = null;
            SaveConfig();
            SetStatus(Tr.StatusLuaDirReset);
            RefreshLuaDisplay();
            return true;
        }

        // 路径格式预校验
        try
        {
            // GetFullPath 会抛 ArgumentException / NotSupportedException 等
            // 用于检测包含非法字符（如 *, ?, <, >, |, ", \0）的路径
            _ = Path.GetFullPath(path);
        }
        catch (Exception ex) when (ex is ArgumentException or NotSupportedException)
        {
            MessageBox.Show(this, string.Format(Tr.MsgPathInvalid, path, ex.Message), Tr.DlgInvalidPath,
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }

        try
        {
            Directory.CreateDirectory(path);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, string.Format(Tr.MsgDirInvalid, path, ex.Message), Tr.DlgInvalidPath,
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }

        _customLuaDir = path;
        SaveConfig();
        SetStatus(string.Format(Tr.StatusLuaDirSet, path));
        RefreshLuaDisplay();
        return true;
    }

    private void ListScripts_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (listScripts.SelectedItems.Count == 0)
        {
            txtScriptContent.Clear();
            return;
        }

        var path = listScripts.SelectedItems[0].Tag as string;
        if (path != null && File.Exists(path))
        {
            try
            {
                txtScriptContent.Text = File.ReadAllText(path);
                _currentEditingLuaPath = path;
            }
            catch { txtScriptContent.Text = Tr.MsgCantReadFile; }
        }
    }

    private void BtnImportLua_Click(object sender, EventArgs e)
    {
        var luaDir = GetCurrentLuaDir();
        if (string.IsNullOrEmpty(luaDir))
        {
            MessageBox.Show(this, Tr.MsgLuaDirNotSet, Tr.DlgNotConfigured,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var ofd = new OpenFileDialog
        {
            Filter = Tr.OfdFilterLua,
            Title = Tr.OfdTitleLuaImport,
            Multiselect = true
        };

        if (ofd.ShowDialog(this) == DialogResult.OK)
        {
            var results = LuaManager.ImportScriptsTo(ofd.FileNames, luaDir, true);
            var success = results.Count(r => r.Success);
            var failed = results.Count - success;

            RefreshLuaDisplay();
            SetStatus(string.Format(Tr.StatusImportDone, success, failed));

            if (failed > 0)
            {
                var errorMsg = string.Join("\n",
                    results.Where(r => !r.Success).Select(r => string.Format(Tr.MsgImportPartial, r.FileName, r.Error)));
                MessageBox.Show(this, errorMsg, Tr.DlgImportPartial,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show(this, string.Format(Tr.MsgBatchSummary, success), Tr.DlgImportSuccess,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }

    private void BtnDeleteLua_Click(object sender, EventArgs e)
    {
        if (listScripts.SelectedItems.Count == 0)
        {
            MessageBox.Show(this, Tr.MsgSelectGameFirst, Tr.DlgTip,
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var fileName = listScripts.SelectedItems[0].Text;
        var confirm = MessageBox.Show(this,
            string.Format(Tr.MsgConfirmDeleteScript, fileName),
            Tr.DlgConfirmDelete, MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes) return;

        var fullPath = listScripts.SelectedItems[0].Tag as string;
        if (fullPath != null && File.Exists(fullPath))
        {
            try
            {
                File.Delete(fullPath);
                RefreshLuaDisplay();
                txtScriptContent.Clear();
                SetStatus(string.Format(Tr.StatusDeleted, fileName));
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, string.Format(Tr.MsgDeleteFailed, ex.Message), Tr.DlgError,
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void BtnEditLua_Click(object sender, EventArgs e)
    {
        if (listScripts.SelectedItems.Count == 0)
        {
            MessageBox.Show(this, Tr.MsgSelectGameFirst, Tr.DlgTip,
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var path = listScripts.SelectedItems[0].Tag as string;
        if (path == null) return;

        try
        {
            // 用记事本打开 - 简单直接
            Process.Start(new ProcessStartInfo
            {
                FileName = "notepad.exe",
                Arguments = $"\"{path}\"",
                UseShellExecute = false
            });
            SetStatus(string.Format(Tr.StatusOpenedEditor, Path.GetFileName(path)));
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, string.Format(Tr.MsgCantOpenEditor, ex.Message), Tr.DlgError,
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnQuickAddCreate_Click(object sender, EventArgs e)
    {
        var luaDir = GetCurrentLuaDir();
        if (string.IsNullOrEmpty(luaDir))
        {
            MessageBox.Show(this, Tr.MsgLuaDirNotSet, Tr.DlgNotConfigured,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!int.TryParse(txtQuickAddAppId.Text.Trim(), out var appId) || appId <= 0)
        {
            MessageBox.Show(this, Tr.MsgInputAppId, Tr.DlgAppIdInvalid,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var depotKey = txtQuickAddDepotKey.Text.Trim();
        var token = txtQuickAddToken.Text.Trim();

        var content = LuaManager.GenerateSampleScript(appId,
            string.IsNullOrEmpty(depotKey) ? null : depotKey,
            string.IsNullOrEmpty(token) ? null : token);

        // 确认文件名
        var fileName = $"app_{appId}.lua";
        var confirm = MessageBox.Show(this,
            string.Format(Tr.MsgConfirmCreateScript, Path.Combine(luaDir, fileName), content),
            Tr.DlgConfirmCreate, MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes) return;

        try
        {
            LuaManager.EnsureLuaDirectoryByPath(luaDir);
            var targetFile = Path.Combine(luaDir, fileName);
            File.WriteAllText(targetFile, content);

            RefreshLuaDisplay();
            txtScriptContent.Text = content;
            txtQuickAddAppId.Clear();
            txtQuickAddDepotKey.Clear();
            txtQuickAddToken.Clear();

            SetStatus(string.Format(Tr.StatusScriptCreated, fileName));
            MessageBox.Show(this,
                string.Format(Tr.MsgScriptCreatedDetail, targetFile),
                Tr.DlgCreateSuccess, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, string.Format(Tr.MsgCreateFailed, ex.Message), Tr.DlgError,
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    #endregion

    #region 游戏搜索页事件

    private async void TxtSearchKeyword_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            e.SuppressKeyPress = true;
            await PerformSearchAsync();
        }
    }

    private async void BtnSearchGame_Click(object sender, EventArgs e)
    {
        await PerformSearchAsync();
    }

    private async Task PerformSearchAsync()
    {
        var keyword = txtSearchKeyword.Text.Trim();
        if (string.IsNullOrEmpty(keyword))
        {
            MessageBox.Show(this, Tr.MsgInputSearchKeyword, Tr.DlgTip,
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        SetStatus(string.Format(Tr.StatusSearching, keyword));
        Enabled = false;
        btnSearchGame.Enabled = false;
        lblSearchInfo.Text = Tr.Searching;
        listSearchResults.Items.Clear();

        try
        {
            var results = await SteamGameSearcher.SearchAsync(keyword, 50);

            listSearchResults.Items.Clear();
            foreach (var game in results)
            {
                var item = new ListViewItem(game.Name);
                item.SubItems.Add(game.AppId.ToString());
                item.SubItems.Add(game.PriceText ?? "-");
                item.SubItems.Add(game.Developer ?? "-");
                item.Tag = game;
                listSearchResults.Items.Add(item);
            }

            lblSearchInfo.Text = string.Format(Tr.SearchResultCount, results.Count);
            SetStatus(string.Format(Tr.StatusSearchDone, results.Count));
        }
        catch (Exception ex)
        {
            lblSearchInfo.Text = Tr.StatusSearchFailed;
            MessageBox.Show(this, string.Format(Tr.StatusSearchFailed + ": {0}", ex.Message), Tr.DlgError,
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            SetStatus(Tr.StatusSearchFailed);
        }
        finally
        {
            Enabled = true;
            btnSearchGame.Enabled = true;
            txtSearchKeyword.Focus();
        }
    }

    private void BtnAddSelectedGame_Click(object sender, EventArgs e)
    {
        if (!EnsureSteamPath()) return;

        if (listSearchResults.SelectedItems.Count == 0)
        {
            MessageBox.Show(this, Tr.MsgSelectGameFirst, Tr.DlgTip,
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var games = listSearchResults.SelectedItems.Cast<ListViewItem>()
            .Select(i => i.Tag as SteamGameSearchResult)
            .Where(g => g != null)
            .Cast<SteamGameSearchResult>()
            .ToList();

        AddGamesToLua(games);
    }

    private void BtnAddAllGames_Click(object sender, EventArgs e)
    {
        if (!EnsureSteamPath()) return;

        if (listSearchResults.Items.Count == 0)
        {
            MessageBox.Show(this, Tr.MsgNoSearchResults, Tr.DlgTip,
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var games = listSearchResults.Items.Cast<ListViewItem>()
            .Select(i => i.Tag as SteamGameSearchResult)
            .Where(g => g != null)
            .Cast<SteamGameSearchResult>()
            .ToList();

        if (games.Count > 10)
        {
            var confirm = MessageBox.Show(this,
                string.Format(Tr.MsgConfirmBatchAdd, games.Count),
                Tr.DlgBatchAdd, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;
        }

        AddGamesToLua(games);
    }

    private void AddGamesToLua(List<SteamGameSearchResult> games)
    {
        var luaDir = GetCurrentLuaDir();
        if (string.IsNullOrEmpty(luaDir))
        {
            MessageBox.Show(this, Tr.MsgLuaDirNotSet, Tr.DlgNotConfigured,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        LuaManager.EnsureLuaDirectoryByPath(luaDir);
        var overwrite = chkAddExisting.Checked;
        var successCount = 0;
        var skippedCount = 0;
        var errors = new List<string>();

        foreach (var game in games)
        {
            var fileName = $"app_{game.AppId}.lua";
            var targetFile = Path.Combine(luaDir, fileName);

            if (File.Exists(targetFile) && !overwrite)
            {
                skippedCount++;
                continue;
            }

            try
            {
                var content = LuaManager.GenerateSampleScript(game.AppId);
                File.WriteAllText(targetFile, content);
                successCount++;
            }
            catch (Exception ex)
            {
                errors.Add($"{game.Name} ({game.AppId}): {ex.Message}");
            }
        }

        RefreshLuaDisplay();

        var summary = string.Format(Tr.MsgBatchSummary, successCount);
        if (skippedCount > 0) summary += string.Format(Tr.MsgBatchSkip, skippedCount);
        if (errors.Count > 0) summary += string.Format(Tr.MsgBatchFail, errors.Count);

        SetStatus(summary);

        if (errors.Count > 0)
        {
            MessageBox.Show(this,
                string.Format(Tr.MsgBatchPartialDetail, summary, string.Join("\n", errors)),
                Tr.DlgPartialFail, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        else
        {
            MessageBox.Show(this,
                string.Format(Tr.MsgBatchSuccessDetail, summary, luaDir),
                Tr.DlgAddSuccess, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    #endregion
}
