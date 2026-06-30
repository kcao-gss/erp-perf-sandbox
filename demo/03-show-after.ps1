$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot

Write-Host "InventoryReport after optimization gate:"
& "$root\benchmarks\run-module.ps1" -Module InventoryReport -Mode verify
exit $LASTEXITCODE

