param(
    [ValidateSet("test", "bench", "verify")]
    [string]$Mode = "test"
)

$ErrorActionPreference = "Continue"
$root = Split-Path -Parent $PSScriptRoot
$modules = @("OrderProcessor", "InventoryReport", "CustomerLookup", "LegacyReport")
$failed = $false

foreach ($module in $modules) {
    & "$PSScriptRoot\run-module.ps1" -Module $module -Mode $Mode
    if ($LASTEXITCODE -ne 0) {
        $failed = $true
    }
}

if ($failed) {
    exit 1
}

exit 0

