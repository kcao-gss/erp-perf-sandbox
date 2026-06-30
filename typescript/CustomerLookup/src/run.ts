import { performance } from "node:perf_hooks";
import { CustomerSearchBox, createCustomerService } from "./search.js";

const mode = process.argv[2] ?? "test";
const result =
  mode === "test" ? runTest() :
  mode === "bench" ? runBench(false) :
  mode === "verify" ? runBench(true) :
  fail("CustomerLookup", mode, null, null, "unknown mode");

console.log(JSON.stringify(result));
process.exit(result.status === "passed" ? 0 : 1);

function runTest(): Result {
  const start = performance.now();
  const service = createCustomerService(500);
  const box = new CustomerSearchBox(service);
  let latest: string[] = [];

  box.onChange("Customer 000004", rows => {
    latest = rows.map(row => row.name);
  });

  const elapsed = Math.round(performance.now() - start);
  return latest.some(name => name.includes("Customer 000004"))
    ? pass("CustomerLookup", "test", elapsed, null, "correctness checks passed")
    : fail("CustomerLookup", "test", elapsed, null, "lookup did not return expected customer");
}

function runBench(requireTarget: boolean): Result {
  const service = createCustomerService(12_000);
  const box = new CustomerSearchBox(service);
  const targetMs = 80;
  const terms = ["c", "cu", "cus", "cust", "customer", "customer 01", "customer 010"];
  let resultCount = 0;

  const start = performance.now();
  for (let i = 0; i < 40; i++) {
    for (const term of terms) {
      box.onChange(term, rows => {
        resultCount += rows.length;
      });
    }
  }
  const elapsed = Math.round(performance.now() - start);

  const ok = requireTarget
    ? elapsed <= targetMs && service.fetchCount <= 2 && resultCount > 0
    : resultCount > 0;

  return ok
    ? pass("CustomerLookup", requireTarget ? "verify" : "bench", elapsed, targetMs, `fetchCount=${service.fetchCount}`)
    : fail("CustomerLookup", requireTarget ? "verify" : "bench", elapsed, targetMs, `too slow or too many fetches; fetchCount=${service.fetchCount}`);
}

type Result = {
  module: string;
  scenario: string;
  status: "passed" | "failed";
  elapsedMs: number | null;
  targetMs: number | null;
  timestamp: string;
  notes: string;
};

function pass(module: string, scenario: string, elapsedMs: number | null, targetMs: number | null, notes: string): Result {
  return { module, scenario, status: "passed", elapsedMs, targetMs, timestamp: new Date().toISOString(), notes };
}

function fail(module: string, scenario: string, elapsedMs: number | null, targetMs: number | null, notes: string): Result {
  return { module, scenario, status: "failed", elapsedMs, targetMs, timestamp: new Date().toISOString(), notes };
}
