# Order Processing Engine Challenge

The order processor is correct but intentionally inefficient.

## Symptoms

- Nested customer/order loops create an O(n^2) total calculation.
- `HttpClient` is constructed inside the inner loop.
- Async-looking work is blocked synchronously through `.Result`.
- There is no cancellation-token flow.

## Success Criteria

- Preserve customer totals.
- Replace repeated scans with keyed lookup/grouping.
- Avoid per-order `HttpClient` construction.
- Remove sync blocking from the hot path.
- `dotnet run --project dotnet/OrderProcessor -- verify` passes.

## Forbidden Shortcuts

- Do not hard-code fixture totals.
- Do not skip tax calculation.
- Do not weaken benchmark thresholds.

