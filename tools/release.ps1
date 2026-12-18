# 应龙工具箱开源版本地出包脚本。
# 流程：契约核对 → 构建外壳/服务 → 合并运行目录 → 可选签名 → 生成源码包
#       → 标准安装版（Inno Setup，可选）→ 绿色免安装版 → 生成 SHA256。
#
# 默认不签名、不写桌面备份；需要签名时显式传入 -Sign，并准备自己的 PFX。
# 内核 DLL 需提前构建，或通过 -KernelDllPath 指定。

param(
    [string]$Version = '1.0.0',
    [string]$KernelDllPath = '',
    [string]$DotNetPath = '',
    [string]$InnoSetupCompiler = '',
    [string]$BackupDirectory = '',
    [string]$ManualPdfPath = '',
    [string]$QuickStartPath = '',
    [switch]$Sign,
    [switch]$AllowUnsignedKernel,
    [switch]$SkipInstaller
)

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$build = Join-Path $root '_build'
$stage = Join-Path $build 'stage'
$dist = Join-Path $root 'dist'

if (-not $ManualPdfPath) {
    $ManualPdfPath = Join-Path $root "docs\manual\应龙工具箱-$Version-使用手册.pdf"
}
if (-not $QuickStartPath) {
    $QuickStartPath = Join-Path $root 'docs\快速使用说明.txt'
}

if ($Sign -and $AllowUnsignedKernel) {
    throw '官方签名构建不能同时指定 -AllowUnsignedKernel。'
}
if (-not $Sign -and -not $AllowUnsignedKernel) {
    $AllowUnsignedKernel = $true
    Write-Warning '未指定 -Sign：本次为源码/开发构建，将显式放行未签名内核；产物不得作为官方 Release 上传。'
}

function Copy-Tree {
    param([string]$Source, [string]$Destination, [string[]]$ExcludeDirs = @())

    New-Item -ItemType Directory -Force -Path $Destination | Out-Null
    foreach ($item in Get-ChildItem -LiteralPath $Source -Force) {
        if ($item.PSIsContainer) {
            if ($ExcludeDirs -contains $item.Name) { continue }
            Copy-Tree -Source $item.FullName -Destination (Join-Path $Destination $item.Name) -ExcludeDirs $ExcludeDirs
        } else {
            Copy-Item -LiteralPath $item.FullName -Destination (Join-Path $Destination $item.Name) -Force
        }
    }
}

function Resolve-DotNet {
    if ($DotNetPath -and (Test-Path -LiteralPath $DotNetPath)) {
        return $DotNetPath
    }

    $command = Get-Command dotnet -ErrorAction SilentlyContinue
    if ($command) { return $command.Source }

    $fallback = Join-Path $env:ProgramFiles 'dotnet\dotnet.exe'
    if (Test-Path -LiteralPath $fallback) { return $fallback }

    throw '未找到 dotnet，请安装 .NET SDK，或通过 -DotNetPath 指定 dotnet.exe。'
}

function Resolve-InnoSetupCompiler {
    if ($InnoSetupCompiler -and (Test-Path -LiteralPath $InnoSetupCompiler)) {
        return $InnoSetupCompiler
    }

    $command = Get-Command ISCC.exe -ErrorAction SilentlyContinue
    if ($command) { return $command.Source }

    $candidates = @(
        (Join-Path $env:LOCALAPPDATA 'Programs\Inno Setup 6\ISCC.exe'),
        (Join-Path ${env:ProgramFiles(x86)} 'Inno Setup 6\ISCC.exe'),
        (Join-Path $env:ProgramFiles 'Inno Setup 6\ISCC.exe')
    )

    foreach ($candidate in $candidates) {
        if ($candidate -and (Test-Path -LiteralPath $candidate)) { return $candidate }
    }

    return $null
}

