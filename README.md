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

