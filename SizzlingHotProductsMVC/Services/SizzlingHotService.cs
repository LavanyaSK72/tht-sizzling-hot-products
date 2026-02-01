using System.Text.Json;
using System.Text.Json.Serialization;
using SizzlingHotProductsMVC.Models;

public class SizzlingHotService
{
    private readonly Dictionary<string, string> _productLookup;
    private readonly List<Order> _orders;

    public SizzlingHotService()
    {
        // Configuring JSON options with custom date converter
        var options = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
        };
        options.Converters.Add(new DateTimeConverterUsingFormat("dd/MM/yyyy"));

        // Load orders
        var ordersJson = File.ReadAllText("Input/orders.json");
        _orders = JsonSerializer.Deserialize<List<Order>>(ordersJson, options) ?? new List<Order>();

        // Load products
        var productsJson = File.ReadAllText("Input/products.json");
        var products = JsonSerializer.Deserialize<List<Product>>(productsJson, options) ?? new List<Product>();
        _productLookup = products.ToDictionary(p => p.Id!, p => p.Name!);
    }

    public Dictionary<string, string> GetResults()
    {
        var sales = BuildProductSales();

        var result = new Dictionary<string, string>();

        // Daily results
        foreach (var date in sales.Select(s => s.Date).Distinct().OrderBy(d => d))
        {
            var dailySales = sales.Where(s => s.Date == date);
            var topProduct = GetTopProduct(dailySales);
            result[date.ToString("dd/MM/yyyy")] = _productLookup.ContainsKey(topProduct) ? _productLookup[topProduct] : "No sales";
        }

        // 3-day aggregation (19/07/2021 - 21/07/2021)
        var periodTop = GetTopProduct(sales);
        result["19/07/2021 - 21/07/2021"] = _productLookup.ContainsKey(periodTop) ? _productLookup[periodTop] : "No sales";

        return result;
    }

    private List<ProductSale> BuildProductSales()
    {
        var completedOrders = _orders.Where(o => o.Status?.ToLower() == "completed").ToList();
        var cancelledOrders = _orders.Where(o => o.Status?.ToLower() == "cancelled").ToList();

        var sales = new List<ProductSale>();

        // Completed orders
        foreach (var order in completedOrders)
        {
            if (order.Entries == null) continue;

            foreach (var productId in order.Entries.Select(e => e.Id!).Distinct())
            {
                sales.Add(new ProductSale(order.Date, order.CustomerId!, productId, +1));
            }
        }

        // Cancelled orders
        foreach (var cancel in cancelledOrders)
        {
            var original = completedOrders.FirstOrDefault(o => o.OrderId == cancel.OrderId);
            if (original?.Entries == null) continue;

            foreach (var productId in original.Entries.Select(e => e.Id!).Distinct())
            {
                sales.Add(new ProductSale(original.Date, original.CustomerId!, productId, -1));
            }
        }

        // One sale per customer per product per day, summing Delta to handle cancellations
        var groupedSales = sales
            .GroupBy(s => new { s.Date, s.CustomerId, s.ProductId })
            .Select(g => new ProductSale(
                g.Key.Date,
                g.Key.CustomerId,
                g.Key.ProductId,
                g.Sum(x => x.Delta)
            ))
            .Where(s => s.Delta > 0) // only to count positive sales
            .ToList();

        return groupedSales;
    }

    private string GetTopProduct(IEnumerable<ProductSale> sales)
    {
        if (!sales.Any()) return "No sales";

        var top = sales
            .GroupBy(s => s.ProductId)
            .Select(g => new
            {
                ProductId = g.Key,
                Total = g.Sum(x => x.Delta)
            })
            .OrderByDescending(x => x.Total)
            .ThenBy(x => _productLookup.ContainsKey(x.ProductId) ? _productLookup[x.ProductId] : "")
            .FirstOrDefault();

        return top?.ProductId ?? "No sales";
    }
}

// Custom DateTime converter
public class DateTimeConverterUsingFormat : JsonConverter<DateTime>
{
    private readonly string _format;
    public DateTimeConverterUsingFormat(string format) => _format = format;

    public override DateTime Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var str = reader.GetString();
        return DateTime.ParseExact(str!, _format, null);
    }

    public override void Write(Utf8JsonWriter writer, DateTime value, JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString(_format));
    }
}