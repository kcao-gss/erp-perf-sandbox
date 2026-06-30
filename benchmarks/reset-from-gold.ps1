param(
    [Parameter(Mandatory = $true)]
    [ValidateSet("OrderProcessor", "InventoryReport", "CustomerLookup", "LegacyReport")]
    [string]$Module
)

$root = Split-Path -Parent $PSScriptRoot
$patch = Join-Path $root "fixtures\gold-patches\$Module.patch"

if (-not (Test-Path $patch)) {
    Write-Error "Gold patch not found: $patch"
    exit 1
}

Write-Host "Apply this fixture patch with your preferred git patch workflow:"
Write-Host $patch
Write-Host ""
Get-Content $patch