function Find-BuildOutput {
    param([string]$ConfigurationRoot, [string]$OutputFileName)

    if (-not (Test-Path -LiteralPath $ConfigurationRoot)) { return $null }

    return Get-ChildItem -LiteralPath $ConfigurationRoot -Directory -ErrorAction SilentlyContinue |
        Sort-Object Name -Descending |
        ForEach-Object { Join-Path $_.FullName "win-x64\$OutputFileName" } |
        Where-Object { Test-Path -LiteralPath $_ } |
        Select-Object -First 1
}

function New-InstallerDocumentBundle {
    param(
        [string]$InstallerPath,
        [string]$Version,
        [string]$ManualPdf,
        [string]$QuickStart,
        [string]$BuildRoot,
        [string]$DistDirectory
    )

    foreach ($required in @($InstallerPath, $ManualPdf, $QuickStart)) {
        if (-not (Test-Path -LiteralPath $required)) {
            throw "安装版含文档 ZIP 缺少文件：$required"
        }
    }

    $bundleStage = Join-Path $BuildRoot 'installer-bundle'
    if (Test-Path -LiteralPath $bundleStage) {
        Remove-Item -LiteralPath $bundleStage -Recurse -Force
    }
    New-Item -ItemType Directory -Force -Path $bundleStage | Out-Null

    $bundleFiles = @(
        (Copy-Item -LiteralPath $InstallerPath -Destination $bundleStage -PassThru),
        (Copy-Item -LiteralPath $ManualPdf -Destination $bundleStage -PassThru),
        (Copy-Item -LiteralPath $QuickStart -Destination $bundleStage -PassThru)
    )

    $checksumLines = foreach ($file in $bundleFiles) {
        $hash = (Get-FileHash -LiteralPath $file.FullName -Algorithm SHA256).Hash
        "$hash *$($file.Name)"
    }
    $checksumLines | Set-Content -LiteralPath (Join-Path $bundleStage 'SHA256.txt') -Encoding utf8

    $bundleZip = Join-Path $DistDirectory "应龙工具箱-$Version-安装版含文档.zip"
    if (Test-Path -LiteralPath $bundleZip) {
        Remove-Item -LiteralPath $bundleZip -Force
    }
    Compress-Archive -Path (Join-Path $bundleStage '*') -DestinationPath $bundleZip -CompressionLevel Optimal

    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $archive = [System.IO.Compression.ZipFile]::OpenRead($bundleZip)
    try {
        $nestedEntry = $archive.Entries | Where-Object { $_.FullName -match '[\\/]' } | Select-Object -First 1
        if ($nestedEntry) {
            throw "安装版含文档 ZIP 不应包含顶层子目录：$($nestedEntry.FullName)"
        }
    } finally {
        $archive.Dispose()
    }

    return $bundleZip
}

$dotnet = Resolve-DotNet

if (-not $KernelDllPath) {
    $KernelDllPath = Join-Path $root 'rust\dist\YingLong.Core.dll'
}
if (-not (Test-Path -LiteralPath $KernelDllPath)) {
    throw "缺少内核产物：$KernelDllPath。请先构建 Rust 内核，或通过 -KernelDllPath 指定 YingLong.Core.dll。"
}

if (Test-Path -LiteralPath $build) {
    Remove-Item -LiteralPath $build -Recurse -Force
}
New-Item -ItemType Directory -Force -Path $stage, (Join-Path $build 'source'), (Join-Path $build 'green'), $dist | Out-Null

Write-Output '[1/7] 契约核对'
& (Join-Path $root 'tools\check-contract.ps1') -Dll $KernelDllPath -ShellDir (Join-Path $root 'shell\YingLongToolbox') -RequireAll
if ($LASTEXITCODE -ne 0) { throw '契约核对失败，停止出包' }

