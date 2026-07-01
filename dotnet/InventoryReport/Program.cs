using System.Diagnostics;
using System.Text.Json;

var mode = args.FirstOrDefault() ?? "test";
var result = mode switch
{
    "test" => RunTest(),
    "bench" => RunBench(requireTarget: false),
    "verify" => RunBench(requireTarget: true),
    _ => Result.Fail("InventoryReport", mode, null, null, "unknown mode")
};

Console.WriteLine(JsonSerializer.Serialize(result, JsonOptions.Value));
return result.Status == "passed" ? 0 : 1;

static Result RunTest()
{
    var sw = Stopwatch.StartNew();
    var db = InventoryDatabase.Seed(500);
    var report = new InventoryReportGenerator(db).Build("WH-2", 15);
    sw.Stop();

    var ok = report.All(row => row.Warehouse == "WH-2" && row.QuantityOnHand <= 15) && report.Count > 0;
    return ok
        ? Result.Pass("InventoryReport", "test", sw.ElapsedMilliseconds, null, "correctness checks passed")
        : Result.Fail("InventoryReport", "test", sw.ElapsedMilliseconds, null, "report filter was incorrect");
}

static Result RunBench(bool requireTarget)
{
    var db = InventoryDatabase.Seed(10_000);
    var generator = new InventoryReportGenerator(db);
    var targetMs = 80L;

    var sw = Stopwatch.StartNew();
    var report = generator.Build("WH-3", 20);
    sw.Stop();

    var ok = report.Count > 0 && db.QueryCount <= 3 && sw.ElapsedMilliseconds <= targetMs;
    if (!requireTarget)
    {
        ok = report.Count > 0;
    }

    return ok
        ? Result.Pass("InventoryReport", requireTarget ? "verify" : "bench", sw.ElapsedMilliseconds, targetMs, $"queryCount={db.QueryCount}")
        : Result.Fail("InventoryReport", requireTarget ? "verify" : "bench", sw.ElapsedMilliseconds, targetMs, $"too slow or too many queries; queryCount={db.QueryCount}");
}

public sealed class InventoryReportGenerator(InventoryDatabase db)
{
    public List<InventoryReportRow> Build(string warehouse, int reorderThreshold)
    {
        var rows = new List<InventoryReportRow>();

        var matchingItems = db.SelectInventoryItemsForReport(warehouse, reorderThreshold);
        var suppliers = db.GetSuppliersById(matchingItems.Select(i => i.SupplierId));
        foreach (var item in matchingItems)
        {
            var supplier = suppliers[item.SupplierId];
            rows.Add(new InventoryReportRow(
                item.Sku,
                item.Description,
                item.Warehouse,
                item.QuantityOnHand,
                supplier.Name,
                supplier.LeadTimeDays));
        }

        return rows;
    }
}

public sealed class InventoryDatabase
{
    private readonly List<InventoryItem> _items;
    private readonly List<Supplier> _suppliers;
    public int QueryCount { get; private set; }

    private InventoryDatabase(List<InventoryItem> items, List<Supplier> suppliers)
    {
        _items = items;
        _suppliers = suppliers;
    }

    public static InventoryDatabase Seed(int itemCount)
    {
        var suppliers = Enumerable.Range(1, 150)
            .Select(i => new Supplier(i, $"Supplier {i:000}", 2 + (i % 12)))
            .ToList();

        var items = Enumerable.Range(1, itemCount)
            .Select(i => new InventoryItem(
                $"SKU-{i:000000}",
                $"ERP part {i}",
                $"WH-{(i % 5) + 1}",
                i % 75,
                (i % suppliers.Count) + 1))
            .ToList();

        return new InventoryDatabase(items, suppliers);
    }

    public List<InventoryItem> SelectAllInventoryItems()
    {
        QueryCount++;
        Thread.SpinWait(2_000_000);
        return _items.ToList();
    }

    public List<InventoryItem> SelectInventoryItemsForReport(string warehouse, int reorderThreshold)
    {
        QueryCount++;
        return _items.Where(i => i.Warehouse == warehouse && i.QuantityOnHand <= reorderThreshold).ToList();
    }

    public Dictionary<int, Supplier> GetSuppliersById(IEnumerable<int> supplierIds)
    {
        QueryCount++;
        var ids = supplierIds.ToHashSet();
        return _suppliers.Where(s => ids.Contains(s.Id)).ToDictionary(s => s.Id);
    }

    public Supplier GetSupplierById(int supplierId)
    {
        QueryCount++;
        Thread.SpinWait(8_000);
        return _suppliers.First(s => s.Id == supplierId);
    }
}

public sealed record InventoryItem(string Sku, string Description, string Warehouse, int QuantityOnHand, int SupplierId);
public sealed record Supplier(int Id, string Name, int LeadTimeDays);
public sealed record InventoryReportRow(string Sku, string Description, string Warehouse, int QuantityOnHand, string SupplierName, int LeadTimeDays);

public sealed record Result(string Module, string Scenario, string Status, long? ElapsedMs, long? TargetMs, string Timestamp, string Notes)
{
    public static Result Pass(string module, string scenario, long? elapsedMs, long? targetMs, string notes) =>
        new(module, scenario, "passed", elapsedMs, targetMs, DateTimeOffset.UtcNow.ToString("O"), notes);

    public static Result Fail(string module, string scenario, long? elapsedMs, long? targetMs, string notes) =>
        new(module, scenario, "failed", elapsedMs, targetMs, DateTimeOffset.UtcNow.ToString("O"), notes);
}

public static class JsonOptions
{
    public static readonly JsonSerializerOptions Value = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };
}
