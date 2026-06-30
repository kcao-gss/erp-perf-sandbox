param(
    [Parameter(Mandatory = $true)]
    [ValidateSet("OrderProcessor", "InventoryReport", "CustomerLookup", "LegacyReport")]
    [string]$Module,

    [switch]$Reverse,

    [switch]$Quiet
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$patch = Join-Path $root "fixtures\gold-patches\$Module.patch"

if (-not (Test-Path $patch)) {
    Write-Error "Gold patch not found: $patch"
    exit 1
}

if ($Reverse) {
    git -C $root apply -R --check $patch
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
    git -C $root apply -R $patch
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
    if (-not $Quiet) {
        Write-Host "Reversed $Module gold patch."
    }
} else {
    git -C $root apply --check $patch
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
    git -C $root apply $patch
    if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
    if (-not $Quiet) {
        Write-Host "Applied $Module gold patch."
    }
}
