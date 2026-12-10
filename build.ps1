[CmdletBinding()]
param(
    [ValidateSet('Debug', 'Release')]
    [string]$Configuration = 'Release',

    # -Clean: 构建前清理 bin/obj
    [switch]$Clean,

    # -NoPublish: 只 build 不 publish
    [switch]$NoPublish,

    # -FrameworkDependent: 发布 framework-dependent（体积小，依赖本机 .NET runtime）
    # 默认自包含（SelfContained=true）
    [switch]$FrameworkDependent,

    # -NoSingleFile: 不打单文件
    [switch]$NoSingleFile,

    # -Version: 版本号（如 v1.0.0），用于给 exe 命名并写入程序集版本
    # 格式: 可选的 v 前缀 + 数字.数字.数字 + 可选的 -preRelease 后缀
    [ValidatePattern('^v?\d+\.\d+\.\d+(-[a-zA-Z0-9.-]+)?$',
        ErrorMessage = '版本号格式无效，应为 v1.0.0 或 1.0.0 形式，可带 -beta 等后缀')]
    [string]$Version
)

$ErrorActionPreference = 'Stop'

$ProjectDir   = Join-Path $PSScriptRoot 'OpenSteamTool.Injector'
$ProjectFile  = Join-Path $ProjectDir 'OpenSteamTool.Injector.csproj'
$PublishDir   = Join-Path $PSScriptRoot 'publish'
$ConvertScript = Join-Path $PSScriptRoot 'convert_md.py'
$InfoMd       = Join-Path $ProjectDir 'Resources\info.md'
$InfoHtml     = Join-Path $ProjectDir 'Resources\info.html'

if (-not (Test-Path $ProjectFile)) {
    Write-Error "项目文件不存在: $ProjectFile"
    exit 1
}

# ── 0. 检查 dotnet SDK ──────────────────────────────────────────
Write-Host '==> 检查 .NET SDK...' -ForegroundColor Cyan
try {
    $sdkInfo = dotnet --version 2>&1
    Write-Host "    .NET SDK $sdkInfo"
} catch {
    Write-Error '未找到 dotnet SDK，请先安装 .NET 10 SDK'
    exit 1
}

# ── 1. Markdown → HTML ──────────────────────────────────────────
# 仅在 info.md 比 info.html 新时转换
$needConvert = $false
if (-not (Test-Path $InfoHtml)) {
    $needConvert = $true
} elseif ((Get-Item $InfoMd).LastWriteTime -gt (Get-Item $InfoHtml).LastWriteTime) {
    $needConvert = $true
}

if ($needConvert) {
    Write-Host '==> Markdown → HTML...' -ForegroundColor Cyan

    # 检查 Python
    try {
        $null = py -3 --version 2>&1
    } catch {
        Write-Error '未找到 Python 3，请先安装 Python 3 并执行: pip install markdown'
        exit 1
    }

    # 检查 markdown 库
    try {
        $null = py -3 -c 'import markdown' 2>&1
    } catch {
        Write-Host '    首次运行，安装 markdown 库...' -ForegroundColor DarkGray
        py -3 -m pip install markdown --quiet
    }

    py -3 $ConvertScript $InfoMd $InfoHtml
    if ($LASTEXITCODE -ne 0) {
        Write-Error 'Markdown 转换失败'
        exit $LASTEXITCODE
    }
} else {
    Write-Host '==> Markdown 未修改，跳过转换' -ForegroundColor DarkGray
}

# ── 2. Clean ─────────────────────────────────────────────────────
if ($Clean) {
    Write-Host '==> Clean bin/obj...' -ForegroundColor Cyan
    dotnet clean $ProjectFile -c $Configuration --nologo
}

# ── 3. Restore ──────────────────────────────────────────────────
Write-Host '==> Restore...' -ForegroundColor Cyan
dotnet restore $ProjectFile --nologo
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

# ── 4. Build ────────────────────────────────────────────────────
Write-Host "==> Build ($Configuration)..." -ForegroundColor Cyan
dotnet build $ProjectFile -c $Configuration --nologo
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

# ── 版本相关设置 ──────────────────────────────────────────────
$assemblyName = 'OpenSteamTool.Injector'
$assemblyVersion = $null

if ($Version) {
    # 去掉 v 前缀用于程序集版本号（MSBuild 的 Version 属性不接受 v 前缀）
    $assemblyVersion = $Version -replace '^v', ''
    $assemblyName = "OpenSteamTool.Injector-$Version"
    Write-Host "==> 版本注入: $Version (程序集: $assemblyVersion, 输出: $assemblyName.exe)" -ForegroundColor Cyan
}

# ── 5. Publish ──────────────────────────────────────────────────
if (-not $NoPublish) {
    Write-Host "==> Publish ($Configuration)..." -ForegroundColor Cyan

    $publishArgs = @(
        'publish', $ProjectFile,
        '-c', $Configuration,
        '-o', $PublishDir,
        '--nologo',
        "-p:AssemblyName=$assemblyName"
    )

    if ($assemblyVersion) {
        $publishArgs += "-p:Version=$assemblyVersion"
    }

    if (-not $NoSingleFile) {
        $publishArgs += '-p:PublishSingleFile=true'
        # framework-dependent 模式不支持压缩，必须显式关闭
        if ($FrameworkDependent) {
            $publishArgs += '-p:EnableCompressionInSingleFile=false'
        } else {
            $publishArgs += '-p:EnableCompressionInSingleFile=true'
        }
    }

    if ($FrameworkDependent) {
        $publishArgs += '--no-self-contained'
        Write-Host '    (framework-dependent)' -ForegroundColor DarkGray
    } else {
        $publishArgs += '-r', 'win-x64'
        $publishArgs += '--self-contained'
        Write-Host '    (self-contained, win-x64)' -ForegroundColor DarkGray
    }

    & dotnet @publishArgs
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

    Write-Host ''
    Write-Host '==> 发布完成' -ForegroundColor Green

    $exe = Join-Path $PublishDir "$assemblyName.exe"
    if (Test-Path $exe) {
        $sizeMB = [math]::Round((Get-Item $exe).Length / 1MB, 2)
        Write-Host "    输出: $exe" -ForegroundColor Green
        Write-Host "    大小: $sizeMB MB" -ForegroundColor Green
    }
} else {
    Write-Host '==> Build 完成 (跳过 Publish)' -ForegroundColor Green
}
