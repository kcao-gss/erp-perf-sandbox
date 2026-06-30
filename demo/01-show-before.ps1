$ErrorActionPreference = "Continue"
$root = Split-Path -Parent $PSScriptRoot

Write-Host "InventoryReport baseline correctness:"
& "$root\benchmarks\run-module.ps1" -Module InventoryReport -Mode test
if ($LASTEXITCODE -ne 0) {
    exit $LASTEXITCODE
}

Write-Host ""
Write-Host "InventoryReport before optimization gate. This is expected to fail:"
& "$root\benchmarks\run-module.ps1" -Module InventoryReport -Mode verify
if ($LASTEXITCODE -ne 0) {
    exit 0
}

Write-Warning "Verify unexpectedly passed. The fixture may already be optimized."
exit 1

