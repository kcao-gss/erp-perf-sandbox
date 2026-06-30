import fs from "node:fs";
import path from "node:path";
import { performance } from "node:perf_hooks";
import { fileURLToPath } from "node:url";

const here = path.dirname(fileURLToPath(import.meta.url));
const moduleDir = path.resolve(here, "..");
const sourcePath = path.join(moduleDir, "LegacyReport.cob");
const mode = process.argv[2] ?? "test";

const start = performance.now();
const source = fs.readFileSync(sourcePath, "utf8");
const metrics = analyze(source);
const elapsed = Math.round(performance.now() - start);

let ok = true;
let notes = `sequentialScans=${metrics.sequentialScans}; redundantFileOps=${metrics.redundantFileOps}; duplicatedLayouts=${metrics.duplicatedLayouts}`;

if (mode === "test") {
  ok = source.includes("IDENTIFICATION DIVISION.") && source.includes("PROCEDURE DIVISION.");
} else if (mode === "verify") {
  ok = metrics.sequentialScans <= 1 && metrics.redundantFileOps === 0 && metrics.duplicatedLayouts === 0;
} else if (mode !== "bench") {
  ok = false;
  notes = "unknown mode";
}

const result = {
  module: "LegacyReport",
  scenario: mode,
  status: ok ? "passed" : "failed",
  elapsedMs: elapsed,
  targetMs: null,
  timestamp: new Date().toISOString(),
  notes
};

console.log(JSON.stringify(result));
process.exit(ok ? 0 : 1);

function analyze(text) {
  const upper = text.toUpperCase();
  const buildReport = paragraph(upper, "BUILD-REPORT.");
  return {
    sequentialScans: count(upper, "PERFORM VARYING") + count(upper, "UNTIL ORD-IDX > ORDER-COUNT"),
    redundantFileOps: count(buildReport, "OPEN INPUT ORDER-FILE") + count(buildReport, "CLOSE ORDER-FILE"),
    duplicatedLayouts: count(upper, "01  CUSTOMER-REC.") > 0 && !upper.includes("COPY \"INLINE-CUSTOMER-LAYOUT.CPY\"") ? 1 : 0
  };
}

function count(text, token) {
  return text.split(token).length - 1;
}

function paragraph(text, label) {
  const labelIndex = text.indexOf(`\n       ${label}`);
  if (labelIndex < 0) {
    return "";
  }

  const rest = text.slice(labelIndex + label.length + 8);
  const nextLabel = rest.search(/\n       [A-Z0-9-]+\./);
  return nextLabel < 0 ? rest : rest.slice(0, nextLabel);
}