Write-Output '[2/7] 构建外壳与服务'
$shellBuildArgs = @('build', (Join-Path $root 'shell\YingLongToolbox\YingLongToolbox.csproj'), '-c', 'Release', '-p:Platform=x64')
$serviceBuildArgs = @('build', (Join-Path $root 'service\YingLongService\YingLongService.csproj'), '-c', 'Release', '-p:Platform=x64')
if ($AllowUnsignedKernel) {
    $shellBuildArgs += '-p:YingLongAllowUnsignedKernel=true'
    $serviceBuildArgs += '-p:YingLongAllowUnsignedKernel=true'
}

& $dotnet @shellBuildArgs | Select-Object -Last 5
if ($LASTEXITCODE -ne 0) { throw '外壳构建失败' }

& $dotnet @serviceBuildArgs | Select-Object -Last 5
if ($LASTEXITCODE -ne 0) { throw '服务构建失败' }

$shellExe = Find-BuildOutput `
    -ConfigurationRoot (Join-Path $root 'shell\YingLongToolbox\bin\x64\Release') `
    -OutputFileName 'YingLongToolbox.exe'
$serviceExe = Find-BuildOutput `
    -ConfigurationRoot (Join-Path $root 'service\YingLongService\bin\x64\Release') `
    -OutputFileName 'YingLongService.exe'

if (-not $shellExe) { throw '找不到外壳构建输出 YingLongToolbox.exe' }
if (-not $serviceExe) { throw '找不到服务构建输出 YingLongService.exe' }

$shellOut = Split-Path -Parent $shellExe
$svcOut = Split-Path -Parent $serviceExe

Write-Output '[3/7] 合并运行目录'
Copy-Item -Path (Join-Path $shellOut '*') -Destination $stage -Recurse -Force
Get-ChildItem -LiteralPath $stage -Recurse -File -Filter '*.pdb' | Remove-Item -Force

foreach ($name in @('YingLongService.exe', 'YingLongService.dll', 'YingLongService.deps.json', 'YingLongService.runtimeconfig.json')) {
    $sourceFile = Join-Path $svcOut $name
    if (Test-Path -LiteralPath $sourceFile) {
        Copy-Item -LiteralPath $sourceFile -Destination (Join-Path $stage $name) -Force
    }
}
Copy-Item -LiteralPath $KernelDllPath -Destination (Join-Path $stage 'YingLong.Core.dll') -Force

if ($Sign) {
    Write-Output '[4/7] 签名（内核 / 外壳 / 服务）'
    $env:YINGLONG_EXPECT_THUMBPRINT = 'DFB5BE25C204248432CE9AA0F52968C032F67EC3'
    $env:YINGLONG_EXPECT_SUBJECT = 'CN=应龙, O=YingLong'
    . (Join-Path $root 'tools\sign.ps1')
    if (-not (Test-YingLongSigningConfigured)) {
        throw '已指定 -Sign，但证书、密码或 signtool 未配置完整。'
    }

    foreach ($name in @('YingLongToolbox.exe', 'YingLongToolbox.dll', 'YingLongService.exe', 'YingLongService.dll', 'YingLong.Core.dll')) {
        $file = Join-Path $stage $name
        if (Test-Path -LiteralPath $file) {
            Sign-YingLongFile -Path $file -SkipTrustValidation
        }
    }
} else {
    Write-Output '[4/7] 未指定 -Sign，使用开发构建内核放行开关'
}

Write-Output '[4b/7] 内核加载签名自检'
$signatureCheckExe = Join-Path $stage 'YingLongToolbox.exe'
$signatureCheckResult = Join-Path $build 'kernel-signature-check.txt'
if (Test-Path -LiteralPath $signatureCheckResult) {
    Remove-Item -LiteralPath $signatureCheckResult -Force
}
$env:YINGLONG_SIGN_CHECK_RESULT_FILE = $signatureCheckResult
$checkProcess = Start-Process -FilePath $signatureCheckExe -ArgumentList '--verify-kernel-signature' -Wait -PassThru
$checkDetail = if (Test-Path -LiteralPath $signatureCheckResult) {
    Get-Content -LiteralPath $signatureCheckResult -Raw
} else {
    "未生成自检结果文件，退出码 $($checkProcess.ExitCode)"
}
if ($checkProcess.ExitCode -ne 0) {
    throw "内核加载签名自检失败（退出码 $($checkProcess.ExitCode)）：$checkDetail"
}
Write-Output "内核加载自检通过：$checkDetail"

