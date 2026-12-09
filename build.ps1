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
    [switch]$NoSingleFile
)

$ErrorActionPreference = 'Stop'

$ProjectDir   = Join-Path $PSScriptRoot 'OpenSteamTool.Injector'
$ProjectFile  = Join-Path $ProjectDir 'OpenSteamTool.Injector.csproj'
$PublishDir   = Join-Path $PSScriptRoot 'publish'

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

# ── 1. Clean ─────────────────────────────────────────────────────
if ($Clean) {
    Write-Host '==> Clean bin/obj...' -ForegroundColor Cyan
    dotnet clean $ProjectFile -c $Configuration --nologo
}

# ── 2. Restore ──────────────────────────────────────────────────
Write-Host '==> Restore...' -ForegroundColor Cyan
dotnet restore $ProjectFile --nologo
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

# ── 3. Build ────────────────────────────────────────────────────
Write-Host "==> Build ($Configuration)..." -ForegroundColor Cyan
dotnet build $ProjectFile -c $Configuration --nologo
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

# ── 4. Publish ──────────────────────────────────────────────────
if (-not $NoPublish) {
    Write-Host "==> Publish ($Configuration)..." -ForegroundColor Cyan

    $publishArgs = @(
        'publish', $ProjectFile,
        '-c', $Configuration,
        '-o', $PublishDir,
        '--nologo'
    )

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

    $exe = Join-Path $PublishDir 'OpenSteamTool.Injector.exe'
    if (Test-Path $exe) {
        $sizeMB = [math]::Round((Get-Item $exe).Length / 1MB, 2)
        Write-Host "    输出: $exe" -ForegroundColor Green
        Write-Host "    大小: $sizeMB MB" -ForegroundColor Green
    }
} else {
    Write-Host '==> Build 完成 (跳过 Publish)' -ForegroundColor Green
}
