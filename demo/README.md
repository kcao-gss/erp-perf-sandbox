# InventoryReport Demo Flow

This folder gives you a reliable vertical slice for demo day.

The active repo starts in the slow "before" state. Use these scripts to show the failure, apply the gold patch as a fallback/safety-net stand-in for the Claude loop, prove the after state, and reset back to before.

```powershell
.\demo\01-show-before.ps1
.\demo\02-apply-gold.ps1
.\demo\03-show-after.ps1
.\demo\04-reset.ps1
```

For the live demo, swap `02-apply-gold.ps1` with your Claude Code looping harness. Keep it around as the emergency eject handle.

Run the same fallback flow for any module:

```powershell
.\demo\run-module-gold-demo.ps1 -Module OrderProcessor
.\demo\run-all-gold-demo.ps1
```

Generate a Markdown summary table:

```powershell
.\demo\results-summary.ps1
```
