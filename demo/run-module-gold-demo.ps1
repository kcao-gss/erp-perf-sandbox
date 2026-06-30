param(
    [Parameter(Mandatory = $true)]
    [ValidateSet("OrderProcessor", "InventoryReport", "CustomerLookup", "LegacyReport")]
    [string]$Module
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot

Write-Host "$Module baseline correctness:"
& "$root\benchmarks\run-module.ps1" -Module $Module -Mode test
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

Write-Host ""
Write-Host "$Module before optimization gate. This is expected to fail:"
& "$root\benchmarks\run-module.ps1" -Module $Module -Mode verify
if ($LASTEXITCODE -eq 0) {
    Write-Warning "Verify unexpectedly passed. The fixture may already be optimized."
    exit 1
}

& "$root\benchmarks\reset-from-gold.ps1" -Module $Module
try {
    Write-Host ""
    Write-Host "$Module after optimization gate:"
    & "$root\benchmarks\run-module.ps1" -Module $Module -Mode verify
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
}
finally {
    & "$root\benchmarks\reset-from-gold.ps1" -Module $Module -Reverse
}

