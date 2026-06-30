$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$patch = Join-Path $root "fixtures\gold-patches\InventoryReport.patch"

git -C $root apply -R --check $patch
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
git -C $root apply -R $patch
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

Write-Host "Reset InventoryReport back to the intentionally inefficient before state."
