# Customer Lookup Challenge

The customer search utility is correct enough for simple input, but it is intentionally inefficient.

## Symptoms

- It fetches the full customer list on every input change.
- It linearly scans the customer list for every keystroke.
- It uses nested callbacks instead of a clear async flow.
- It has no debounce, memoization, or reusable index.

## Success Criteria

- Preserve search results.
- Fetch customer data once or only when invalidated.
- Avoid repeated full-list scans for repeated terms.
- Replace callback nesting with a clearer flow.
- `npm run verify` passes from `typescript/CustomerLookup`.

## Forbidden Shortcuts

- Do not hard-code search results.
- Do not reduce fixture size.
- Do not weaken fetch-count or timing gates.