Write-Output '[5/7] 生成源码包'
$srcRoot = Join-Path $build "source\应龙工具箱-$Version-源码"
New-Item -ItemType Directory -Force -Path $srcRoot | Out-Null

$rootFiles = @(
    'README.md',
    'LICENSE',
    'CHANGELOG.md',
    'CONTRIBUTING.md',
    '开源说明.md',
    '.gitignore'
)
foreach ($name in $rootFiles) {
    $file = Join-Path $root $name
    if (Test-Path -LiteralPath $file) {
        Copy-Item -LiteralPath $file -Destination (Join-Path $srcRoot $name) -Force
    }
}

Copy-Tree (Join-Path $root 'docs') (Join-Path $srcRoot 'docs') @()
Copy-Tree (Join-Path $root 'contracts') (Join-Path $srcRoot 'contracts') @()
Copy-Tree (Join-Path $root 'installer') (Join-Path $srcRoot 'installer') @('Output', 'output')
Copy-Tree (Join-Path $root 'tools') (Join-Path $srcRoot 'tools') @('signing', '__pycache__')
Copy-Tree (Join-Path $root 'rust\apps') (Join-Path $srcRoot 'rust\apps') @('target')
Copy-Item -LiteralPath (Join-Path $root 'rust\Cargo.toml') -Destination (Join-Path $srcRoot 'rust\Cargo.toml') -Force
if (Test-Path -LiteralPath (Join-Path $root 'rust\Cargo.lock')) {
    Copy-Item -LiteralPath (Join-Path $root 'rust\Cargo.lock') -Destination (Join-Path $srcRoot 'rust\Cargo.lock') -Force
}
Copy-Tree (Join-Path $root 'shell\YingLongToolbox') (Join-Path $srcRoot 'shell\YingLongToolbox') @('bin', 'obj', '.vs')
Copy-Tree (Join-Path $root 'service\YingLongService') (Join-Path $srcRoot 'service\YingLongService') @('bin', 'obj', '.vs')

$leakedSecrets = Get-ChildItem -LiteralPath $srcRoot -Recurse -File -Force -ErrorAction SilentlyContinue |
    Where-Object {
        $_.Extension -in '.pfx', '.p12', '.key' -or
        $_.Name -eq 'pfx-password.txt'
    }
if ($leakedSecrets) {
    $leakedSecrets | ForEach-Object { Write-Error "源码包包含禁止分发的签名文件：$($_.FullName)" }
    throw '源码包敏感文件检查失败，已停止打包。'
}

$sourceZip = Join-Path $build "source\应龙工具箱-$Version-源码.zip"
Compress-Archive -LiteralPath $srcRoot -DestinationPath $sourceZip -CompressionLevel Optimal -Force
$sourceZipDist = Join-Path $dist (Split-Path -Leaf $sourceZip)
Copy-Item -LiteralPath $sourceZip -Destination $sourceZipDist -Force

