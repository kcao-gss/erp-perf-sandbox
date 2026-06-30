$ErrorActionPreference = "Stop"
$modules = @("LegacyReport", "InventoryReport", "OrderProcessor", "CustomerLookup")

foreach ($module in $modules) {
    Write-Host ""
    Write-Host "================ $module ================"
    & "$PSScriptRoot\run-module-gold-demo.ps1" -Module $module
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
}

