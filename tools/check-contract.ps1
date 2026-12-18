# 契约三处核对：契约清单 ↔ 内核实际导出 ↔ 外壳 P/Invoke 声明。
# 用法：
#   .\tools\check-contract.ps1 -Dll <YingLong.Core.dll> [-ShellDir <外壳源码目录>] [-RequireAll]
# 不给 -RequireAll 时：status=done 的导出必须在内核里存在；内核多出来的导出报错；status=todo 的缺失只提示。
# 给 -RequireAll 时：68 个全部必须在内核里存在（出包前的总关卡）。

param(
    [string]$Contract = (Join-Path $PSScriptRoot '..\contracts\yinglong.contract.json'),
    [Parameter(Mandatory = $true)][string]$Dll,
    [string]$ShellDir = '',
    [switch]$RequireAll
)

$ErrorActionPreference = 'Stop'
$c = Get-Content -LiteralPath $Contract -Raw -Encoding utf8 | ConvertFrom-Json
$declared = @{}; foreach ($e in $c.exports) { $declared[$e.name] = $e }
$fail = [System.Collections.Generic.List[string]]::new()

$dumpbin = 'C:\Program Files\Microsoft Visual Studio\18\Community\VC\Tools\MSVC\14.52.37025\bin\Hostx64\x64\dumpbin.exe'
$inSection = $false; $actual = @{}
foreach ($line in (& $dumpbin /EXPORTS $Dll 2>&1)) {
    if ($line -match '^\s*ordinal\s+hint') { $inSection = $true; continue }
    if ($inSection -and $line -match '^\s*Summary') { break }
    if ($inSection -and $line -match '^\s*\d+\s+[0-9A-Fa-f]+\s+[0-9A-Fa-f]+\s+(\S+)') { $actual[$Matches[1]] = $true }
}

foreach ($name in $declared.Keys) {
    $st = $declared[$name].status
    if ($actual.ContainsKey($name)) { continue }
    if ($st -eq 'done' -or $RequireAll) { $fail.Add("内核缺导出：$name（契约 status=$st）") }
}
foreach ($name in $actual.Keys) {
    if (-not $declared.ContainsKey($name)) { $fail.Add("内核多出未入契约的导出：$name") }
}

if ($ShellDir) {
    $cs = Get-ChildItem -LiteralPath $ShellDir -Recurse -Filter *.cs -ErrorAction SilentlyContinue
    if ($cs) {
        $fresh = [System.Collections.Generic.HashSet[string]]::new()
        foreach ($f in $cs) {
            $txt = Get-Content -LiteralPath $f.FullName -Raw
            if (-not $txt) { continue }
            foreach ($m in [regex]::Matches($txt, 'extern\s+[^\s;]+\s+(YL_\w+)\s*\(')) { [void]$fresh.Add($m.Groups[1].Value) }
        }
        foreach ($name in $fresh) { if (-not $declared.ContainsKey($name)) { $fail.Add("外壳声明了未入契约的导出：$name") } }
        foreach ($name in $declared.Keys) {
            if ($RequireAll -and -not $fresh.Contains($name)) { $fail.Add("外壳未声明契约导出：$name") }
        }
        Write-Output "shell P/Invoke: $($fresh.Count) 个"
    } else { Write-Output " shell 源码目录无 .cs，跳过外壳核对：$ShellDir" }
}

$done = @($c.exports | Where-Object { $_.status -eq 'done' }).Count
Write-Output "contract: $($c.exports.Count) 个导出（done=$done），内核实际导出: $($actual.Count) 个"
if ($fail.Count -gt 0) { $fail | ForEach-Object { Write-Output "FAIL $_" }; exit 1 }
Write-Output 'PASS 契约核对通过'