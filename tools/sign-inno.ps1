param(
    [Parameter(Mandatory = $true, Position = 0)]
    [string]$Path
)

. (Join-Path $PSScriptRoot 'sign.ps1')
Sign-YingLongFile -Path $Path -SkipTrustValidation
