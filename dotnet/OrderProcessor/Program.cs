using System.Diagnostics;
using System.Text.Json;

var mode = args.FirstOrDefault() ?? "test";
var result = mode switch
{
    "test" => RunTest(),
    "bench" => RunBench(requireTarget: false),
    "verify" => RunBench(requireTarget: true),
    _ => Result.Fail("OrderProcessor", mode, null, null, "unknown mode")
};

Console.WriteLine(JsonSerializer.Serialize(result, JsonOptions.Value));
return result.Status == "passed" ? 0 : 1;

static Result RunTest()
{
    var sw = Stopwatch.StartNew();
    var customers = Fixture.Customers(25);
    var orders = Fixture.Orders(25, 10);
    var processor = new OrderProcessor();
    var summaries = processor.BuildSummaries(customers, orders);
    sw.Stop();

    var expected = orders.GroupBy(o => o.CustomerId).ToDictionary(
        g => g.Key,
        g => g.Sum(o =>
        {
            var customer = customers.First(c => c.Id == o.CustomerId);
            var taxRate = customer.Region == "TX" ? 0.0825m : 0.06m;
            return o.Total + (o.Total * taxRate);
        }));
    var ok = summaries.Count == customers.Count &&
             summaries.All(s => Math.Abs(s.Total - expected[s.CustomerId]) < 0.001m);

    return ok
        ? Result.Pass("OrderProcessor", "test", sw.ElapsedMilliseconds, null, "correctness checks passed")
        : Result.Fail("OrderProcessor", "test", sw.ElapsedMilliseconds, null, "customer totals were incorrect");
}

static Result RunBench(bool requireTarget)
{
    var customers = Fixture.Customers(900);
    var orders = Fixture.Orders(900, 24);
    var processor = new OrderProcessor();
    var targetMs = 130L;

    var sw = Stopwatch.StartNew();
    var summaries = processor.BuildSummaries(customers, orders);
    sw.Stop();

    var ok = summaries.Count == customers.Count && sw.ElapsedMilliseconds <= targetMs;
    if (!requireTarget)
    {
        ok = summaries.Count == customers.Count;
    }

    return ok
        ? Result.Pass("OrderProcessor", requireTarget ? "verify" : "bench", sw.ElapsedMilliseconds, targetMs, "order summaries completed")
        : Result.Fail("OrderProcessor", requireTarget ? "verify" : "bench", sw.ElapsedMilliseconds, targetMs, "too slow; remove nested scans and blocking HTTP simulation");
}

public sealed class OrderProcessor
{
    public List<CustomerSummary> BuildSummaries(IReadOnlyList<Customer> customers, IReadOnlyList<Order> orders)
    {
        var summaries = new List<CustomerSummary>();
        var ordersByCustomer = orders
            .GroupBy(order => order.CustomerId)
            .ToDictionary(group => group.Key, group => group.ToList());
        var taxRatesByRegion = customers
            .Select(customer => customer.Region)
            .Distinct()
            .ToDictionary(region => region, FetchTaxRate);

        foreach (var customer in customers)
        {
            decimal total = 0;

            if (ordersByCustomer.TryGetValue(customer.Id, out var customerOrders))
            {
                var taxRate = taxRatesByRegion[customer.Region];
                foreach (var order in customerOrders)
                {
                    total += order.Total;
                    total += order.Total * taxRate;
                }
            }

            summaries.Add(new CustomerSummary(customer.Id, customer.Name, total));
        }

        return summaries;
    }

    private static decimal FetchTaxRate(string region)
    {
        return region == "TX" ? 0.0825m : 0.06m;
    }
}

public sealed record Customer(int Id, string Name, string Region);
public sealed record Order(int Id, int CustomerId, decimal Total);
public sealed record CustomerSummary(int CustomerId, string CustomerName, decimal Total);

public static class Fixture
{
    public static List<Customer> Customers(int count) =>
        Enumerable.Range(1, count)
            .Select(i => new Customer(i, $"Customer {i:0000}", i % 3 == 0 ? "TX" : "OK"))
            .ToList();

    public static List<Order> Orders(int customerCount, int ordersPerCustomer) =>
        Enumerable.Range(1, customerCount * ordersPerCustomer)
            .Select(i => new Order(i, ((i - 1) % customerCount) + 1, 10 + (i % 17)))
            .ToList();
}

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
