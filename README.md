# ERP Perf Sandbox

Deliberately inefficient mini-ERP fixtures for a Claude Code looping harness.

This repo starts in the "before" state. The code is intentionally correct but inefficient. Each module provides:

- `challenge.md` describing what the harness should improve
- `benchmark.json` describing test and verification commands
- correctness tests that should pass before and after
- acceptance checks that should fail before optimization and pass after the harness edits the code
- a gold patch under `fixtures/gold-patches/` for demo reset and fallback

## Demo Flow

Recommended meeting order:

1. `cobol/LegacyReport` - familiar legacy ERP shape, validated through cobol-forge compile plus local static checks
2. `dotnet/OrderProcessor` - algorithmic and .NET architecture smells
3. `dotnet/InventoryReport` - query and data-access inefficiency
4. `typescript/CustomerLookup` - frontend/search inefficiency

Run correctness checks:

```powershell
.\benchmarks\run-all.ps1 -Mode test
```

Run acceptance gates:

```powershell
.\benchmarks\run-all.ps1 -Mode verify
```

The initial repo is expected to fail several `verify` checks. That is the point: the looping harness should edit the active source until the verification gates pass.

## InventoryReport Demo Slice

`InventoryReport` is the most polished first vertical slice. It shows a classic ERP report moving from application-side filtering and N+1 supplier lookups to a keyed/report-specific data path.

Use the safety-net gold-patch flow:

```powershell
.\demo\01-show-before.ps1
.\demo\02-apply-gold.ps1
.\demo\03-show-after.ps1
.\demo\04-reset.ps1
```

Or run the whole fallback demo:

```powershell
.\demo\run-inventory-gold-demo.ps1
```

Run every module through the fallback flow and generate a meeting-ready table:

```powershell
.\demo\run-all-gold-demo.ps1
.\demo\results-summary.ps1
```

For the live Claude Code demo, replace `02-apply-gold.ps1` with the looping harness and keep the gold patch as the reset/fallback path.

## Branch-Based Demo

Use branches when you want the clearest before/after comparison:

- `main` - docs, harness scripts, presenter flow, and gold patch fixtures
- `demo/before` - intentionally inefficient active source
- `demo/after` - optimized active source created from the gold patches

Run the branch comparison:

```powershell
git switch demo/before
.\benchmarks\run-all.ps1 -Mode verify

git switch demo/after
.\benchmarks\run-all.ps1 -Mode verify
```

Show source diffs:

```powershell
git diff demo/before..demo/after -- dotnet/InventoryReport
git diff demo/before..demo/after -- dotnet/OrderProcessor
git diff demo/before..demo/after -- typescript/CustomerLookup
git diff demo/before..demo/after -- cobol/LegacyReport
```

## Harness Contract

Each module emits JSON lines shaped like:

```json
{"module":"OrderProcessor","scenario":"test","status":"passed","elapsedMs":123,"targetMs":null,"timestamp":"2026-06-30T20:00:00.0000000Z","notes":"correctness checks passed"}
```

Required fields:

- `module`
- `scenario`
- `status`
- `elapsedMs`
- `targetMs`
- `timestamp`
- `notes`

The external Claude Code looping harness should:

1. Read the module `challenge.md`
2. Run the module test command from `benchmark.json`
3. Edit only active source files
4. Run the verify command
5. Repeat until verify passes

Gold patches are stored under `fixtures/gold-patches/` and are not active source.

## Cobol-Forge Notes

The COBOL module does not require local NetCOBOL. It uses cobol-forge only as the NetCOBOL compile validation path.

- Production MCP URL: `https://cobol-forge.globalshopsolutions.dev/mcp`
- Local development MCP URL: `http://localhost:5080/mcp`
- OAuth client id: `mcp-client`

The harness should use cobol-forge MCP tools:

- `vm_health` before validation
- `compile` for one COBOL source
- `compile_folder` when copybooks are included
- `get_job` or `get_batch` if a compile call times out

COBOL runtime execution is intentionally out of scope for v1 because compile access comes through cobol-forge, not a licensed local/runtime executor.