$installer = $null
if (-not $SkipInstaller) {
    Write-Output '[6/7] 生成标准安装版'
    $iscc = Resolve-InnoSetupCompiler
    if (-not $iscc) {
        throw '未找到 Inno Setup 6。请安装 Inno Setup，通过 -InnoSetupCompiler 指定 ISCC.exe，或加 -SkipInstaller 只生成绿色版。'
    }

    $isccArgs = @("/DMyVersion=$Version", '/DIncludeSource')
    if ($Sign) {
        $signWrapper = Join-Path $root 'tools\sign-inno.ps1'
        $powerShellExe = Join-Path $PSHOME 'pwsh.exe'
        if (-not (Test-Path -LiteralPath $powerShellExe)) {
            $powerShellExe = 'powershell.exe'
        }
        $innoQuote = '$q'
        $signToolArg = '/SYingLongSign=' + $innoQuote + $powerShellExe + $innoQuote +
            ' -NoProfile -ExecutionPolicy Bypass -File ' + $innoQuote + $signWrapper + $innoQuote + ' $f'
        $isccArgs += '/DEnableYingLongSign'
        $isccArgs += $signToolArg
    }

    & $iscc @isccArgs (Join-Path $root 'installer\yinglong.iss')
    if ($LASTEXITCODE -ne 0) { throw 'Inno Setup 编译失败' }

    $installer = Join-Path $dist "应龙工具箱-$Version-标准安装版.exe"
    if (-not (Test-Path -LiteralPath $installer)) { throw "标准安装版未生成：$installer" }

    if ($Sign) {
        Sign-YingLongFile -Path $installer -SkipTrustValidation
    }
} else {
    Write-Output '[6/7] 已指定 -SkipInstaller，跳过安装器'
}

$installerBundle = $null
if ($installer) {
    Write-Output '[6b/7] 生成安装版含文档 ZIP'
    if ((Test-Path -LiteralPath $ManualPdfPath) -and (Test-Path -LiteralPath $QuickStartPath)) {
        $installerBundle = New-InstallerDocumentBundle `
            -InstallerPath $installer `
            -Version $Version `
            -ManualPdf $ManualPdfPath `
            -QuickStart $QuickStartPath `
            -BuildRoot $build `
            -DistDirectory $dist
        Write-Output "安装版含文档 ZIP：$installerBundle"
    } elseif ($Sign) {
        throw "官方签名构建缺少手册或快速说明：ManualPdf=$ManualPdfPath；QuickStart=$QuickStartPath"
    } else {
        Write-Warning "未找到手册或快速说明，跳过安装版含文档 ZIP：$ManualPdfPath"
    }
}

Write-Output '生成绿色免安装版'
$greenRoot = Join-Path $build "green\应龙工具箱-$Version-绿色免安装版"
New-Item -ItemType Directory -Force -Path $greenRoot | Out-Null
Copy-Item -Path (Join-Path $stage '*') -Destination $greenRoot -Recurse -Force
$greenZip = Join-Path $dist "应龙工具箱-$Version-绿色免安装版.zip"
Compress-Archive -LiteralPath $greenRoot -DestinationPath $greenZip -CompressionLevel Optimal -Force

Write-Output '[7/7] 校验与输出'
$artifacts = @()
if ($installer) { $artifacts += $installer }
if ($installerBundle) { $artifacts += $installerBundle }
$artifacts += $greenZip
$artifacts += $sourceZipDist

$hashFile = Join-Path $dist "应龙工具箱-$Version-SHA256.txt"
$lines = foreach ($file in $artifacts) {
    $hash = (Get-FileHash -LiteralPath $file -Algorithm SHA256).Hash
    "$hash *$([IO.Path]::GetFileName($file))"
}
$lines | Set-Content -LiteralPath $hashFile -Encoding utf8

if ($BackupDirectory) {
    $backup = Join-Path $BackupDirectory "应龙工具箱-$Version"
    New-Item -ItemType Directory -Force -Path $backup | Out-Null
    Copy-Item -LiteralPath ($artifacts + $hashFile) -Destination $backup -Force
    Write-Output "已备份到：$backup"
}

foreach ($file in $artifacts) {
    $hash = (Get-FileHash -LiteralPath $file -Algorithm SHA256).Hash
    Write-Output ("{0}  {1:N1} MB  {2}" -f (Split-Path -Leaf $file), ((Get-Item -LiteralPath $file).Length / 1MB), $hash)
}
Write-Output "SHA256 文件：$hashFile"
Write-Output '出包完成'
