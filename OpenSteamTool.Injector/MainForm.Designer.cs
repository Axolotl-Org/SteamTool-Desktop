namespace OpenSteamTool.Injector;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
            components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        tabControl = new TabControl();
        tabOverview = new TabPage();
        tabInject = new TabPage();
        tabLua = new TabPage();
        tabSearch = new TabPage();
        tabInfo = new TabPage();
        txtInfo = new WebBrowser();
        statusStrip = new StatusStrip();
        statusLabel = new ToolStripStatusLabel();

        // === 概览页 ===
        lblSteamStatus = new Label();
        lblSteamStatusValue = new Label();
        lblSteamPath = new Label();
        txtSteamPath = new TextBox();
        btnBrowseSteam = new Button();
        btnApplySteamPath = new Button();
        grpDllStatus = new GroupBox();
        lblOpenSteamToolStatus = new Label();
        lblDwmapiStatus = new Label();
        lblWinmmStatus = new Label();
        btnRefreshStatus = new Button();

        // === 注入页 ===
        lblZipPath = new Label();
        txtZipPath = new TextBox();
        btnBrowseZip = new Button();
        btnDeploy = new Button();
        chkForceOverwrite = new CheckBox();
        grpResult = new GroupBox();
        txtDeployLog = new TextBox();
        grpControlSteam = new GroupBox();
        btnStopSteam = new Button();
        btnStartSteam = new Button();
        lblSteamRunning = new Label();
        lblSteamRunningValue = new Label();
        btnTestInject = new Button();
        btnHelp = new Button();

        // === Lua 页 ===
        lblLuaDir = new Label();
        txtLuaDir = new TextBox();
        btnBrowseLuaDir = new Button();
        btnApplyLuaDir = new Button();
        btnRefreshLua = new Button();
        btnOpenLuaDir = new Button();
        grpScripts = new GroupBox();
        listScripts = new ListView();
        colFileName = new ColumnHeader();
        colSize = new ColumnHeader();
        colModified = new ColumnHeader();
        btnImportLua = new Button();
        btnDeleteLua = new Button();
        btnEditLua = new Button();
        grpQuickAdd = new GroupBox();
        lblQuickAddAppId = new Label();
        txtQuickAddAppId = new TextBox();
        lblQuickAddDepotKey = new Label();
        txtQuickAddDepotKey = new TextBox();
        lblQuickAddToken = new Label();
        txtQuickAddToken = new TextBox();
        btnQuickAddCreate = new Button();
        grpScriptContent = new GroupBox();
        txtScriptContent = new TextBox();

        // === 搜索页 ===
        lblSearchKeyword = new Label();
        txtSearchKeyword = new TextBox();
        btnSearchGame = new Button();
        chkAddExisting = new CheckBox();
        // 搜索页 - Lua 目录（与 Lua 页同步）
        lblLuaDirSearch = new Label();
        txtLuaDirSearch = new TextBox();
        btnBrowseLuaDirSearch = new Button();
        btnApplyLuaDirSearch = new Button();
        grpSearchResults = new GroupBox();
        listSearchResults = new ListView();
        colSearchName = new ColumnHeader();
        colSearchAppId = new ColumnHeader();
        colSearchPrice = new ColumnHeader();
        colSearchDeveloper = new ColumnHeader();
        btnAddSelectedGame = new Button();
        btnAddAllGames = new Button();
        lblSearchInfo = new Label();

        tabControl.SuspendLayout();
        tabOverview.SuspendLayout();
        tabInject.SuspendLayout();
        tabLua.SuspendLayout();
        tabSearch.SuspendLayout();
        tabInfo.SuspendLayout();
        grpDllStatus.SuspendLayout();
        grpResult.SuspendLayout();
        grpControlSteam.SuspendLayout();
        grpScripts.SuspendLayout();
        grpQuickAdd.SuspendLayout();
        grpScriptContent.SuspendLayout();
        grpSearchResults.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();

        // tabControl
        tabControl.Controls.Add(tabOverview);
        tabControl.Controls.Add(tabInject);
        tabControl.Controls.Add(tabLua);
        tabControl.Controls.Add(tabSearch);
        tabControl.Controls.Add(tabInfo);
        tabControl.Dock = DockStyle.Fill;
        tabControl.Location = new Point(0, 0);
        tabControl.Name = "tabControl";
        tabControl.SelectedIndex = 0;
        tabControl.Size = new Size(720, 520);
        tabControl.TabIndex = 0;

        // tabOverview
        tabOverview.Text = "概览";
        tabOverview.Controls.Add(grpDllStatus);
        tabOverview.Controls.Add(btnRefreshStatus);
        tabOverview.Controls.Add(btnApplySteamPath);
        tabOverview.Controls.Add(btnBrowseSteam);
        tabOverview.Controls.Add(txtSteamPath);
        tabOverview.Controls.Add(lblSteamPath);
        tabOverview.Controls.Add(lblSteamStatusValue);
        tabOverview.Controls.Add(lblSteamStatus);
        tabOverview.Padding = new Padding(10);
        tabOverview.Location = new Point(4, 26);
        tabOverview.Name = "tabOverview";
        tabOverview.Size = new Size(712, 490);
        tabOverview.TabIndex = 0;
        tabOverview.UseVisualStyleBackColor = true;

        // tabInject
        tabInject.Text = "DLL 注入";
        tabInject.Controls.Add(btnHelp);
        tabInject.Controls.Add(grpControlSteam);
        tabInject.Controls.Add(grpResult);
        tabInject.Controls.Add(chkForceOverwrite);
        tabInject.Controls.Add(btnDeploy);
        tabInject.Controls.Add(btnBrowseZip);
        tabInject.Controls.Add(txtZipPath);
        tabInject.Controls.Add(lblZipPath);
        tabInject.Padding = new Padding(10);
        tabInject.Location = new Point(4, 26);
        tabInject.Name = "tabInject";
        tabInject.Size = new Size(712, 490);
        tabInject.TabIndex = 1;
        tabInject.UseVisualStyleBackColor = true;

        // tabLua
        tabLua.Text = "Lua 脚本";
        tabLua.Controls.Add(grpScriptContent);
        tabLua.Controls.Add(grpQuickAdd);
        tabLua.Controls.Add(grpScripts);
        tabLua.Controls.Add(btnApplyLuaDir);
        tabLua.Controls.Add(btnBrowseLuaDir);
        tabLua.Controls.Add(txtLuaDir);
        tabLua.Controls.Add(lblLuaDir);
        tabLua.Padding = new Padding(10);
        tabLua.Location = new Point(4, 26);
        tabLua.Name = "tabLua";
        tabLua.Size = new Size(712, 490);
        tabLua.TabIndex = 2;
        tabLua.UseVisualStyleBackColor = true;

        // tabSearch
        tabSearch.Text = "游戏搜索";
        tabSearch.Controls.Add(grpSearchResults);
        tabSearch.Controls.Add(chkAddExisting);
        tabSearch.Controls.Add(btnSearchGame);
        tabSearch.Controls.Add(txtSearchKeyword);
        tabSearch.Controls.Add(lblSearchKeyword);
        tabSearch.Controls.Add(btnApplyLuaDirSearch);
        tabSearch.Controls.Add(btnBrowseLuaDirSearch);
        tabSearch.Controls.Add(txtLuaDirSearch);
        tabSearch.Controls.Add(lblLuaDirSearch);
        tabSearch.Padding = new Padding(10);
        tabSearch.Location = new Point(4, 26);
        tabSearch.Name = "tabSearch";
        tabSearch.Size = new Size(712, 490);
        tabSearch.TabIndex = 3;
        tabSearch.UseVisualStyleBackColor = true;

        // tabInfo
        tabInfo.Text = "下载 & 信息";
        tabInfo.Controls.Add(txtInfo);
        tabInfo.Padding = new Padding(10);
        tabInfo.Location = new Point(4, 26);
        tabInfo.Name = "tabInfo";
        tabInfo.Size = new Size(712, 490);
        tabInfo.TabIndex = 4;
        tabInfo.UseVisualStyleBackColor = true;

        // txtInfo
        txtInfo.Dock = DockStyle.Fill;
        txtInfo.Location = new Point(10, 10);
        txtInfo.MinimumSize = new Size(20, 20);
        txtInfo.Name = "txtInfo";
        txtInfo.Size = new Size(692, 470);
        txtInfo.TabIndex = 0;

        // statusStrip
        statusStrip.Items.Add(statusLabel);
        statusStrip.Location = new Point(0, 520);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(720, 22);
        statusStrip.TabIndex = 1;

        // statusLabel
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(32, 17);
        statusLabel.Text = "就绪";

        // === 概览页控件布局 ===

        // lblSteamStatus
        lblSteamStatus.AutoSize = true;
        lblSteamStatus.Location = new Point(15, 20);
        lblSteamStatus.Name = "lblSteamStatus";
        lblSteamStatus.Size = new Size(68, 19);
        lblSteamStatus.TabIndex = 0;
        lblSteamStatus.Text = "Steam 状态:";

        // lblSteamStatusValue
        lblSteamStatusValue.AutoSize = true;
        lblSteamStatusValue.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold);
        lblSteamStatusValue.Location = new Point(85, 20);
        lblSteamStatusValue.Name = "lblSteamStatusValue";
        lblSteamStatusValue.Size = new Size(48, 19);
        lblSteamStatusValue.TabIndex = 1;
        lblSteamStatusValue.Text = "未检测";

        // lblSteamPath
        lblSteamPath.AutoSize = true;
        lblSteamPath.Location = new Point(15, 55);
        lblSteamPath.Name = "lblSteamPath";
        lblSteamPath.Size = new Size(68, 19);
        lblSteamPath.TabIndex = 2;
        lblSteamPath.Text = "安装路径:";

        // txtSteamPath
        txtSteamPath.Location = new Point(85, 52);
        txtSteamPath.Name = "txtSteamPath";
        txtSteamPath.ReadOnly = true;
        txtSteamPath.Size = new Size(480, 25);
        txtSteamPath.TabIndex = 3;

        // btnBrowseSteam
        btnBrowseSteam.Location = new Point(575, 51);
        btnBrowseSteam.Name = "btnBrowseSteam";
        btnBrowseSteam.Size = new Size(60, 27);
        btnBrowseSteam.TabIndex = 4;
        btnBrowseSteam.Text = "浏览...";
        btnBrowseSteam.UseVisualStyleBackColor = true;
        btnBrowseSteam.Click += BtnBrowseSteam_Click;

        // btnApplySteamPath
        btnApplySteamPath.Location = new Point(641, 51);
        btnApplySteamPath.Name = "btnApplySteamPath";
        btnApplySteamPath.Size = new Size(60, 27);
        btnApplySteamPath.TabIndex = 5;
        btnApplySteamPath.Text = "应用";
        btnApplySteamPath.UseVisualStyleBackColor = true;
        btnApplySteamPath.Click += BtnApplySteamPath_Click;

        // grpDllStatus
        grpDllStatus.Controls.Add(lblOpenSteamToolStatus);
        grpDllStatus.Controls.Add(lblDwmapiStatus);
        grpDllStatus.Controls.Add(lblWinmmStatus);
        grpDllStatus.Location = new Point(15, 95);
        grpDllStatus.Name = "grpDllStatus";
        grpDllStatus.Size = new Size(685, 140);
        grpDllStatus.TabIndex = 6;
        grpDllStatus.TabStop = false;
        grpDllStatus.Text = "DLL 部署状态";

        // lblOpenSteamToolStatus
        lblOpenSteamToolStatus.AutoSize = true;
        lblOpenSteamToolStatus.Font = new Font("Microsoft YaHei UI", 9F);
        lblOpenSteamToolStatus.Location = new Point(20, 35);
        lblOpenSteamToolStatus.Name = "lblOpenSteamToolStatus";
        lblOpenSteamToolStatus.Size = new Size(300, 19);
        lblOpenSteamToolStatus.TabIndex = 0;
        lblOpenSteamToolStatus.Text = "OpenSteamTool.dll → 根目录: 未知";

        // lblDwmapiStatus
        lblDwmapiStatus.AutoSize = true;
        lblDwmapiStatus.Font = new Font("Microsoft YaHei UI", 9F);
        lblDwmapiStatus.Location = new Point(20, 65);
        lblDwmapiStatus.Name = "lblDwmapiStatus";
        lblDwmapiStatus.Size = new Size(200, 19);
        lblDwmapiStatus.TabIndex = 1;
        lblDwmapiStatus.Text = "dwmapi.dll → bin/: 未知";

        // lblWinmmStatus
        lblWinmmStatus.AutoSize = true;
        lblWinmmStatus.Font = new Font("Microsoft YaHei UI", 9F);
        lblWinmmStatus.Location = new Point(20, 95);
        lblWinmmStatus.Name = "lblWinmmStatus";
        lblWinmmStatus.Size = new Size(180, 19);
        lblWinmmStatus.TabIndex = 2;
        lblWinmmStatus.Text = "winmm.dll → bin/: 未知";

        // btnRefreshStatus
        btnRefreshStatus.Location = new Point(15, 245);
        btnRefreshStatus.Name = "btnRefreshStatus";
        btnRefreshStatus.Size = new Size(120, 32);
        btnRefreshStatus.TabIndex = 7;
        btnRefreshStatus.Text = "刷新状态";
        btnRefreshStatus.UseVisualStyleBackColor = true;
        btnRefreshStatus.Click += BtnRefreshStatus_Click;

        // === 注入页控件布局 ===

        // lblZipPath
        lblZipPath.AutoSize = true;
        lblZipPath.Location = new Point(15, 20);
        lblZipPath.Name = "lblZipPath";
        lblZipPath.Size = new Size(56, 19);
        lblZipPath.TabIndex = 0;
        lblZipPath.Text = "ZIP 包:";

        // txtZipPath
        txtZipPath.Location = new Point(80, 17);
        txtZipPath.Name = "txtZipPath";
        txtZipPath.Size = new Size(485, 25);
        txtZipPath.TabIndex = 1;

        // btnBrowseZip
        btnBrowseZip.Location = new Point(571, 16);
        btnBrowseZip.Name = "btnBrowseZip";
        btnBrowseZip.Size = new Size(60, 27);
        btnBrowseZip.TabIndex = 2;
        btnBrowseZip.Text = "浏览...";
        btnBrowseZip.UseVisualStyleBackColor = true;
        btnBrowseZip.Click += BtnBrowseZip_Click;

        // chkForceOverwrite
        chkForceOverwrite.AutoSize = true;
        chkForceOverwrite.Checked = true;
        chkForceOverwrite.CheckState = CheckState.Checked;
        chkForceOverwrite.Location = new Point(15, 55);
        chkForceOverwrite.Name = "chkForceOverwrite";
        chkForceOverwrite.Size = new Size(160, 23);
        chkForceOverwrite.TabIndex = 3;
        chkForceOverwrite.Text = "强制覆盖已有文件";
        chkForceOverwrite.UseVisualStyleBackColor = true;

        // btnDeploy
        btnDeploy.Location = new Point(15, 85);
        btnDeploy.Name = "btnDeploy";
        btnDeploy.Size = new Size(160, 40);
        btnDeploy.TabIndex = 4;
        btnDeploy.Text = "🚀 部署 DLL";
        btnDeploy.UseVisualStyleBackColor = true;
        btnDeploy.Click += BtnDeploy_Click;

        // grpResult
        grpResult.Controls.Add(txtDeployLog);
        grpResult.Location = new Point(15, 135);
        grpResult.Name = "grpResult";
        grpResult.Size = new Size(685, 200);
        grpResult.TabIndex = 5;
        grpResult.TabStop = false;
        grpResult.Text = "部署日志";

        // txtDeployLog
        txtDeployLog.BackColor = Color.Black;
        txtDeployLog.ForeColor = Color.LightGreen;
        txtDeployLog.Font = new Font("Consolas", 9F);
        txtDeployLog.Location = new Point(10, 22);
        txtDeployLog.Multiline = true;
        txtDeployLog.Name = "txtDeployLog";
        txtDeployLog.ReadOnly = true;
        txtDeployLog.ScrollBars = ScrollBars.Vertical;
        txtDeployLog.Size = new Size(665, 168);
        txtDeployLog.TabIndex = 0;

        // grpControlSteam
        grpControlSteam.Controls.Add(btnTestInject);
        grpControlSteam.Controls.Add(lblSteamRunning);
        grpControlSteam.Controls.Add(lblSteamRunningValue);
        grpControlSteam.Controls.Add(btnStopSteam);
        grpControlSteam.Controls.Add(btnStartSteam);
        grpControlSteam.Location = new Point(15, 345);
        grpControlSteam.Name = "grpControlSteam";
        grpControlSteam.Size = new Size(685, 90);
        grpControlSteam.TabIndex = 6;
        grpControlSteam.TabStop = false;
        grpControlSteam.Text = "Steam 控制 & 注入检测";

        // lblSteamRunning
        lblSteamRunning.AutoSize = true;
        lblSteamRunning.Location = new Point(15, 30);
        lblSteamRunning.Name = "lblSteamRunning";
        lblSteamRunning.Size = new Size(80, 19);
        lblSteamRunning.TabIndex = 0;
        lblSteamRunning.Text = "Steam 进程:";

        // lblSteamRunningValue
        lblSteamRunningValue.AutoSize = true;
        lblSteamRunningValue.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold);
        lblSteamRunningValue.Location = new Point(98, 30);
        lblSteamRunningValue.Name = "lblSteamRunningValue";
        lblSteamRunningValue.Size = new Size(48, 19);
        lblSteamRunningValue.TabIndex = 1;
        lblSteamRunningValue.Text = "未运行";

        // btnStartSteam
        btnStartSteam.Location = new Point(200, 25);
        btnStartSteam.Name = "btnStartSteam";
        btnStartSteam.Size = new Size(100, 30);
        btnStartSteam.TabIndex = 2;
        btnStartSteam.Text = "启动 Steam";
        btnStartSteam.UseVisualStyleBackColor = true;
        btnStartSteam.Click += BtnStartSteam_Click;

        // btnStopSteam
        btnStopSteam.Location = new Point(306, 25);
        btnStopSteam.Name = "btnStopSteam";
        btnStopSteam.Size = new Size(100, 30);
        btnStopSteam.TabIndex = 3;
        btnStopSteam.Text = "停止 Steam";
        btnStopSteam.UseVisualStyleBackColor = true;
        btnStopSteam.Click += BtnStopSteam_Click;

        // btnTestInject
        btnTestInject.Location = new Point(412, 25);
        btnTestInject.Name = "btnTestInject";
        btnTestInject.Size = new Size(260, 30);
        btnTestInject.TabIndex = 4;
        btnTestInject.Text = "🔄 停止并重启 Steam 以验证注入";
        btnTestInject.UseVisualStyleBackColor = true;
        btnTestInject.Click += BtnTestInject_Click;

        // btnHelp
        btnHelp.Location = new Point(555, 445);
        btnHelp.Name = "btnHelp";
        btnHelp.Size = new Size(140, 32);
        btnHelp.TabIndex = 7;
        btnHelp.Text = "💬 需要帮助？";
        btnHelp.UseVisualStyleBackColor = true;
        btnHelp.Click += BtnHelp_Click;

        // === Lua 页控件布局 ===

        // lblLuaDir
        lblLuaDir.AutoSize = true;
        lblLuaDir.Location = new Point(15, 20);
        lblLuaDir.Name = "lblLuaDir";
        lblLuaDir.Size = new Size(80, 19);
        lblLuaDir.TabIndex = 0;
        lblLuaDir.Text = "Lua 目录:";

        // txtLuaDir
        txtLuaDir.Location = new Point(100, 17);
        txtLuaDir.Name = "txtLuaDir";
        txtLuaDir.Size = new Size(440, 25);
        txtLuaDir.TabIndex = 1;
        txtLuaDir.TextChanged += TxtLuaDir_TextChanged;

        // btnBrowseLuaDir
        btnBrowseLuaDir.Location = new Point(546, 16);
        btnBrowseLuaDir.Name = "btnBrowseLuaDir";
        btnBrowseLuaDir.Size = new Size(60, 27);
        btnBrowseLuaDir.TabIndex = 2;
        btnBrowseLuaDir.Text = "浏览...";
        btnBrowseLuaDir.UseVisualStyleBackColor = true;
        btnBrowseLuaDir.Click += BtnBrowseLuaDir_Click;

        // btnApplyLuaDir
        btnApplyLuaDir.Location = new Point(612, 16);
        btnApplyLuaDir.Name = "btnApplyLuaDir";
        btnApplyLuaDir.Size = new Size(88, 27);
        btnApplyLuaDir.TabIndex = 3;
        btnApplyLuaDir.Text = "✓ 应用";
        btnApplyLuaDir.UseVisualStyleBackColor = true;
        btnApplyLuaDir.Click += BtnApplyLuaDir_Click;

        // btnRefreshLua - 移到 grpScripts 右上角
        btnRefreshLua.Location = new Point(320, 20);
        btnRefreshLua.Name = "btnRefreshLua";
        btnRefreshLua.Size = new Size(55, 24);
        btnRefreshLua.TabIndex = 2;
        btnRefreshLua.Text = "刷新";
        btnRefreshLua.UseVisualStyleBackColor = true;
        btnRefreshLua.Click += BtnRefreshLua_Click;

        // btnOpenLuaDir - 移到 grpScripts 右上角
        btnOpenLuaDir.Location = new Point(380, 20);
        btnOpenLuaDir.Name = "btnOpenLuaDir";
        btnOpenLuaDir.Size = new Size(55, 24);
        btnOpenLuaDir.TabIndex = 3;
        btnOpenLuaDir.Text = "打开";
        btnOpenLuaDir.UseVisualStyleBackColor = true;
        btnOpenLuaDir.Click += BtnOpenLuaDir_Click;

        // grpScripts
        grpScripts.Controls.Add(btnOpenLuaDir);
        grpScripts.Controls.Add(btnRefreshLua);
        grpScripts.Controls.Add(listScripts);
        grpScripts.Controls.Add(btnImportLua);
        grpScripts.Controls.Add(btnDeleteLua);
        grpScripts.Controls.Add(btnEditLua);
        grpScripts.Location = new Point(15, 50);
        grpScripts.Name = "grpScripts";
        grpScripts.Size = new Size(440, 270);
        grpScripts.TabIndex = 4;
        grpScripts.TabStop = false;
        grpScripts.Text = "已安装脚本";

        // listScripts
        listScripts.Columns.AddRange(new[] { colFileName, colSize, colModified });
        listScripts.FullRowSelect = true;
        listScripts.GridLines = true;
        listScripts.HeaderStyle = ColumnHeaderStyle.Nonclickable;
        listScripts.HideSelection = false;
        listScripts.Location = new Point(10, 52);
        listScripts.MultiSelect = false;
        listScripts.Name = "listScripts";
        listScripts.ShowItemToolTips = true;
        listScripts.Size = new Size(420, 162);
        listScripts.TabIndex = 0;
        listScripts.UseCompatibleStateImageBehavior = false;
        listScripts.View = View.Details;
        listScripts.SelectedIndexChanged += ListScripts_SelectedIndexChanged;

        // colFileName
        colFileName.Text = "文件名";
        colFileName.Width = 160;
        // colSize
        colSize.Text = "大小";
        colSize.Width = 70;
        // colModified
        colModified.Text = "修改时间";
        colModified.Width = 160;

        // btnImportLua
        btnImportLua.Location = new Point(10, 224);
        btnImportLua.Name = "btnImportLua";
        btnImportLua.Size = new Size(120, 36);
        btnImportLua.TabIndex = 1;
        btnImportLua.Text = "📥 导入脚本";
        btnImportLua.UseVisualStyleBackColor = true;
        btnImportLua.Click += BtnImportLua_Click;

        // btnEditLua
        btnEditLua.Location = new Point(136, 224);
        btnEditLua.Name = "btnEditLua";
        btnEditLua.Size = new Size(120, 36);
        btnEditLua.TabIndex = 2;
        btnEditLua.Text = "✏️ 编辑";
        btnEditLua.UseVisualStyleBackColor = true;
        btnEditLua.Click += BtnEditLua_Click;

        // btnDeleteLua
        btnDeleteLua.Location = new Point(262, 224);
        btnDeleteLua.Name = "btnDeleteLua";
        btnDeleteLua.Size = new Size(120, 36);
        btnDeleteLua.TabIndex = 3;
        btnDeleteLua.Text = "🗑️ 删除";
        btnDeleteLua.UseVisualStyleBackColor = true;
        btnDeleteLua.Click += BtnDeleteLua_Click;

        // grpQuickAdd
        grpQuickAdd.Controls.Add(btnQuickAddCreate);
        grpQuickAdd.Controls.Add(txtQuickAddToken);
        grpQuickAdd.Controls.Add(lblQuickAddToken);
        grpQuickAdd.Controls.Add(txtQuickAddDepotKey);
        grpQuickAdd.Controls.Add(lblQuickAddDepotKey);
        grpQuickAdd.Controls.Add(txtQuickAddAppId);
        grpQuickAdd.Controls.Add(lblQuickAddAppId);
        grpQuickAdd.Location = new Point(465, 50);
        grpQuickAdd.Name = "grpQuickAdd";
        grpQuickAdd.Size = new Size(235, 270);
        grpQuickAdd.TabIndex = 5;
        grpQuickAdd.TabStop = false;
        grpQuickAdd.Text = "快速创建脚本";

        // lblQuickAddAppId
        lblQuickAddAppId.AutoSize = true;
        lblQuickAddAppId.Location = new Point(10, 30);
        lblQuickAddAppId.Name = "lblQuickAddAppId";
        lblQuickAddAppId.Size = new Size(54, 19);
        lblQuickAddAppId.TabIndex = 0;
        lblQuickAddAppId.Text = "AppId:";

        // txtQuickAddAppId
        txtQuickAddAppId.Location = new Point(10, 53);
        txtQuickAddAppId.Name = "txtQuickAddAppId";
        txtQuickAddAppId.Size = new Size(215, 25);
        txtQuickAddAppId.TabIndex = 1;

        // lblQuickAddDepotKey
        lblQuickAddDepotKey.AutoSize = true;
        lblQuickAddDepotKey.Location = new Point(10, 83);
        lblQuickAddDepotKey.Name = "lblQuickAddDepotKey";
        lblQuickAddDepotKey.Size = new Size(73, 19);
        lblQuickAddDepotKey.TabIndex = 2;
        lblQuickAddDepotKey.Text = "DepotKey:";

        // txtQuickAddDepotKey
        txtQuickAddDepotKey.Location = new Point(10, 106);
        txtQuickAddDepotKey.Name = "txtQuickAddDepotKey";
        txtQuickAddDepotKey.Size = new Size(215, 25);
        txtQuickAddDepotKey.TabIndex = 3;

        // lblQuickAddToken
        lblQuickAddToken.AutoSize = true;
        lblQuickAddToken.Location = new Point(10, 136);
        lblQuickAddToken.Name = "lblQuickAddToken";
        lblQuickAddToken.Size = new Size(50, 19);
        lblQuickAddToken.TabIndex = 4;
        lblQuickAddToken.Text = "Token:";

        // txtQuickAddToken
        txtQuickAddToken.Location = new Point(10, 159);
        txtQuickAddToken.Name = "txtQuickAddToken";
        txtQuickAddToken.Size = new Size(215, 25);
        txtQuickAddToken.TabIndex = 5;

        // btnQuickAddCreate
        btnQuickAddCreate.Location = new Point(10, 200);
        btnQuickAddCreate.Name = "btnQuickAddCreate";
        btnQuickAddCreate.Size = new Size(215, 40);
        btnQuickAddCreate.TabIndex = 6;
        btnQuickAddCreate.Text = "📝 创建脚本";
        btnQuickAddCreate.UseVisualStyleBackColor = true;
        btnQuickAddCreate.Click += BtnQuickAddCreate_Click;

        // grpScriptContent
        grpScriptContent.Controls.Add(txtScriptContent);
        grpScriptContent.Location = new Point(15, 330);
        grpScriptContent.Name = "grpScriptContent";
        grpScriptContent.Size = new Size(685, 140);
        grpScriptContent.TabIndex = 6;
        grpScriptContent.TabStop = false;
        grpScriptContent.Text = "脚本内容预览";

        // txtScriptContent
        txtScriptContent.BackColor = Color.White;
        txtScriptContent.Font = new Font("Consolas", 9F);
        txtScriptContent.Location = new Point(10, 22);
        txtScriptContent.Multiline = true;
        txtScriptContent.Name = "txtScriptContent";
        txtScriptContent.ReadOnly = true;
        txtScriptContent.ScrollBars = ScrollBars.Vertical;
        txtScriptContent.Size = new Size(665, 108);
        txtScriptContent.TabIndex = 0;

        // === 搜索页控件布局 ===

        // lblSearchKeyword
        lblSearchKeyword.AutoSize = true;
        lblSearchKeyword.Location = new Point(15, 20);
        lblSearchKeyword.Name = "lblSearchKeyword";
        lblSearchKeyword.Size = new Size(76, 19);
        lblSearchKeyword.TabIndex = 0;
        lblSearchKeyword.Text = "搜索游戏:";

        // txtSearchKeyword
        txtSearchKeyword.Location = new Point(95, 17);
        txtSearchKeyword.Name = "txtSearchKeyword";
        txtSearchKeyword.Size = new Size(465, 25);
        txtSearchKeyword.TabIndex = 1;
        txtSearchKeyword.KeyDown += TxtSearchKeyword_KeyDown;

        // btnSearchGame
        btnSearchGame.Location = new Point(566, 16);
        btnSearchGame.Name = "btnSearchGame";
        btnSearchGame.Size = new Size(80, 27);
        btnSearchGame.TabIndex = 2;
        btnSearchGame.Text = "🔍 搜索";
        btnSearchGame.UseVisualStyleBackColor = true;
        btnSearchGame.Click += BtnSearchGame_Click;

        // chkAddExisting
        chkAddExisting.AutoSize = true;
        chkAddExisting.Checked = true;
        chkAddExisting.CheckState = CheckState.Checked;
        chkAddExisting.Location = new Point(15, 52);
        chkAddExisting.Name = "chkAddExisting";
        chkAddExisting.Size = new Size(220, 23);
        chkAddExisting.TabIndex = 3;
        chkAddExisting.Text = "允许覆盖已存在的 AppId 脚本";
        chkAddExisting.UseVisualStyleBackColor = true;

        // lblLuaDirSearch
        lblLuaDirSearch.AutoSize = true;
        lblLuaDirSearch.Location = new Point(15, 84);
        lblLuaDirSearch.Name = "lblLuaDirSearch";
        lblLuaDirSearch.Size = new Size(80, 19);
        lblLuaDirSearch.TabIndex = 4;
        lblLuaDirSearch.Text = "Lua 目录:";

        // txtLuaDirSearch
        txtLuaDirSearch.Location = new Point(100, 81);
        txtLuaDirSearch.Name = "txtLuaDirSearch";
        txtLuaDirSearch.Size = new Size(465, 25);
        txtLuaDirSearch.TabIndex = 5;
        txtLuaDirSearch.TextChanged += TxtLuaDirSearch_TextChanged;

        // btnBrowseLuaDirSearch
        btnBrowseLuaDirSearch.Location = new Point(571, 80);
        btnBrowseLuaDirSearch.Name = "btnBrowseLuaDirSearch";
        btnBrowseLuaDirSearch.Size = new Size(60, 27);
        btnBrowseLuaDirSearch.TabIndex = 6;
        btnBrowseLuaDirSearch.Text = "浏览...";
        btnBrowseLuaDirSearch.UseVisualStyleBackColor = true;
        btnBrowseLuaDirSearch.Click += BtnBrowseLuaDirSearch_Click;

        // btnApplyLuaDirSearch
        btnApplyLuaDirSearch.Location = new Point(637, 80);
        btnApplyLuaDirSearch.Name = "btnApplyLuaDirSearch";
        btnApplyLuaDirSearch.Size = new Size(60, 27);
        btnApplyLuaDirSearch.TabIndex = 7;
        btnApplyLuaDirSearch.Text = "✓ 应用";
        btnApplyLuaDirSearch.UseVisualStyleBackColor = true;
        btnApplyLuaDirSearch.Click += BtnApplyLuaDirSearch_Click;

        // grpSearchResults
        grpSearchResults.Controls.Add(lblSearchInfo);
        grpSearchResults.Controls.Add(btnAddAllGames);
        grpSearchResults.Controls.Add(btnAddSelectedGame);
        grpSearchResults.Controls.Add(listSearchResults);
        grpSearchResults.Location = new Point(15, 115);
        grpSearchResults.Name = "grpSearchResults";
        grpSearchResults.Size = new Size(685, 358);
        grpSearchResults.TabIndex = 7;
        grpSearchResults.TabStop = false;
        grpSearchResults.Text = "搜索结果";

        // listSearchResults
        listSearchResults.Columns.AddRange(new[] { colSearchName, colSearchAppId, colSearchPrice, colSearchDeveloper });
        listSearchResults.FullRowSelect = true;
        listSearchResults.GridLines = true;
        listSearchResults.HeaderStyle = ColumnHeaderStyle.Nonclickable;
        listSearchResults.HideSelection = false;
        listSearchResults.Location = new Point(10, 24);
        listSearchResults.MultiSelect = true;
        listSearchResults.Name = "listSearchResults";
        listSearchResults.ShowItemToolTips = true;
        listSearchResults.Size = new Size(665, 274);
        listSearchResults.TabIndex = 0;
        listSearchResults.UseCompatibleStateImageBehavior = false;
        listSearchResults.View = View.Details;

        // colSearchName
        colSearchName.Text = "游戏名称";
        colSearchName.Width = 280;
        // colSearchAppId
        colSearchAppId.Text = "AppId";
        colSearchAppId.Width = 90;
        // colSearchPrice
        colSearchPrice.Text = "价格";
        colSearchPrice.Width = 80;
        // colSearchDeveloper
        colSearchDeveloper.Text = "开发商";
        colSearchDeveloper.Width = 180;

        // btnAddSelectedGame
        btnAddSelectedGame.Location = new Point(10, 304);
        btnAddSelectedGame.Name = "btnAddSelectedGame";
        btnAddSelectedGame.Size = new Size(170, 40);
        btnAddSelectedGame.TabIndex = 1;
        btnAddSelectedGame.Text = "➕ 添加选中游戏";
        btnAddSelectedGame.UseVisualStyleBackColor = true;
        btnAddSelectedGame.Click += BtnAddSelectedGame_Click;

        // btnAddAllGames
        btnAddAllGames.Location = new Point(186, 304);
        btnAddAllGames.Name = "btnAddAllGames";
        btnAddAllGames.Size = new Size(170, 40);
        btnAddAllGames.TabIndex = 2;
        btnAddAllGames.Text = "📥 批量添加全部";
        btnAddAllGames.UseVisualStyleBackColor = true;
        btnAddAllGames.Click += BtnAddAllGames_Click;

        // lblSearchInfo
        lblSearchInfo.AutoSize = true;
        lblSearchInfo.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold);
        lblSearchInfo.ForeColor = Color.DimGray;
        lblSearchInfo.Location = new Point(370, 314);
        lblSearchInfo.Name = "lblSearchInfo";
        lblSearchInfo.Size = new Size(0, 19);
        lblSearchInfo.TabIndex = 3;

        // MainForm
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(720, 542);
        Controls.Add(tabControl);
        Controls.Add(statusStrip);
        Font = new Font("Microsoft YaHei UI", 9F);
        MinimumSize = new Size(720, 540);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "OpenSteamTool Injector";
        Load += MainForm_Load;

        tabControl.ResumeLayout(false);
        tabOverview.ResumeLayout(false);
        tabOverview.PerformLayout();
        tabInject.ResumeLayout(false);
        tabInject.PerformLayout();
        tabLua.ResumeLayout(false);
        tabLua.PerformLayout();
        tabSearch.ResumeLayout(false);
        tabSearch.PerformLayout();
        tabInfo.ResumeLayout(false);
        grpDllStatus.ResumeLayout(false);
        grpDllStatus.PerformLayout();
        grpResult.ResumeLayout(false);
        grpResult.PerformLayout();
        grpControlSteam.ResumeLayout(false);
        grpControlSteam.PerformLayout();
        grpScripts.ResumeLayout(false);
        grpQuickAdd.ResumeLayout(false);
        grpQuickAdd.PerformLayout();
        grpScriptContent.ResumeLayout(false);
        grpScriptContent.PerformLayout();
        grpSearchResults.ResumeLayout(false);
        grpSearchResults.PerformLayout();
        statusStrip.ResumeLayout(false);
        statusStrip.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }

    // === 控件字段 ===
    private TabControl tabControl;
    private TabPage tabOverview;
    private TabPage tabInject;
    private TabPage tabLua;
    private TabPage tabSearch;
    private TabPage tabInfo;
    private WebBrowser txtInfo;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel statusLabel;

    // 概览页
    private Label lblSteamStatus;
    private Label lblSteamStatusValue;
    private Label lblSteamPath;
    private TextBox txtSteamPath;
    private Button btnBrowseSteam;
    private Button btnApplySteamPath;
    private GroupBox grpDllStatus;
    private Label lblOpenSteamToolStatus;
    private Label lblDwmapiStatus;
    private Label lblWinmmStatus;
    private Button btnRefreshStatus;

    // 注入页
    private Label lblZipPath;
    private TextBox txtZipPath;
    private Button btnBrowseZip;
    private Button btnDeploy;
    private CheckBox chkForceOverwrite;
    private GroupBox grpResult;
    private TextBox txtDeployLog;
    private GroupBox grpControlSteam;
    private Label lblSteamRunning;
    private Label lblSteamRunningValue;
    private Button btnStartSteam;
    private Button btnStopSteam;
    private Button btnTestInject;
    private Button btnHelp;

    // Lua 页
    private Label lblLuaDir;
    private TextBox txtLuaDir;
    private Button btnBrowseLuaDir;
    private Button btnApplyLuaDir;
    private Button btnRefreshLua;
    private Button btnOpenLuaDir;
    private GroupBox grpScripts;
    private ListView listScripts;
    private ColumnHeader colFileName;
    private ColumnHeader colSize;
    private ColumnHeader colModified;
    private Button btnImportLua;
    private Button btnDeleteLua;
    private Button btnEditLua;
    private GroupBox grpQuickAdd;
    private Label lblQuickAddAppId;
    private TextBox txtQuickAddAppId;
    private Label lblQuickAddDepotKey;
    private TextBox txtQuickAddDepotKey;
    private Label lblQuickAddToken;
    private TextBox txtQuickAddToken;
    private Button btnQuickAddCreate;
    private GroupBox grpScriptContent;
    private TextBox txtScriptContent;

    // 搜索页
    private Label lblSearchKeyword;
    private TextBox txtSearchKeyword;
    private Button btnSearchGame;
    private CheckBox chkAddExisting;
    // 搜索页 - Lua 目录（与 Lua 页同步）
    private Label lblLuaDirSearch;
    private TextBox txtLuaDirSearch;
    private Button btnBrowseLuaDirSearch;
    private Button btnApplyLuaDirSearch;
    private GroupBox grpSearchResults;
    private ListView listSearchResults;
    private ColumnHeader colSearchName;
    private ColumnHeader colSearchAppId;
    private ColumnHeader colSearchPrice;
    private ColumnHeader colSearchDeveloper;
    private Button btnAddSelectedGame;
    private Button btnAddAllGames;
    private Label lblSearchInfo;
}
