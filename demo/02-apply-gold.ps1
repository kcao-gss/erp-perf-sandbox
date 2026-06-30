$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$patch = Join-Path $root "fixtures\gold-patches\InventoryReport.patch"

git -C $root apply --check $patch
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
git -C $root apply $patch
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

Write-Host "Applied InventoryReport gold patch."
