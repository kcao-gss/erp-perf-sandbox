$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot
$modules = @("LegacyReport", "InventoryReport", "OrderProcessor", "CustomerLookup")
$rows = @()

function Invoke-ModuleVerify($root, $module) {
    $output = & "$root\benchmarks\run-module.ps1" -Module $module -Mode verify 2>&1
    $jsonLine = $output | Where-Object { $_ -match '^\{' } | Select-Object -Last 1
    if (-not $jsonLine) {
        throw "No JSON result emitted for $module. Output: $output"
    }

    return $jsonLine | ConvertFrom-Json
}

function Format-Gain($beforeMs, $afterMs) {
    if ($null -eq $beforeMs -or $null -eq $afterMs -or $afterMs -eq 0) {
        return "n/a"
    }

    $gain = [math]::Round($beforeMs / $afterMs, 1)
    return "${gain}x"
}

foreach ($module in $modules) {
    $beforeJson = Invoke-ModuleVerify $root $module
    & "$root\benchmarks\reset-from-gold.ps1" -Module $module -Quiet
    try {
        $afterJson = Invoke-ModuleVerify $root $module
    }
    finally {
        & "$root\benchmarks\reset-from-gold.ps1" -Module $module -Reverse -Quiet
    }

    $rows += [pscustomobject]@{
        Module = $module
        BeforeStatus = $beforeJson.status
        BeforeMs = $beforeJson.elapsedMs
        BeforeNotes = $beforeJson.notes
        AfterStatus = $afterJson.status
        AfterMs = $afterJson.elapsedMs
        AfterNotes = $afterJson.notes
        Gain = if ($module -eq "LegacyReport") { "static" } else { Format-Gain $beforeJson.elapsedMs $afterJson.elapsedMs }
    }
}

Write-Host "| Module | Before | After | Gain |"
Write-Host "|---|---:|---:|---:|"
foreach ($row in $rows) {
    Write-Host ("| {0} | {1} ms ({2}) | {3} ms ({4}) | {5} |" -f $row.Module, $row.BeforeMs, $row.BeforeStatus, $row.AfterMs, $row.AfterStatus, $row.Gain)
}

Write-Host ""
Write-Host "Notes:"
foreach ($row in $rows) {
    Write-Host ("- {0}: before {1}; after {2}" -f $row.Module, $row.BeforeNotes, $row.AfterNotes)
}
