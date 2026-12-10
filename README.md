<div align="center">
  <h1>SteamTool-Desktop++</h1>
  <p>
    <strong>OpenSteamTool 的桌面端 GUI 管理器</strong>
  </p>
  <p>
    <img src="https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white" alt=".NET 10.0">
    <img src="https://img.shields.io/badge/WinForms-.NET-512BD4?logo=dotnet&logoColor=white" alt="WinForms">
    <img src="https://img.shields.io/badge/Windows-only-d73a49?logo=windows&logoColor=white" alt="Windows only">
    <img src="https://img.shields.io/badge/License-AGPLv3-3DA639" alt="AGPLv3">
  </p>
  <p>
    <a href="README.md">
      <img src="https://flagcdn.com/w40/cn.png" width="22" alt="China flag">
      中文
    </a>
    &nbsp;|&nbsp;
    <a href="README.en.md">
      <img src="https://flagcdn.com/w40/us.png" width="22" alt="United States flag">
      English
    </a>
  </p>
</div>

SteamTool-Desktop++ 是 **OpenSteamTool / BetterSteamTools** 的配套桌面端管理工具，用 C# / WinForms 实现。

OpenSteamTool 的核心是几枚 DLL（`OpenSteamTool.dll`、`dwmapi.dll`、`winmm.dll`）通过 DLL 劫持注入 Steam 进程，再配合 Steam 侧的 Lua 脚本实现解锁、热重载等能力。但这套流程对普通用户并不友好：DLL 复制要手动找路径、Lua 脚本散落在 `steam/config/lua` 里、找 AppId 要翻商店网页。

本项目就是为此而生 —— 它把部署、管理、调试全部塞进一个 GUI：

- **Steam 自动检测** —— 启动时扫描注册表与常见安装位置，一键定位 Steam 根目录
- **DLL 一键部署** —— 选择一份 OpenSteamTool 的 ZIP 发布包，自动解压并部署到正确位置（根目录 + `bin/`），还会检测覆盖状态
- **Lua 脚本管理** —— 浏览、导入、创建、编辑侧载目录下的 `.lua` 文件；支持快速生成 `app_<AppId>.lua` 模板
- **内置商店搜索** —— 不用开浏览器，直接在应用内搜游戏，AppId 一键带入模板
- **注入验证流程** —— 点一下就能自动完成「停止 Steam → 重新启动 → 等待加载 → 检测状态」的完整链路

目标用户：想要用 OpenSteamTool，但不想手撸文件复制和路径配置的玩家。

> ⚠️ **注意**：本仓库 **不包含** OpenSteamTool 的核心 DLL（`OpenSteamTool.dll` 等），也不提供其下载链接。使用前请自行获取对应版本的 ZIP 发布包。

## 🏗️ 项目架构

本仓库为单项目结构，目标是 **.NET 10 Windows + WinForms**，无外部 NuGet 依赖。

```
steamtool-desktop++/
├── OpenSteamTool.Injector/          # WinForms 主项目
│   ├── Program.cs                    # 应用入口
│   ├── MainForm.cs                   # 主窗体（所有 Tab 的事件处理）
│   ├── MainForm.Designer.cs          # 窗体设计器代码
│   ├── Resources/info.md              # 内嵌「关于」页内容（Markdown）
│   └── Services/                     # 业务逻辑层
│       ├── DllInjector.cs            # ZIP 解压 + DLL 部署 + 状态检测
│       ├── SteamDetector.cs          # Steam 安装路径自动检测与校验
│       ├── SteamController.cs        # Steam 进程启动/停止
│       ├── LuaManager.cs             # Lua 脚本模板生成与导入
│       └── SteamGameSearcher.cs      # Steam 商店 Web 搜索
├── build.ps1                         # 一键构建 + 发布脚本
├── convert_md.py                     # info.md → info.html（Python 预处理）
└── requirements.txt
```

分层很薄：`MainForm` 负责 UI 与状态编排，`Services/` 下每个类专注单一职责，相互之间无耦合。

## 🛠️ 如何构建

### 前置条件

| 工具 | 版本 |
|------|------|
| .NET SDK | **10.0** 或更高 |
| Python | **3.x**（仅首次构建需要，用于 Markdown 转 HTML） |
| Windows | 10 / 11 x64 |

### 一键构建（推荐）

```powershell
.\build.ps1
```

该脚本会依次执行：

1. 检查 `.NET SDK` 是否可用
2. 若 `info.md` 有更新，用 Python 转换为嵌入的 `info.html`
3. 可选 Clean → Restore → Build → Publish

构建产物默认输出到 `publish/` 目录，为 **Self-Contained Single File**（无需目标机安装 .NET Runtime）。

### 脚本参数

```powershell
# Debug 配置 + 清理
.\build.ps1 -Configuration Debug -Clean

# 只 build 不 publish
.\build.ps1 -NoPublish

# 发布 framework-dependent（体积小，依赖本机 .NET Runtime）
.\build.ps1 -FrameworkDependent
```

### 手动构建

如果你不想用 `build.ps1`，直接用 dotnet CLI 即可：

```powershell
dotnet restore
dotnet build -c Release
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

## 🤝 如何贡献

欢迎 Issue 和 PR 流程如下：

1. **Fork** 本仓库
2. 创建特性分支：`git checkout -b feat/your-feature-name`
3. 提交修改（commit message 请遵循 [Conventional Commits](https://www.conventionalcommits.org/) 规范）
4. 推送到你的 Fork：`git push origin feat/your-feature-name`
5. 发起 Pull Request

### 建议的提交类型

- `feat:` 新功能
- `fix:` Bug 修复
- `refactor:` 重构（不改变行为）
- `docs:` 文档更新
- `build:` 构建脚本或 CI 变更

### 开发建议

- 保持 `Services/` 下的类无状态、可单元测试
- UI 改动集中在 `MainForm`，避免在 Service 中引用 WinForms 类型
- 新增配置项请同步更新 `AppConfig` 类与 JSON 兼容性

## 📄 许可证

[GNU Affero General Public License v3.0](LICENSE)

## 💜 鸣谢

本项目的日常开发与调试大量使用 **Trae CN**（字节跳动推出的 AI IDE），特此鸣谢。
