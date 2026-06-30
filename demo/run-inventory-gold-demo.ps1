$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $PSScriptRoot

& "$PSScriptRoot\01-show-before.ps1"
& "$PSScriptRoot\02-apply-gold.ps1"
try {
    & "$PSScriptRoot\03-show-after.ps1"
}
finally {
    & "$PSScriptRoot\04-reset.ps1"
}

