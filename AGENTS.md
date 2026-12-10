# AGENTS.md — SteamTool-Desktop++ 开发约束

本文件面向在本仓库中工作的 AI Agent / 自动化工具。所有规则 **始终生效**。

## 项目概况

- **技术栈**: .NET 10 / WinForms（Windows-only），单项目，零外部 NuGet 依赖
- **分层**: `MainForm`（UI 编排）+ `Services/`（业务逻辑，每类单一职责）
- **构建**: `build.ps1` 一键脚本；手动用 `dotnet build -p:EnableSourceLink=false`（SourceLink 在非干净 Git 环境下会报错）
- **嵌入资源**: `Resources/info.md` → Python `convert_md.py` → `info.html`，作为嵌入资源打包

## 代码约束

### 1. 不硬编码用户可见文字

**所有**对用户可见的字符串（按钮、标签、提示框、状态栏、GroupBox、TabPage、ListView 列头、OpenFileDialog/FolderBrowserDialog 的 `Title` / `Description` 等）**必须**通过 `Localization/Tr.cs` 的静态属性访问，禁止在 `.cs` 文件中直接写中文字面量。

- 新增文字 → 在 `Tr.cs` 中按分组追加中英文对照，优先用 `string.Format` 占位符（`{0}`）而非字符串插值，方便英文调整语序
- 动态更新 UI 文字调用 `Tr.LanguageChanged` 事件或 `ApplyLocalization()` 入口（窗体已订阅，自动重绘）
- `Designer.cs` 中的 `Text = "..."` 同样禁止硬编码，留空或删除，统一在 `InitializeComponent()` 之后的代码块中赋值

### 2. Service 层不引用 WinForms 类型

`Services/` 下的所有类**不得**出现 `using System.Windows.Forms`，不得依赖 `MessageBox`、`OpenFileDialog` 等 UI 组件。UI 相关的逻辑（弹窗、路径选择、用户交互）统一放在 `MainForm.cs`。

### 3. Service 类保持无状态、可单元测试

`Services/` 下的类应设计为静态工具类或无状态实例类，避免持有 UI 控件引用、文件句柄等外部状态。业务逻辑应可独立于 WinForms 运行。

### 4. 新增配置项需同步

`MainForm.cs` 中的 `AppConfig` 类与序列化 JSON 格式是应用持久化的唯一入口。新增配置字段时：

- 在 `AppConfig` 添加属性
- 在 `LoadConfig()` 中反序列化并校验（类型、是否存在）
- 在 `SaveConfig()` 中序列化（无需特殊处理，`System.Text.Json` 已覆盖）
- 配置文件路径固定为 `st-desktop.json`，位于 `AppContext.BaseDirectory`

## Git 提交规范

- 格式: `type: description`，遵循 [Conventional Commits](https://www.conventionalcommits.org/)
- `type` 限定: `feat` / `fix` / `refactor` / `docs` / `build`
- 整条 commit message **必须使用英文**
- 示例: `feat: add i18n with zh/en language switcher on overview tab`

## CI / 构建注意

- 非手动 dispatch 触发的构建，版本号必须使用 `nightly-xxx` 形式
- nightly 构建在 GitHub Releases 中必须标记为 `prerelease`
