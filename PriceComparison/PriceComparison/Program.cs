
using System.Diagnostics;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Unicode;

record Offer(string Shop, string Product, string Category, decimal Price, bool InStock);

record WishItem(string Product, decimal MaxPrice);

class Program
{
    static List<Offer> _offers = new();

    static readonly List<WishItem> _wishes = new()
    {
        new("Ноутбук Lenovo IdeaPad", 25000m),
        new("Смартфон Samsung Galaxy", 18000m),
        new("Навушники JBL", 3000m),
        new("Миша Logitech", 1500m),
        new("Монітор Samsung", 9000m)
    };

    static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true,
        Encoder = JavaScriptEncoder.Create(UnicodeRanges.All)
    };

    static async Task Main()
    {
        Console.InputEncoding = System.Text.Encoding.UTF8;
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        bool running = true;

        while (running)
        {
            Console.WriteLine("\n========== ПОРІВНЯННЯ ЦІН ==========");
            Console.WriteLine("0. Вихід");
            Console.WriteLine("1. Завантажити пропозиції (одночасно)");
            Console.WriteLine("2. Завантажити пропозиції (послідовно)");
            Console.WriteLine("3. Найдешевша пропозиція кожного товару");
            Console.WriteLine("4. Статистика за категоріями");
            Console.WriteLine("5. Пошук у ціновому діапазоні");
            Console.WriteLine("6. Список бажань");
            Console.WriteLine("7. Зберегти звіт у JSON");

            int choice = ReadInt("Ваш вибір: ", 0, 7);

            switch (choice)
            {
                case 0:
                    running = false;
                    Console.WriteLine("Програму завершено.");
                    break;

                case 1:
                    await LoadOffersAsync(true);
                    break;

                case 2:
                    await LoadOffersAsync(false);
                    break;

                case 3:
                    ShowCheapestOffers();
                    break;

                case 4:
                    ShowCategoryStatistics();
                    break;

                case 5:
                    SearchByPrice();
                    break;

                case 6:
                    ShowWishList();
                    break;

                case 7:
                    await SaveReportAsync();
                    break;
            }
        }
    }

    // Асинхронне джерело №1
    static async Task<List<Offer>> LoadTechnoMarketAsync()
    {
        await Task.Delay(1000);

        return new List<Offer>
        {
            new("ТехноМаркет", "Ноутбук Lenovo IdeaPad", "Ноутбуки", 24500m, true),
            new("ТехноМаркет", "Ноутбук ASUS VivoBook", "Ноутбуки", 27000m, true),
            new("ТехноМаркет", "Смартфон Samsung Galaxy", "Смартфони", 17500m, true),
            new("ТехноМаркет", "Смартфон iPhone 15", "Смартфони", 32000m, false),
            new("ТехноМаркет", "Навушники JBL", "Аксесуари", 2800m, true),
            new("ТехноМаркет", "Миша Logitech", "Аксесуари", 1200m, true),
            new("ТехноМаркет", "Клавіатура HyperX", "Аксесуари", 2500m, false),
            new("ТехноМаркет", "Монітор Samsung", "Аксесуари", 9500m, true)
        };
    }

    // Асинхронне джерело №2
    static async Task<List<Offer>> LoadDigitalPlusAsync()
    {
        await Task.Delay(1500);

        return new List<Offer>
        {
            new("ЦифраПлюс", "Ноутбук Lenovo IdeaPad", "Ноутбуки", 23900m, true),
            new("ЦифраПлюс", "Ноутбук ASUS VivoBook", "Ноутбуки", 26500m, true),
            new("ЦифраПлюс", "Смартфон Samsung Galaxy", "Смартфони", 18200m, true),
            new("ЦифраПлюс", "Смартфон iPhone 15", "Смартфони", 31500m, false),
            new("ЦифраПлюс", "Навушники JBL", "Аксесуари", 3100m, true),
            new("ЦифраПлюс", "Миша Logitech", "Аксесуари", 1350m, true),
            new("ЦифраПлюс", "Клавіатура HyperX", "Аксесуари", 2300m, false),
            new("ЦифраПлюс", "Монітор Samsung", "Аксесуари", 8900m, true)
        };
    }

    // Асинхронне джерело №3
    static async Task<List<Offer>> LoadElectroWorldAsync()
    {
        await Task.Delay(2000);

        return new List<Offer>
        {
            new("Електросвіт", "Ноутбук Lenovo IdeaPad", "Ноутбуки", 25100m, true),
            new("Електросвіт", "Ноутбук ASUS VivoBook", "Ноутбуки", 27500m, false),
            new("Електросвіт", "Смартфон Samsung Galaxy", "Смартфони", 16900m, true),
            new("Електросвіт", "Смартфон iPhone 15", "Смартфони", 33000m, false),
            new("Електросвіт", "Навушники JBL", "Аксесуари", 2950m, true),
            new("Електросвіт", "Миша Logitech", "Аксесуари", 1100m, true),
            new("Електросвіт", "Клавіатура HyperX", "Аксесуари", 2600m, false),
            new("Електросвіт", "Монітор Samsung", "Аксесуари", 9200m, true)
        };
    }

    // Одночасне або послідовне завантаження
    static async Task LoadOffersAsync(bool parallel)
    {
        Console.WriteLine("\nЗавантаження пропозицій...");
        var stopwatch = Stopwatch.StartNew();

        List<Offer>[] parts;

        if (parallel)
        {
            parts = await Task.WhenAll(
                LoadTechnoMarketAsync(),
                LoadDigitalPlusAsync(),
                LoadElectroWorldAsync()
            );
        }
        else
        {
            parts = new[]
            {
                await LoadTechnoMarketAsync(),
                await LoadDigitalPlusAsync(),
                await LoadElectroWorldAsync()
            };
        }

        stopwatch.Stop();

        _offers = parts.SelectMany(part => part).ToList();

        Console.WriteLine($"Завантажено пропозицій: {_offers.Count}");
        Console.WriteLine($"Час виконання: {stopwatch.ElapsedMilliseconds} мс");
    }

    // Найдешевша пропозиція кожного товару
    static void ShowCheapestOffers()
    {
        if (!HasData()) return;

        Console.WriteLine("\n=== НАЙДЕШЕВШІ ПРОПОЗИЦІЇ ===");

        var cheapest = _offers
            .GroupBy(o => o.Product)
            .Select(g => new
            {
                Product = g.Key,
                Cheapest = g.Where(o => o.InStock)
                            .MinBy(o => o.Price)
            })
            .OrderBy(x => x.Product);

        foreach (var item in cheapest)
        {
            if (item.Cheapest == null)
            {
                Console.WriteLine($"{item.Product}: немає в наявності");
            }
            else
            {
                Console.WriteLine(
                    $"{item.Product} — {item.Cheapest.Price} грн, магазин: {item.Cheapest.Shop}");
            }
        }
    }

    // Статистика за категоріями
    static void ShowCategoryStatistics()
    {
        if (!HasData()) return;

        Console.WriteLine("\n=== СТАТИСТИКА ЗА КАТЕГОРІЯМИ ===");

        var statistics = _offers
            .GroupBy(o => o.Category)
            .Select(g => new
            {
                Category = g.Key,
                Count = g.Count(),
                MinPrice = g.Min(o => o.Price),
                AveragePrice = g.Average(o => o.Price),
                MaxPrice = g.Max(o => o.Price)
            })
            .OrderBy(g => g.Category);

        foreach (var item in statistics)
        {
            Console.WriteLine($"\nКатегорія: {item.Category}");
            Console.WriteLine($"Кількість пропозицій: {item.Count}");
            Console.WriteLine($"Мінімальна ціна: {item.MinPrice:F2} грн");
            Console.WriteLine($"Середня ціна: {item.AveragePrice:F2} грн");
            Console.WriteLine($"Максимальна ціна: {item.MaxPrice:F2} грн");
        }
    }

    // Пошук у ціновому діапазоні
    static void SearchByPrice()
    {
        if (!HasData()) return;

        Console.WriteLine("\n=== ПОШУК ЗА ЦІНОЮ ===");

        decimal minPrice = ReadDecimal("Мінімальна ціна: ");
        decimal maxPrice = ReadDecimal("Максимальна ціна: ");

        if (minPrice > maxPrice)
        {
            Console.WriteLine("Помилка: мінімальна ціна не може бути більшою за максимальну.");
            return;
        }

        var found = _offers
            .Where(o => o.InStock &&
                        o.Price >= minPrice &&
                        o.Price <= maxPrice)
            .OrderBy(o => o.Price)
            .ThenBy(o => o.Shop)
            .Select(o => new
            {
                o.Product,
                o.Shop,
                o.Price
            })
            .ToList();

        if (!found.Any())
        {
            Console.WriteLine("Пропозицій у цьому діапазоні не знайдено.");
            return;
        }

        foreach (var item in found)
        {
            Console.WriteLine(
                $"{item.Product} — {item.Price:F2} грн ({item.Shop})");
        }
    }

    // Список бажань із використанням Join
    static void ShowWishList()
    {
        if (!HasData()) return;

        Console.WriteLine("\n=== СПИСОК БАЖАНЬ ===");

        var results =
            from wish in _wishes
            join offer in _offers
                on wish.Product equals offer.Product
            where offer.InStock && offer.Price <= wish.MaxPrice
            orderby wish.Product, offer.Price
            select new
            {
                wish.Product,
                wish.MaxPrice,
                offer.Shop,
                offer.Price
            };

        var resultList = results.ToList();

        foreach (var wish in _wishes)
        {
            Console.WriteLine($"\nТовар: {wish.Product}");
            Console.WriteLine($"Бажана ціна: до {wish.MaxPrice} грн");

            var matches = resultList
                .Where(r => r.Product == wish.Product)
                .ToList();

            if (!matches.Any())
            {
                Console.WriteLine("Відповідних пропозицій немає.");
            }
            else
            {
                foreach (var match in matches)
                {
                    Console.WriteLine(
                        $"{match.Shop}: {match.Price:F2} грн");
                }
            }
        }
    }

    // Асинхронне збереження звіту у JSON
    static async Task SaveReportAsync()
    {
        if (!HasData()) return;

        var report = _offers
            .GroupBy(o => o.Product)
            .Select(g =>
            {
                var cheapest = g
                    .Where(o => o.InStock)
                    .MinBy(o => o.Price);

                return new
                {
                    Product = g.Key,
                    CheapestPrice = cheapest?.Price,
                    Shop = cheapest?.Shop,
                    Status = cheapest == null
                        ? "Немає в наявності"
                        : "Є в наявності"
                };
            })
            .OrderBy(x => x.Product)
            .ToList();

        string json = JsonSerializer.Serialize(report, _jsonOptions);

        try
        {
            await File.WriteAllTextAsync("report.json", json);
            Console.WriteLine("\nЗвіт успішно збережено у файл report.json");
        }
        catch (IOException ex)
        {
            Console.WriteLine($"Не вдалося зберегти звіт: {ex.Message}");
        }
    }

    // Перевірка наявності завантажених даних
    static bool HasData()
    {
        if (_offers.Count > 0)
            return true;

        Console.WriteLine("\nСпочатку завантажте пропозиції (пункт 1 або 2).");
        return false;
    }

    // Зчитування цілого числа
    static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (int.TryParse(input, out int value) &&
                value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine($"Введіть ціле число від {min} до {max}.");
        }
    }

    // Зчитування десяткового числа
    static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();

            if (decimal.TryParse(input, out decimal value) && value >= 0)
            {
                return value;
            }

            Console.WriteLine("Введіть коректне невід'ємне число.");
        }
    }
}
