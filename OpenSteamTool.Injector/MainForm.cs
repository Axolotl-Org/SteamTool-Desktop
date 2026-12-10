using System.Diagnostics;
using System.IO;
using System.Text.Json;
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
    }

    private void MainForm_Load(object sender, EventArgs e)
    {
        // 自动检测 Steam
        DetectAndSetSteamPath();

        // 加载所有配置（Lua 目录 + 上次 ZIP 信息）
        LoadConfig();

        // 初始化 ZIP 路径（优先使用上次 ZIP，否则找默认包）
        TrySetDefaultZipPath();

        // 加载嵌入的 HTML 信息页（由 Python 在构建时从 Markdown 转换）
        LoadInfoHtml();

        // 刷新所有状态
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
                txtInfo.DocumentText = "<html><body><p>(未找到嵌入的信息资源)</p></body></html>";
            }
        }
        catch (Exception ex)
        {
            txtInfo.DocumentText = $"<html><body><p>(加载信息失败: {ex.Message})</p></body></html>";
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

        MessageBox.Show(this, "请先在「概览」页设置有效的 Steam 安装路径。", "未配置 Steam 路径",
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
        SetStatus("正在检测 Steam 安装...");

        if (SteamDetector.IsSteamInstalled(out var detectedPath))
        {
            _steamPath = detectedPath;
            txtSteamPath.Text = detectedPath;
            SetStatus($"检测到 Steam: {detectedPath}");
        }
        else
        {
            SetStatus("未检测到 Steam 安装，请手动指定路径或下载安装");
            // 显示欢迎/引导对话框
            ShowSteamSetupDialog();
        }
    }

    private void ShowSteamSetupDialog()
    {
        using var form = new Form
        {
            Text = "未检测到 Steam",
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
            Text = "未检测到 Steam 安装。您可以：",
            Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold)
        };

        var btnManual = new Button
        {
            Text = "📂 手动指定安装路径",
            Location = new Point(20, 95),
            Size = new Size(180, 35),
            DialogResult = DialogResult.Yes
        };

        var btnDownload = new Button
        {
            Text = "🌐 前往 Steam 官网下载",
            Location = new Point(220, 95),
            Size = new Size(180, 35),
            DialogResult = DialogResult.No
        };

        var btnClose = new Button
        {
            Text = "暂时跳过",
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
                Description = "选择 Steam 安装目录（应包含 steam.exe）"
            };

            if (fbd.ShowDialog(this) == DialogResult.OK)
            {
                if (SteamDetector.ValidateSteamPath(fbd.SelectedPath))
                {
                    _steamPath = fbd.SelectedPath;
                    txtSteamPath.Text = fbd.SelectedPath;
                    SetStatus($"已设置 Steam 路径: {fbd.SelectedPath}");
                }
                else
                {
                    MessageBox.Show(this,
                        "该目录不是有效的 Steam 安装路径（需要包含 steam.exe、bin/ 和 config/）。",
                        "路径无效", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            lblSteamStatusValue.Text = "未检测";
            lblSteamStatusValue.ForeColor = Color.Orange;
            return;
        }

        if (SteamDetector.ValidateSteamPath(_steamPath))
        {
            lblSteamStatusValue.Text = "✓ 已安装";
            lblSteamStatusValue.ForeColor = Color.Green;
        }
        else
        {
            lblSteamStatusValue.Text = "✗ 路径无效";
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
            Description = "选择 Steam 安装目录",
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
            MessageBox.Show(this, "请输入 Steam 安装路径。", "提示",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!SteamDetector.ValidateSteamPath(path))
        {
            MessageBox.Show(this,
                "该路径不是有效的 Steam 安装目录。请确保 steam.exe、bin/ 和 config/ 都存在。",
                "路径无效", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        _steamPath = path;
        SetStatus($"Steam 路径已设置: {path}");
        RefreshAllStatus();
    }

    private void BtnRefreshStatus_Click(object sender, EventArgs e)
    {
        RefreshAllStatus();
        SetStatus("状态已刷新");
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
            (lblOpenSteamToolStatus, "OpenSteamTool.dll → 根目录: 未知"),
            (lblDwmapiStatus, "dwmapi.dll → 根目录 / bin/: 未知"),
            (lblWinmmStatus, "winmm.dll → 根目录 / bin/: 未知"),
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
                    label.Text = $"{name} → 未检测";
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
    private static string FormatStatus(string name, (bool Root, bool Bin) s) =>
        $"{name} → 根目录:{Tick(s.Root)} bin/:{Tick(s.Bin)}";

    private static string Tick(bool ok) => ok ? "✓" : "✗";

    private static Color PickColor((bool Root, bool Bin) s) =>
        s.Root && s.Bin ? Color.Green : (s.Root || s.Bin ? Color.Orange : Color.Red);

    #endregion

    #region 注入页事件

    private void BtnBrowseZip_Click(object sender, EventArgs e)
    {
        using var ofd = new OpenFileDialog
        {
            Filter = "ZIP 压缩包 (*.zip)|*.zip",
            Title = "选择 OpenSteamTool 发布包"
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
            MessageBox.Show(this, "请选择有效的 OpenSteamTool ZIP 发布包。", "ZIP 无效",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        ClearLog();
        Log($"开始部署...");
        Log($"ZIP: {zipPath}");
        Log($"目标 Steam: {_steamPath}");

        // 如果 Steam 正在运行，提示先关闭
        if (SteamController.IsSteamRunning())
        {
            var confirm = MessageBox.Show(this,
                "Steam 正在运行中。继续部署可能会遇到文件锁定问题。\n是否先关闭 Steam 再继续？",
                "Steam 正在运行",
                MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);

            if (confirm == DialogResult.Cancel)
                return;

            if (confirm == DialogResult.Yes)
            {
                SetStatus("正在停止 Steam...");
                if (!SteamController.StopSteamAsync().Result)
                {
                    Log("⚠ 无法完全停止 Steam，可能部分文件被锁定");
                }
                else
                {
                    Log("✓ Steam 已停止");
                }
            }
        }

        SetStatus("正在部署 DLL 文件...");

        var result = DllInjector.DeployFromZip(zipPath, _steamPath!, chkForceOverwrite.Checked);

        // 显示日志
        foreach (var f in result.DeployedFiles) Log($"✓ 部署: {f}");
        foreach (var f in result.SkippedFiles) Log($"⊘ 跳过: {f}");
        foreach (var e2 in result.Errors) Log($"✗ 错误: {e2}");

        Log($"--- {result.Summary} ---");

        // 记录这次使用的 ZIP 和 DLL 列表到配置（便于下次启动时正确显示状态）
        _lastZipPath = zipPath;
        _lastDllNames = DllInjector.ExtractDllNamesFromZip(zipPath);
        SaveConfig();

        if (result.Success)
        {
            SetStatus("部署完成！");
            MessageBox.Show(this, $"部署成功完成！\n\n{result.Summary}", "部署成功",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        else
        {
            SetStatus("部署有错误");
            MessageBox.Show(this, $"部署完成，但存在错误：\n\n{result.Summary}", "部分失败",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        RefreshDllStatusDisplay();
    }

    private async void BtnStopSteam_Click(object sender, EventArgs e)
    {
        SetStatus("正在停止 Steam...");
        Enabled = false;

        try
        {
            var success = await SteamController.StopSteamAsync();
            if (success)
            {
                Log("✓ Steam 已停止");
                SetStatus("Steam 已停止");
            }
            else
            {
                Log("⚠ 无法完全停止 Steam");
                SetStatus("停止 Steam 失败");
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

        SetStatus("正在启动 Steam...");
        Enabled = false;

        try
        {
            var success = await SteamController.StartSteamAsync(_steamPath!);
            if (success)
            {
                Log("✓ Steam 已启动");
                SetStatus("Steam 已启动");
            }
            else
            {
                Log("✗ 启动 Steam 失败");
                SetStatus("启动 Steam 失败");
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
                $"以下 DLL 尚未部署：\n{string.Join("\n", missing)}\n\n是否仍要继续重启 Steam？",
                "DLL 未完全部署",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes)
                return;
        }

        ClearLog();
        Log("=== 注入验证测试 ===");
        Log("步骤 1: 停止 Steam...");
        SetStatus("正在停止 Steam...");
        Enabled = false;

        try
        {
            // 停止
            await SteamController.StopSteamAsync();
            await Task.Delay(500);
            Log("✓ Steam 已停止");

            // 启动
            Log("步骤 2: 启动 Steam...");
            SetStatus("正在启动 Steam...");

            await SteamController.StartSteamAsync(_steamPath!);
            Log("✓ Steam 已启动（等待 5 秒让 DLL 加载）");
            await Task.Delay(5000);

            // 检测
            Log("步骤 3: 检查注入是否成功...");
            SetStatus("正在检测注入...");

            bool steamRunning = SteamController.IsSteamRunning();

            // 验证 DLL 文件存在
            var deploymentStatus = DllInjector.CheckDeploymentStatus(_steamPath!);
            bool dllOk = deploymentStatus.GetValueOrDefault("OpenSteamTool.dll").Root &&
                         deploymentStatus.GetValueOrDefault("dwmapi.dll").Root;

            if (steamRunning && dllOk)
            {
                Log("✓ Steam 运行中 + DLL 文件已就位");
                Log("✓ 注入应该成功！如果 Steam 正常启动，说明 hook 工作正常");
                SetStatus("注入验证完成 ✓");

                MessageBox.Show(this,
                    "Steam 已成功重启，DLL 注入应该已生效。\n\n" +
                    "如果 Steam 正常启动且 Lua 脚本生效，说明注入成功！",
                    "注入验证", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else if (!steamRunning)
            {
                Log("✗ Steam 没有在运行");
                MessageBox.Show(this, "Steam 未能成功启动。请检查 DLL 文件是否有损坏或版本不兼容。",
                    "启动失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                Log("⚠ Steam 运行中，但 DLL 文件缺失");
                MessageBox.Show(this,
                    "Steam 已启动，但 DLL 文件未完全部署。请检查部署步骤。",
                    "部分问题", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
        lblSteamRunningValue.Text = running ? "● 运行中" : "未运行";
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
                $"无法打开浏览器：{ex.Message}\n\n请手动访问:\nhttps://github.com/Axolotl-Org/steamtool-desktop/issues",
                "打开失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
        SetStatus("Lua 脚本列表已刷新");
    }

    private void BtnOpenLuaDir_Click(object sender, EventArgs e)
    {
        var luaDir = GetCurrentLuaDir();
        if (string.IsNullOrEmpty(luaDir))
        {
            MessageBox.Show(this, "请先设置有效的 Lua 脚本目录。", "未配置",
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
            MessageBox.Show(this, $"无法打开目录: {ex.Message}", "错误",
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
            Description = "选择 Lua 脚本存放目录",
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
            Description = "选择 Lua 脚本存放目录",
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
            SetStatus("已恢复默认 Lua 目录（Steam/config/lua）");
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
            MessageBox.Show(this, $"路径格式不合法：{path}\n\n{ex.Message}", "路径无效",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }

        try
        {
            Directory.CreateDirectory(path);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"无法访问该目录：{path}\n\n{ex.Message}", "目录无效",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }

        _customLuaDir = path;
        SaveConfig();
        SetStatus($"Lua 目录已设置: {path}");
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
            catch { txtScriptContent.Text = "(无法读取文件)"; }
        }
    }

    private void BtnImportLua_Click(object sender, EventArgs e)
    {
        var luaDir = GetCurrentLuaDir();
        if (string.IsNullOrEmpty(luaDir))
        {
            MessageBox.Show(this, "请先设置有效的 Lua 脚本目录。", "未配置",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var ofd = new OpenFileDialog
        {
            Filter = "Lua 脚本 (*.lua)|*.lua",
            Title = "选择 Lua 脚本导入",
            Multiselect = true
        };

        if (ofd.ShowDialog(this) == DialogResult.OK)
        {
            var results = LuaManager.ImportScriptsTo(ofd.FileNames, luaDir, true);
            var success = results.Count(r => r.Success);
            var failed = results.Count - success;

            RefreshLuaDisplay();
            SetStatus($"导入完成: 成功 {success}，失败 {failed}");

            if (failed > 0)
            {
                var errorMsg = string.Join("\n",
                    results.Where(r => !r.Success).Select(r => $"{r.FileName}: {r.Error}"));
                MessageBox.Show(this, errorMsg, "部分导入失败",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                MessageBox.Show(this, $"成功导入 {success} 个 Lua 脚本！", "导入成功",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }

    private void BtnDeleteLua_Click(object sender, EventArgs e)
    {
        if (listScripts.SelectedItems.Count == 0)
        {
            MessageBox.Show(this, "请先选择要删除的脚本。", "提示",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var fileName = listScripts.SelectedItems[0].Text;
        var confirm = MessageBox.Show(this,
            $"确定要删除脚本「{fileName}」吗？",
            "确认删除", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes) return;

        var fullPath = listScripts.SelectedItems[0].Tag as string;
        if (fullPath != null && File.Exists(fullPath))
        {
            try
            {
                File.Delete(fullPath);
                RefreshLuaDisplay();
                txtScriptContent.Clear();
                SetStatus($"已删除: {fileName}");
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, $"删除失败: {ex.Message}", "错误",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    private void BtnEditLua_Click(object sender, EventArgs e)
    {
        if (listScripts.SelectedItems.Count == 0)
        {
            MessageBox.Show(this, "请先选择要编辑的脚本。", "提示",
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
            SetStatus($"已打开编辑器: {Path.GetFileName(path)}");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"无法打开编辑器: {ex.Message}", "错误",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnQuickAddCreate_Click(object sender, EventArgs e)
    {
        var luaDir = GetCurrentLuaDir();
        if (string.IsNullOrEmpty(luaDir))
        {
            MessageBox.Show(this, "请先设置有效的 Lua 脚本目录。", "未配置",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!int.TryParse(txtQuickAddAppId.Text.Trim(), out var appId) || appId <= 0)
        {
            MessageBox.Show(this, "请输入有效的 AppId（正整数）。", "AppId 无效",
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
            $"将创建脚本:\n{Path.Combine(luaDir, fileName)}\n\n内容:\n{content}\n\n是否继续？",
            "确认创建", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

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

            SetStatus($"✓ 已创建脚本: {fileName}");
            MessageBox.Show(this,
                $"✓ 脚本已创建！\n\n路径: {targetFile}\n\nOpenSteamTool 会自动热重载，无需重启 Steam。",
                "创建成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"创建失败: {ex.Message}", "错误",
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
            MessageBox.Show(this, "请输入搜索关键词。", "提示",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        SetStatus($"正在搜索「{keyword}」...");
        Enabled = false;
        btnSearchGame.Enabled = false;
        lblSearchInfo.Text = "搜索中...";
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

            lblSearchInfo.Text = $"找到 {results.Count} 个结果";
            SetStatus($"搜索完成，找到 {results.Count} 个游戏");
        }
        catch (Exception ex)
        {
            lblSearchInfo.Text = "搜索失败";
            MessageBox.Show(this, $"搜索失败: {ex.Message}", "错误",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
            SetStatus("搜索失败");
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
            MessageBox.Show(this, "请先选择要添加的游戏。", "提示",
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
            MessageBox.Show(this, "搜索结果为空，请先搜索游戏。", "提示",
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
                $"即将批量添加 {games.Count} 个游戏的 Lua 脚本。\n是否继续？",
                "批量添加", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;
        }

        AddGamesToLua(games);
    }

    private void AddGamesToLua(List<SteamGameSearchResult> games)
    {
        var luaDir = GetCurrentLuaDir();
        if (string.IsNullOrEmpty(luaDir))
        {
            MessageBox.Show(this, "请先设置有效的 Lua 脚本目录。", "未配置",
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

        var summary = $"成功创建 {successCount} 个脚本";
        if (skippedCount > 0) summary += $"，跳过 {skippedCount} 个已存在";
        if (errors.Count > 0) summary += $"，{errors.Count} 个失败";

        SetStatus(summary);

        if (errors.Count > 0)
        {
            MessageBox.Show(this,
                $"{summary}\n\n失败详情:\n{string.Join("\n", errors)}",
                "部分失败", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        else
        {
            MessageBox.Show(this,
                $"✓ {summary}！\n\n脚本已创建在:\n{luaDir}\n\nOpenSteamTool 会自动热重载。",
                "添加成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    #endregion
}
