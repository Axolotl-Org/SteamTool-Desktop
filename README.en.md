<div align="center">
  <h1>SteamTool-Desktop++</h1>
  <p>
    <strong>A desktop GUI manager for OpenSteamTool</strong>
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

SteamTool-Desktop++ is a companion desktop manager for **OpenSteamTool / BetterSteamTools**, built with C# / WinForms.

OpenSteamTool at its core is a set of DLLs (`OpenSteamTool.dll`, `dwmapi.dll`, `winmm.dll`) that inject into the Steam process via DLL hijacking, paired with Lua scripts dropped into Steam's side-load directory. The raw workflow, however, is not user-friendly: locating Steam's install path, copying DLLs manually, finding AppIds on the store page, and editing scattered `.lua` files under `steam/config/lua`.

This project wraps deployment, management, and debugging into a single GUI:

- **Automatic Steam detection** —— Scans the registry and common install locations on startup; pin the root directory with one click
- **One-click DLL deployment** —— Point it at an OpenSteamTool ZIP release and it extracts + deploys the correct files to both the Steam root and `bin/`, reporting coverage status along the way
- **Lua script management** —— Browse, import, create, and edit `.lua` files in the side-load directory; generate `app_<AppId>.lua` templates in seconds
- **Built-in store search** —— Search the Steam store right inside the app, no browser needed; AppIds flow straight into template generation
- **Injection verification flow** —— One button runs the full chain: *stop Steam → relaunch → wait for load → check status*

Target audience: players who want to use OpenSteamTool but don't want to hand-craft file copies and path configurations.

> ⚠️ **Note**: This repository does **not** ship OpenSteamTool's core DLLs (`OpenSteamTool.dll`, etc.) nor provide download links. Grab the matching ZIP release from your own source before using this tool.

## 🏗️ Project Structure

A single-project repository targeting **.NET 10 Windows + WinForms**, with no external NuGet dependencies.

```
steamtool-desktop++/
├── OpenSteamTool.Injector/          # WinForms main project
│   ├── Program.cs                    # Application entry point
│   ├── MainForm.cs                   # Main form (event handlers for all tabs)
│   ├── MainForm.Designer.cs          # WinForms designer-generated code
│   ├── Resources/info.md             # Embedded "About" content (Markdown)
│   └── Services/                     # Business logic layer
│       ├── DllInjector.cs            # ZIP extraction + DLL deployment + status check
│       ├── SteamDetector.cs          # Steam install-path auto-detection + validation
│       ├── SteamController.cs        # Steam process start/stop
│       ├── LuaManager.cs             # Lua template generation + import
│       └── SteamGameSearcher.cs      # Steam store web search
├── build.ps1                         # One-click build + publish script
├── convert_md.py                     # info.md → info.html (Python preprocessing)
└── requirements.txt
```

The layering is intentionally thin: `MainForm` owns the UI and orchestration, while each class under `Services/` has a single, isolated responsibility.

## 🛠️ Building

### Prerequisites

| Tool | Version |
|------|---------|
| .NET SDK | **10.0** or newer |
| Python | **3.x** (only needed on first build, for Markdown-to-HTML conversion) |
| Windows | 10 / 11 x64 |

### One-click build (recommended)

```powershell
.\build.ps1
```

The script runs through the following steps:

1. Verifies that the `.NET SDK` is available
2. If `info.md` has been updated, converts it to embedded `info.html` via Python
3. Optional Clean → Restore → Build → Publish

Output lands in `publish/` as a **Self-Contained Single File** (no .NET Runtime required on the target machine).

### Script parameters

```powershell
# Debug configuration + clean first
.\build.ps1 -Configuration Debug -Clean

# Build only, skip publish
.\build.ps1 -NoPublish

# Framework-dependent publish (smaller size, requires .NET Runtime on target)
.\build.ps1 -FrameworkDependent
```

### Manual build

Prefer raw dotnet CLI? No problem:

```powershell
dotnet restore
dotnet build -c Release
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

## 🤝 Contributing

Issues and PRs welcome! The standard flow:

1. **Fork** this repository
2. Create a feature branch: `git checkout -b feat/your-feature-name`
3. Commit your changes (please follow the [Conventional Commits](https://www.conventionalcommits.org/) specification)
4. Push to your fork: `git push origin feat/your-feature-name`
5. Open a Pull Request

### Suggested commit types

- `feat:` new feature
- `fix:` bug fix
- `refactor:` refactoring (no behavioral change)
- `docs:` documentation update
- `build:` build script or CI change

### Development guidelines

- Keep classes under `Services/` stateless and unit-testable
- Concentrate UI changes in `MainForm` — avoid WinForms types inside services
- When adding config fields, update the `AppConfig` class and preserve JSON backward compatibility

## 📄 License

[GNU Affero General Public License v3.0](LICENSE)

## 💜 Acknowledgements

This project would not be the same without **Trae CN** (an AI IDE built by ByteDance), which heavily assists day-to-day development and debugging. Many thanks.
