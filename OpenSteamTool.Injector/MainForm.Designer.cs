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
        tabInfo = new TabPage();
        txtInfo = new WebBrowser();
        statusStrip = new StatusStrip();
        statusLabel = new ToolStripStatusLabel();

        // === 概览页 ===
        lblLang = new Label();
        cmbLang = new ComboBox();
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

        tabControl.SuspendLayout();
        tabOverview.SuspendLayout();
        tabInject.SuspendLayout();
        tabLua.SuspendLayout();
        tabInfo.SuspendLayout();
        grpDllStatus.SuspendLayout();
        grpResult.SuspendLayout();
        grpControlSteam.SuspendLayout();
        grpScripts.SuspendLayout();
        grpQuickAdd.SuspendLayout();
        grpScriptContent.SuspendLayout();
        statusStrip.SuspendLayout();
        SuspendLayout();

        // tabControl
        tabControl.Controls.Add(tabOverview);
        tabControl.Controls.Add(tabInject);
        tabControl.Controls.Add(tabLua);
        tabControl.Controls.Add(tabInfo);
        tabControl.Dock = DockStyle.Fill;
        tabControl.Location = new Point(0, 0);
        tabControl.Name = "tabControl";
        tabControl.SelectedIndex = 0;
        tabControl.Size = new Size(720, 520);
        tabControl.TabIndex = 0;

        // tabOverview
        tabOverview.Controls.Add(cmbLang);
        tabOverview.Controls.Add(lblLang);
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

        // tabInfo
        tabInfo.Controls.Add(txtInfo);
        tabInfo.Padding = new Padding(10);
        tabInfo.Location = new Point(4, 26);
        tabInfo.Name = "tabInfo";
        tabInfo.Size = new Size(712, 490);
        tabInfo.TabIndex = 3;
        tabInfo.UseVisualStyleBackColor = true;

        // txtInfo
        txtInfo.Dock = DockStyle.Fill;
        txtInfo.Location = new Point(10, 10);
        txtInfo.MinimumSize = new Size(20, 20);
        txtInfo.Name = "txtInfo";
        txtInfo.Size = new Size(692, 470);
        txtInfo.TabIndex = 0;

        // statusStrip
        statusStrip.Dock = DockStyle.Bottom;
        statusStrip.Items.Add(statusLabel);
        statusStrip.Location = new Point(0, 520);
        statusStrip.Name = "statusStrip";
        statusStrip.Size = new Size(720, 22);
        statusStrip.TabIndex = 1;

        // statusLabel
        statusLabel.Name = "statusLabel";
        statusLabel.Size = new Size(32, 17);

        // === 概览页控件布局 ===

        // lblLang
        lblLang.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblLang.AutoSize = true;
        lblLang.Location = new Point(560, 20);
        lblLang.Name = "lblLang";
        lblLang.Size = new Size(40, 19);
        lblLang.TabIndex = 10;

        // cmbLang
        cmbLang.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        cmbLang.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbLang.FormattingEnabled = true;
        cmbLang.Items.AddRange(new object[] { "中文", "English" });
        cmbLang.Location = new Point(605, 17);
        cmbLang.Name = "cmbLang";
        cmbLang.Size = new Size(90, 27);
        cmbLang.TabIndex = 11;
        cmbLang.SelectedIndexChanged += CmbLang_SelectedIndexChanged;

        // lblSteamStatus
        lblSteamStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblSteamStatus.AutoSize = true;
        lblSteamStatus.Location = new Point(15, 20);
        lblSteamStatus.Name = "lblSteamStatus";
        lblSteamStatus.Size = new Size(68, 19);
        lblSteamStatus.TabIndex = 0;

        // lblSteamStatusValue
        lblSteamStatusValue.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblSteamStatusValue.AutoSize = true;
        lblSteamStatusValue.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold);
        lblSteamStatusValue.Location = new Point(85, 20);
        lblSteamStatusValue.Name = "lblSteamStatusValue";
        lblSteamStatusValue.Size = new Size(48, 19);
        lblSteamStatusValue.TabIndex = 1;

        // lblSteamPath
        lblSteamPath.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblSteamPath.AutoSize = true;
        lblSteamPath.Location = new Point(15, 55);
        lblSteamPath.Name = "lblSteamPath";
        lblSteamPath.Size = new Size(68, 19);
        lblSteamPath.TabIndex = 2;

        // txtSteamPath
        txtSteamPath.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtSteamPath.Location = new Point(85, 52);
        txtSteamPath.Name = "txtSteamPath";
        txtSteamPath.ReadOnly = true;
        txtSteamPath.Size = new Size(460, 25);
        txtSteamPath.TabIndex = 3;

        // btnBrowseSteam
        btnBrowseSteam.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnBrowseSteam.Location = new Point(555, 51);
        btnBrowseSteam.Name = "btnBrowseSteam";
        btnBrowseSteam.Size = new Size(60, 27);
        btnBrowseSteam.TabIndex = 4;
        btnBrowseSteam.UseVisualStyleBackColor = true;
        btnBrowseSteam.Click += BtnBrowseSteam_Click;

        // btnApplySteamPath
        btnApplySteamPath.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnApplySteamPath.Location = new Point(621, 51);
        btnApplySteamPath.Name = "btnApplySteamPath";
        btnApplySteamPath.Size = new Size(60, 27);
        btnApplySteamPath.TabIndex = 5;
        btnApplySteamPath.UseVisualStyleBackColor = true;
        btnApplySteamPath.Click += BtnApplySteamPath_Click;

        // grpDllStatus
        grpDllStatus.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grpDllStatus.Controls.Add(lblOpenSteamToolStatus);
        grpDllStatus.Controls.Add(lblDwmapiStatus);
        grpDllStatus.Controls.Add(lblWinmmStatus);
        grpDllStatus.Location = new Point(15, 95);
        grpDllStatus.Name = "grpDllStatus";
        grpDllStatus.Size = new Size(685, 140);
        grpDllStatus.TabIndex = 6;
        grpDllStatus.TabStop = false;

        // lblOpenSteamToolStatus
        lblOpenSteamToolStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblOpenSteamToolStatus.AutoSize = true;
        lblOpenSteamToolStatus.Font = new Font("Microsoft YaHei UI", 9F);
        lblOpenSteamToolStatus.Location = new Point(20, 35);
        lblOpenSteamToolStatus.Name = "lblOpenSteamToolStatus";
        lblOpenSteamToolStatus.Size = new Size(300, 19);
        lblOpenSteamToolStatus.TabIndex = 0;

        // lblDwmapiStatus
        lblDwmapiStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblDwmapiStatus.AutoSize = true;
        lblDwmapiStatus.Font = new Font("Microsoft YaHei UI", 9F);
        lblDwmapiStatus.Location = new Point(20, 65);
        lblDwmapiStatus.Name = "lblDwmapiStatus";
        lblDwmapiStatus.Size = new Size(200, 19);
        lblDwmapiStatus.TabIndex = 1;

        // lblWinmmStatus
        lblWinmmStatus.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblWinmmStatus.AutoSize = true;
        lblWinmmStatus.Font = new Font("Microsoft YaHei UI", 9F);
        lblWinmmStatus.Location = new Point(20, 95);
        lblWinmmStatus.Name = "lblWinmmStatus";
        lblWinmmStatus.Size = new Size(180, 19);
        lblWinmmStatus.TabIndex = 2;

        // btnRefreshStatus
        btnRefreshStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnRefreshStatus.Location = new Point(15, 245);
        btnRefreshStatus.Name = "btnRefreshStatus";
        btnRefreshStatus.Size = new Size(120, 32);
        btnRefreshStatus.TabIndex = 7;
        btnRefreshStatus.UseVisualStyleBackColor = true;
        btnRefreshStatus.Click += BtnRefreshStatus_Click;

        // === 注入页控件布局 ===

        // lblZipPath
        lblZipPath.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblZipPath.AutoSize = true;
        lblZipPath.Location = new Point(15, 20);
        lblZipPath.Name = "lblZipPath";
        lblZipPath.Size = new Size(56, 19);
        lblZipPath.TabIndex = 0;

        // txtZipPath
        txtZipPath.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtZipPath.Location = new Point(80, 17);
        txtZipPath.Name = "txtZipPath";
        txtZipPath.Size = new Size(485, 25);
        txtZipPath.TabIndex = 1;

        // btnBrowseZip
        btnBrowseZip.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnBrowseZip.Location = new Point(571, 16);
        btnBrowseZip.Name = "btnBrowseZip";
        btnBrowseZip.Size = new Size(60, 27);
        btnBrowseZip.TabIndex = 2;
        btnBrowseZip.UseVisualStyleBackColor = true;
        btnBrowseZip.Click += BtnBrowseZip_Click;

        // chkForceOverwrite
        chkForceOverwrite.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        chkForceOverwrite.AutoSize = true;
        chkForceOverwrite.Checked = true;
        chkForceOverwrite.CheckState = CheckState.Checked;
        chkForceOverwrite.Location = new Point(15, 55);
        chkForceOverwrite.Name = "chkForceOverwrite";
        chkForceOverwrite.Size = new Size(160, 23);
        chkForceOverwrite.TabIndex = 3;
        chkForceOverwrite.UseVisualStyleBackColor = true;

        // btnDeploy
        btnDeploy.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnDeploy.Location = new Point(15, 85);
        btnDeploy.Name = "btnDeploy";
        btnDeploy.Size = new Size(160, 40);
        btnDeploy.TabIndex = 4;
        btnDeploy.UseVisualStyleBackColor = true;
        btnDeploy.Click += BtnDeploy_Click;

        // grpResult
        grpResult.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grpResult.Controls.Add(txtDeployLog);
        grpResult.Location = new Point(15, 135);
        grpResult.Name = "grpResult";
        grpResult.Size = new Size(685, 200);
        grpResult.TabIndex = 5;
        grpResult.TabStop = false;

        // txtDeployLog
        txtDeployLog.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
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
        grpControlSteam.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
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

        // lblSteamRunning
        lblSteamRunning.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblSteamRunning.AutoSize = true;
        lblSteamRunning.Location = new Point(15, 30);
        lblSteamRunning.Name = "lblSteamRunning";
        lblSteamRunning.Size = new Size(80, 19);
        lblSteamRunning.TabIndex = 0;

        // lblSteamRunningValue
        lblSteamRunningValue.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblSteamRunningValue.AutoSize = true;
        lblSteamRunningValue.Font = new Font("Microsoft YaHei UI", 9F, FontStyle.Bold);
        lblSteamRunningValue.Location = new Point(98, 30);
        lblSteamRunningValue.Name = "lblSteamRunningValue";
        lblSteamRunningValue.Size = new Size(48, 19);
        lblSteamRunningValue.TabIndex = 1;

        // btnStartSteam
        btnStartSteam.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnStartSteam.Location = new Point(200, 25);
        btnStartSteam.Name = "btnStartSteam";
        btnStartSteam.Size = new Size(100, 30);
        btnStartSteam.TabIndex = 2;
        btnStartSteam.UseVisualStyleBackColor = true;
        btnStartSteam.Click += BtnStartSteam_Click;

        // btnStopSteam
        btnStopSteam.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        btnStopSteam.Location = new Point(306, 25);
        btnStopSteam.Name = "btnStopSteam";
        btnStopSteam.Size = new Size(100, 30);
        btnStopSteam.TabIndex = 3;
        btnStopSteam.UseVisualStyleBackColor = true;
        btnStopSteam.Click += BtnStopSteam_Click;

        // btnTestInject
        btnTestInject.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnTestInject.Location = new Point(412, 25);
        btnTestInject.Name = "btnTestInject";
        btnTestInject.Size = new Size(260, 30);
        btnTestInject.TabIndex = 4;
        btnTestInject.UseVisualStyleBackColor = true;
        btnTestInject.Click += BtnTestInject_Click;

        // btnHelp
        btnHelp.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
        btnHelp.Location = new Point(555, 445);
        btnHelp.Name = "btnHelp";
        btnHelp.Size = new Size(140, 32);
        btnHelp.TabIndex = 7;
        btnHelp.UseVisualStyleBackColor = true;
        btnHelp.Click += BtnHelp_Click;

        // === Lua 页控件布局 ===

        // lblLuaDir
        lblLuaDir.Anchor = AnchorStyles.Top | AnchorStyles.Left;
        lblLuaDir.AutoSize = true;
        lblLuaDir.Location = new Point(15, 20);
        lblLuaDir.Name = "lblLuaDir";
        lblLuaDir.Size = new Size(80, 19);
        lblLuaDir.TabIndex = 0;

        // txtLuaDir
        txtLuaDir.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtLuaDir.Location = new Point(100, 17);
        txtLuaDir.Name = "txtLuaDir";
        txtLuaDir.Size = new Size(440, 25);
        txtLuaDir.TabIndex = 1;

        // btnBrowseLuaDir
        btnBrowseLuaDir.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnBrowseLuaDir.Location = new Point(546, 16);
        btnBrowseLuaDir.Name = "btnBrowseLuaDir";
        btnBrowseLuaDir.Size = new Size(60, 27);
        btnBrowseLuaDir.TabIndex = 2;
        btnBrowseLuaDir.UseVisualStyleBackColor = true;
        btnBrowseLuaDir.Click += BtnBrowseLuaDir_Click;

        // btnApplyLuaDir
        btnApplyLuaDir.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnApplyLuaDir.Location = new Point(612, 16);
        btnApplyLuaDir.Name = "btnApplyLuaDir";
        btnApplyLuaDir.Size = new Size(88, 27);
        btnApplyLuaDir.TabIndex = 3;
        btnApplyLuaDir.UseVisualStyleBackColor = true;
        btnApplyLuaDir.Click += BtnApplyLuaDir_Click;

        // btnRefreshLua - 移到 grpScripts 右上角
        btnRefreshLua.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnRefreshLua.Location = new Point(320, 20);
        btnRefreshLua.Name = "btnRefreshLua";
        btnRefreshLua.Size = new Size(55, 24);
        btnRefreshLua.TabIndex = 2;
        btnRefreshLua.UseVisualStyleBackColor = true;
        btnRefreshLua.Click += BtnRefreshLua_Click;

        // btnOpenLuaDir - 移到 grpScripts 右上角
        btnOpenLuaDir.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnOpenLuaDir.Location = new Point(380, 20);
        btnOpenLuaDir.Name = "btnOpenLuaDir";
        btnOpenLuaDir.Size = new Size(55, 24);
        btnOpenLuaDir.TabIndex = 3;
        btnOpenLuaDir.UseVisualStyleBackColor = true;
        btnOpenLuaDir.Click += BtnOpenLuaDir_Click;

        // grpScripts
        grpScripts.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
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

        // listScripts
        listScripts.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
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
        colFileName.Width = 160;
        // colSize
        colSize.Width = 70;
        // colModified
        colModified.Width = 160;

        // btnImportLua
        btnImportLua.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnImportLua.Location = new Point(10, 224);
        btnImportLua.Name = "btnImportLua";
        btnImportLua.Size = new Size(120, 36);
        btnImportLua.TabIndex = 1;
        btnImportLua.UseVisualStyleBackColor = true;
        btnImportLua.Click += BtnImportLua_Click;

        // btnEditLua
        btnEditLua.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnEditLua.Location = new Point(136, 224);
        btnEditLua.Name = "btnEditLua";
        btnEditLua.Size = new Size(120, 36);
        btnEditLua.TabIndex = 2;
        btnEditLua.UseVisualStyleBackColor = true;
        btnEditLua.Click += BtnEditLua_Click;

        // btnDeleteLua
        btnDeleteLua.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnDeleteLua.Location = new Point(262, 224);
        btnDeleteLua.Name = "btnDeleteLua";
        btnDeleteLua.Size = new Size(120, 36);
        btnDeleteLua.TabIndex = 3;
        btnDeleteLua.UseVisualStyleBackColor = true;
        btnDeleteLua.Click += BtnDeleteLua_Click;

        // grpQuickAdd
        grpQuickAdd.Anchor = AnchorStyles.Top | AnchorStyles.Right;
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

        // lblQuickAddAppId
        lblQuickAddAppId.AutoSize = true;
        lblQuickAddAppId.Location = new Point(10, 30);
        lblQuickAddAppId.Name = "lblQuickAddAppId";
        lblQuickAddAppId.Size = new Size(54, 19);
        lblQuickAddAppId.TabIndex = 0;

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
        btnQuickAddCreate.UseVisualStyleBackColor = true;
        btnQuickAddCreate.Click += BtnQuickAddCreate_Click;

        // grpScriptContent
        grpScriptContent.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grpScriptContent.Controls.Add(txtScriptContent);
        grpScriptContent.Location = new Point(15, 330);
        grpScriptContent.Name = "grpScriptContent";
        grpScriptContent.Size = new Size(685, 140);
        grpScriptContent.TabIndex = 6;
        grpScriptContent.TabStop = false;

        // txtScriptContent
        txtScriptContent.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtScriptContent.BackColor = Color.White;
        txtScriptContent.Font = new Font("Consolas", 9F);
        txtScriptContent.Location = new Point(10, 22);
        txtScriptContent.Multiline = true;
        txtScriptContent.Name = "txtScriptContent";
        txtScriptContent.ReadOnly = true;
        txtScriptContent.ScrollBars = ScrollBars.Vertical;
        txtScriptContent.Size = new Size(665, 108);
        txtScriptContent.TabIndex = 0;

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
        Load += MainForm_Load;

        tabControl.ResumeLayout(false);
        tabOverview.ResumeLayout(false);
        tabOverview.PerformLayout();
        tabInject.ResumeLayout(false);
        tabInject.PerformLayout();
        tabLua.ResumeLayout(false);
        tabLua.PerformLayout();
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
    private TabPage tabInfo;
    private WebBrowser txtInfo;
    private StatusStrip statusStrip;
    private ToolStripStatusLabel statusLabel;

    // 概览页
    private Label lblLang;
    private ComboBox cmbLang;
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
}
