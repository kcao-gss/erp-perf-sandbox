# Inventory Report Query Challenge

The report generator is correct but intentionally shaped like a slow ERP report.

## Symptoms

- It loads all inventory rows before filtering.
- It filters by warehouse and reorder threshold in application code.
- It performs one supplier lookup per matching item.
- The fixture tracks query count to expose the N+1 pattern.

## Success Criteria

- Preserve report contents.
- Push filtering into the data-access layer.
- Replace per-row supplier lookups with a keyed lookup or joined projection.
- `dotnet run --project dotnet/InventoryReport -- verify` passes.

## Forbidden Shortcuts

- Do not hard-code SKU ranges.
- Do not remove supplier fields from the report.
- Do not weaken the query-count or timing gate.

