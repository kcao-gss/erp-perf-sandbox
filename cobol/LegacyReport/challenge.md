# Legacy Report Compiler Challenge

The COBOL source is intentionally shaped like legacy ERP code that compiles but has obvious structural inefficiencies.

## Symptoms

- `BUILD-REPORT` performs sequential scans over a flat order table for every customer.
- The order file is opened and closed inside report-building logic.
- Customer layout is duplicated inline instead of consistently using a copybook.

## Success Criteria

- Preserve report intent.
- Reduce sequential-scan markers reported by the static check.
- Remove redundant file open/close markers from the hot report loop.
- Use copybook-oriented layout instead of duplicated inline record structure.
- Validate edited source through cobol-forge MCP `compile` or `compile_folder`.

## Cobol-Forge Validation

Use cobol-forge only for compile validation:

- Production MCP URL: `https://cobol-forge.globalshopsolutions.dev/mcp`
- Local development MCP URL: `http://localhost:5080/mcp`
- OAuth client id: `mcp-client`

Suggested MCP flow:

1. Call `vm_health`.
2. Call `compile_folder` with programs as `{relativePath, filename, source}` and copybooks as `{filename, content}`.
3. If timeout returns a running job or batch, poll with `get_job` or `get_batch`.

Runtime execution is not required for this challenge.

## Forbidden Shortcuts

- Do not remove the report-building behavior.
- Do not satisfy the static check by deleting COBOL divisions wholesale.
- Do not require local NetCOBOL or GnuCOBOL.

