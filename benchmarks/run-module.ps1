param(
    [Parameter(Mandatory = $true)]
    [ValidateSet("OrderProcessor", "InventoryReport", "CustomerLookup", "LegacyReport")]
    [string]$Module,

    [ValidateSet("test", "bench", "verify")]
    [string]$Mode = "test"
)

$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot

switch ($Module) {
    "OrderProcessor" {
        dotnet run --project "$root\dotnet\OrderProcessor\OrderProcessor.csproj" -- $Mode
        exit $LASTEXITCODE
    }
    "InventoryReport" {
        dotnet run --project "$root\dotnet\InventoryReport\InventoryReport.csproj" -- $Mode
        exit $LASTEXITCODE
    }
    "CustomerLookup" {
        Push-Location "$root\typescript\CustomerLookup"
        try {
            npm run $Mode --silent
            exit $LASTEXITCODE
        }
        finally {
            Pop-Location
        }
    }
    "LegacyReport" {
        node "$root\cobol\LegacyReport\tools\static-check.mjs" $Mode
        exit $LASTEXITCODE
    }
}

