using System;
using System.Collections.Generic;
using System.Linq;

#pragma warning disable CA1854 // prefer TryGetValue patterns shown below

public record User(int Id, string Name, string Email);
public record Order(int Id, int CustomerId, int ProductId, decimal Amount, DateOnly Date);
public record Product(int Id, string Name);
public record MonthStat(decimal Total, int Count);

public static class Program
{
    public static void Main()
    {
        // Seed in-memory data
        var users = new List<User>
        {
            new(1, "Nika", "nika@example.com"),
            new(2, "Dato", "dato@example.com"),
            new(3, "Ana",  "ana@example.com")
        };

        var products = new List<Product>
        {
            new(10, "SSD 1TB"),
            new(11, "RAM 32GB"),
            new(12, "CPU 5900X")
        };

        var orders = new List<Order>
        {
            new(100, 1, 10, 120.50m, new DateOnly(2025,  9,  1)),
            new(101, 1, 11,  80.00m, new DateOnly(2025,  9,  5)),
            new(102, 2, 12, 420.00m, new DateOnly(2025,  8, 28)),
            new(103, 2, 10, 115.00m, new DateOnly(2025,  9, 14)),
            new(104, 3, 11,  79.99m, new DateOnly(2025,  9, 17)),
        };

        // 1) სწრაფი ინდექსი ID → User (ToDictionary on IEnumerable)
        var usersById = users.ToDictionary(x => x.Id, x => x);
        Console.WriteLine("1) usersById[1].Name = " + usersById[1].Name);

        // უსაფრთხო წვდომა TryGetValue-ით
        if (usersById.TryGetValue(4, out var missingUser))
            Console.WriteLine(missingUser.Name);
        else
            Console.WriteLine("1) User with Id=4 არ არსებობს");

        // 2) ProductId → Name რუკა (სწრაფი ლოკალური “join”ებისთვის)
        var productNameById = products.ToDictionary(p => p.Id, p => p.Name);
        var view = orders.Select(o =>
        {
            var name = productNameById.TryGetValue(o.ProductId, out var n) ? n : "N/A";
            return new { o.Id, Product = name, o.Amount };
        }).ToList();

        Console.WriteLine("2) Order views:");
        foreach (var v in view)
            Console.WriteLine($"   Order {v.Id}: {v.Product} - {v.Amount}");

        // 3) CustomerId → Aggregate (Sum/Count) ინ-მემორი GroupBy → Dictionary
        var totalsByCustomer = orders
            .GroupBy(o => o.CustomerId)
            .ToDictionary(
                g => g.Key,
                g => new
                {
                    Total = g.Sum(x => x.Amount),
                    Count = g.Count()
                });

        Console.WriteLine("3) totalsByCustomer:");
        foreach (var kv in totalsByCustomer)
            Console.WriteLine($"   Customer {kv.Key}: Total={kv.Value.Total}, Count={kv.Value.Count}");

        // 4) კომპოზიტური key (CustomerId, Year, Month) → MonthStat
        var monthly = orders
            .GroupBy(o => (o.CustomerId, Year: o.Date.Year, Month: o.Date.Month))
            .ToDictionary(
                g => g.Key,
                g => new MonthStat(
                    Total: g.Sum(x => x.Amount),
                    Count: g.Count()));

        var key = (CustomerId: 1, Year: 2025, Month: 9);
        if (monthly.TryGetValue(key, out var stat))
            Console.WriteLine($"4) Monthly[{key}] = Total={stat.Total}, Count={stat.Count}");

        // 5) კონფიგურაციები/ფლაგები (string → string/bool) + default წესები
        var settings = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["FeatureX"] = "on",
            ["Theme"] = "dark"
        };

        var featureOn = settings.TryGetValue("FeatureX", out var fx) && string.Equals(fx, "on", StringComparison.OrdinalIgnoreCase);
        var theme = settings.TryGetValue("Theme", out var t) ? t : "light";
        var missing = settings.TryGetValue("MissingKey", out var _);

        Console.WriteLine($"5) FeatureX={featureOn}, Theme={theme}, MissingKeyFound={missing}");

        // ბონუსი: Dictionary დედუპლიკაციისთვის “ბოლოს მომგებიანი” წესით
        var priceUpdates = new[]
        {
            new { ProductId = 10, Price = 110m, At = new DateTime(2025, 9, 1, 10, 0, 0) },
            new { ProductId = 10, Price = 115m, At = new DateTime(2025, 9, 1, 18, 0, 0) }, // ბოლო მოიგებს
            new { ProductId = 11, Price =  75m, At = new DateTime(2025, 9, 1,  9, 0, 0) },
            new { ProductId = 11, Price =  79m, At = new DateTime(2025, 9, 2, 12, 0, 0) }  // ბოლო მოიგებს
        };

        var latestPriceByProduct = priceUpdates
            .OrderBy(x => x.At) // მოაწესრიგე ქრონოლოგიურად
            .ToDictionary(x => x.ProductId, x => x.Price); // თითო key-ზე ბოლო ჩაიწერება

        Console.WriteLine("ბონუს) latestPriceByProduct:");
        foreach (var kv in latestPriceByProduct)
            Console.WriteLine($"   Product {kv.Key}: {kv.Value}");
    }
}
