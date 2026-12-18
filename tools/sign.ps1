# 应龙工具箱可选代码签名助手。
# 开源构建不要求代码签名证书；只有显式调用签名流程时才需要准备 PFX 和密码。
#
# 可通过环境变量覆盖默认配置：
#   YINGLONG_PFX_PATH          PFX 证书路径
#   YINGLONG_PFX_PASSWORD      PFX 密码（也可使用 tools/signing/pfx-password.txt）
#   SIGNTOOL_PATH              signtool.exe 路径
#   YINGLONG_EXPECT_THUMBPRINT 期望的证书指纹（可选校验）
#   YINGLONG_EXPECT_SUBJECT    期望的证书主题片段（可选校验）

param(
    [string]$PfxPath = $(if ($env:YINGLONG_PFX_PATH) { $env:YINGLONG_PFX_PATH } else { '' }),
    [string]$Password = $(if ($env:YINGLONG_PFX_PASSWORD) { $env:YINGLONG_PFX_PASSWORD } else { '' }),
    [string]$ExpectedThumbprint = $(if ($env:YINGLONG_EXPECT_THUMBPRINT) { $env:YINGLONG_EXPECT_THUMBPRINT } else { '' }),
    [string]$ExpectedSubject = $(if ($env:YINGLONG_EXPECT_SUBJECT) { $env:YINGLONG_EXPECT_SUBJECT } else { '' }),
    [string]$SigntoolPath = $(if ($env:SIGNTOOL_PATH) { $env:SIGNTOOL_PATH } else { '' }),
    [string]$TimestampUrl = $(if ($env:YINGLONG_TIMESTAMP_URL) { $env:YINGLONG_TIMESTAMP_URL } else { '' })
)

$script:YingLongSignRoot = Split-Path -Parent $PSScriptRoot
$script:YingLongSignDir = Join-Path $script:YingLongSignRoot 'tools\signing'

if (-not $PfxPath) {
    $PfxPath = Join-Path $script:YingLongSignDir 'yinglong-codesign.pfx'
}
$script:YingLongPfx = $PfxPath

if (-not $Password) {
    $passwordFile = Join-Path $script:YingLongSignDir 'pfx-password.txt'
    if (Test-Path -LiteralPath $passwordFile) {
        $Password = (Get-Content -LiteralPath $passwordFile -Raw).Trim()
    }
}
$script:YingLongPwd = $Password
$script:YingLongThumbprint = $ExpectedThumbprint
$script:YingLongSubject = $ExpectedSubject

if (-not $SigntoolPath -or -not (Test-Path -LiteralPath $SigntoolPath)) {
    $windowsKits = Join-Path ${env:ProgramFiles(x86)} 'Windows Kits\10\bin'
    if (Test-Path -LiteralPath $windowsKits) {
        $SigntoolPath = Get-ChildItem -LiteralPath $windowsKits -Directory -ErrorAction SilentlyContinue |
            Sort-Object Name -Descending |
            ForEach-Object { Join-Path $_.FullName 'x64\signtool.exe' } |
            Where-Object { Test-Path -LiteralPath $_ } |
            Select-Object -First 1
    }
}
$script:Signtool = $SigntoolPath
$script:TimestampUrl = $TimestampUrl

function Test-YingLongSigningConfigured {
    return (Test-Path -LiteralPath $script:YingLongPfx) -and
        (-not [string]::IsNullOrWhiteSpace($script:YingLongPwd)) -and
        ($script:Signtool -and (Test-Path -LiteralPath $script:Signtool))
}

function Sign-YingLongFile {
    param(
        [Parameter(Mandatory = $true)][string]$Path,
        [switch]$SkipTrustValidation
    )

    if (-not (Test-Path -LiteralPath $Path)) {
        throw "待签文件不存在：$Path"
    }
    if (-not (Test-Path -LiteralPath $script:YingLongPfx)) {
        throw "未找到 PFX 证书：$($script:YingLongPfx)。开源构建可以不签名；如需签名，请使用自己的证书。"
    }
    if ([string]::IsNullOrWhiteSpace($script:YingLongPwd)) {
        throw "未提供 PFX 密码：请设置 YINGLONG_PFX_PASSWORD，或放置 tools/signing/pfx-password.txt。"
    }
    if (-not $script:Signtool -or -not (Test-Path -LiteralPath $script:Signtool)) {
        throw "未找到 signtool.exe：请设置 SIGNTOOL_PATH，或安装 Windows SDK。"
    }

    $signArguments = @('sign', '/fd', 'SHA256')
    if (-not [string]::IsNullOrWhiteSpace($script:TimestampUrl)) {
        $signArguments += @('/tr', $script:TimestampUrl, '/td', 'SHA256')
    }
    $signArguments += @('/f', $script:YingLongPfx, '/p', $script:YingLongPwd, $Path)

    & $script:Signtool @signArguments | Out-Null
    if ($LASTEXITCODE -ne 0) {
        throw "signtool sign 失败（$LASTEXITCODE）：$Path"
    }

    Assert-YingLongSignature -Path $Path -SkipTrustValidation:$SkipTrustValidation
}

function Assert-YingLongSignature {
    param(
        [Parameter(Mandatory = $true)][string]$Path,
        [switch]$SkipTrustValidation
    )

    $sig = Get-AuthenticodeSignature -LiteralPath $Path
    if ($null -eq $sig.SignerCertificate) {
        throw "未找到签名证书：$Path"
    }

    if (-not $SkipTrustValidation -and $sig.Status -ne 'Valid') {
        throw "签名信任校验失败（$($sig.Status)）：$Path。若使用未加入本机受信任根的自签名证书，可显式跳过信任校验。"
    }

    if ($script:YingLongThumbprint -and
        $sig.SignerCertificate.Thumbprint -ne $script:YingLongThumbprint) {
        throw "签名者指纹不匹配（$($sig.SignerCertificate.Thumbprint)），期望 $($script:YingLongThumbprint)：$Path"
    }

    if ($script:YingLongSubject -and
        $sig.SignerCertificate.Subject -notlike "*$($script:YingLongSubject)*") {
        throw "签名者主体不匹配（$($sig.SignerCertificate.Subject)），期望包含 $($script:YingLongSubject)：$Path"
    }
}
