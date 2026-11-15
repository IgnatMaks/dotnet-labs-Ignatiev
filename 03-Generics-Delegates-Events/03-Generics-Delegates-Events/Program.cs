
using System;
using System.Collections.Generic;
using System.Linq;

interface IPriced
{
    string Name { get; }
    decimal Price { get; }
}

class Product : IPriced
{
    public string Name { get; }
    public decimal Price { get; }

    public Product(string name, decimal price)
    {
        Name = name;
        Price = price;
    }

    public override string ToString()
    {
        return $"{Name} — {Price:F2} грн";
    }
}

class TotalChangedEventArgs : EventArgs
{
    public decimal OldTotal { get; }
    public decimal NewTotal { get; }

    public TotalChangedEventArgs(decimal oldTotal, decimal newTotal)
    {
        OldTotal = oldTotal;
        NewTotal = newTotal;
    }
}

class Cart<T> where T : IPriced
{
    private readonly List<T> _items = new List<T>();
    private Func<decimal, decimal>? _discount;

    public int Count => _items.Count;

    public event EventHandler<TotalChangedEventArgs>? TotalChanged;

    public void Add(T item)
    {
        decimal oldTotal = GetTotal();

        _items.Add(item);

        OnTotalChanged(oldTotal, GetTotal());
    }

    public bool Remove(string name)
    {
        T? item = _items.FirstOrDefault(
            x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

        if (item == null)
        {
            return false;
        }

        decimal oldTotal = GetTotal();

        _items.Remove(item);

        OnTotalChanged(oldTotal, GetTotal());

        return true;
    }

    public decimal GetTotal()
    {
        decimal total = 0;

        foreach (T item in _items)
        {
            total += item.Price;
        }

        return _discount?.Invoke(total) ?? total;
    }

    public void ForEach(Action<T> action)
    {
        foreach (T item in _items)
        {
            action(item);
        }
    }

    public List<T> FindAll(Predicate<T> condition)
    {
        return _items.FindAll(condition);
    }

    public void SetDiscount(Func<decimal, decimal>? discount)
    {
        decimal oldTotal = GetTotal();

        _discount = discount;

        OnTotalChanged(oldTotal, GetTotal());
    }

    protected virtual void OnTotalChanged(decimal oldTotal, decimal newTotal)
    {
        TotalChanged?.Invoke(
            this,
            new TotalChangedEventArgs(oldTotal, newTotal));
    }
}

class Program
{
    static void ShowTotalChanged(object? sender, TotalChangedEventArgs e)
    {
        Console.WriteLine(
            $"\nСума кошика змінилася: {e.OldTotal:F2} → {e.NewTotal:F2} грн");
    }

    static void ShowCart(Cart<Product> cart)
    {
        Console.WriteLine("\n=== ВАШ КОШИК ===");

        if (cart.Count == 0)
        {
            Console.WriteLine("Кошик порожній.");
            return;
        }

        List<Product> products = cart.FindAll(product => product.Price > 0);

        int number = 1;

        cart.ForEach(product =>
        {
            Console.WriteLine($"{number}. {product}");
            number++;
        });

        Console.WriteLine("--------------------------------");
        Console.WriteLine($"Кількість товарів: {cart.Count}");
        Console.WriteLine($"Загальна сума: {cart.GetTotal():F2} грн");
    }

    static void AddProduct(Cart<Product> cart)
    {
        Console.Write("\nВведіть назву товару: ");
        string name = Console.ReadLine()?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Назва товару не може бути порожньою.");
            return;
        }

        Console.Write("Введіть ціну товару: ");

        if (!decimal.TryParse(Console.ReadLine(), out decimal price) || price <= 0)
        {
            Console.WriteLine("Некоректна ціна. Введіть додатне число.");
            return;
        }

        cart.Add(new Product(name, price));

        Console.WriteLine("Товар успішно додано!");
    }

    static void RemoveProduct(Cart<Product> cart)
    {
        Console.Write("\nВведіть назву товару для видалення: ");
        string name = Console.ReadLine()?.Trim() ?? "";

        if (cart.Remove(name))
        {
            Console.WriteLine("Товар успішно видалено.");
        }
        else
        {
            Console.WriteLine("Товар не знайдено.");
        }
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        Cart<Product> cart = new Cart<Product>();

        // Початкові товари
        cart.Add(new Product("Навушники", 800m));
        cart.Add(new Product("Чохол", 300m));
        cart.Add(new Product("Зарядний пристрій", 450m));

        // Обробники події
        cart.TotalChanged += ShowTotalChanged;

        cart.TotalChanged += (sender, e) =>
        {
            if (e.NewTotal >= 1000m)
            {
                Console.WriteLine(
                    "Вітаємо! Вам доступна безкоштовна доставка.");
            }
            else
            {
                Console.WriteLine(
                    $"До безкоштовної доставки залишилося {1000m - e.NewTotal:F2} грн.");
            }
        };

        // Промокоди
        Dictionary<string, Func<decimal, decimal>> promotions =
            new Dictionary<string, Func<decimal, decimal>>()
            {
                ["SALE10"] = total => total * 0.9m,
                ["MINUS100"] = total => Math.Max(total - 100m, 0m),
                ["BIG20"] = total => total >= 2000m ? total * 0.8m : total
            };

        bool running = true;

        Console.WriteLine("=== ІНТЕРНЕТ-МАГАЗИН ===");

        while (running)
        {
            Console.WriteLine("\n========== МЕНЮ ==========");
            Console.WriteLine("1. Вийти з програми");
            Console.WriteLine("2. Додати товар");
            Console.WriteLine("3. Видалити товар");
            Console.WriteLine("4. Переглянути кошик");
            Console.WriteLine("5. Застосувати промокод");
            Console.WriteLine("6. Скасувати знижку");
            Console.WriteLine("==========================");

            Console.Write("Оберіть дію: ");
            string choice = Console.ReadLine()?.Trim() ?? "";

            switch (choice)
            {
                case "1":
                    running = false;
                    Console.WriteLine("Дякуємо за використання програми!");
                    break;

                case "2":
                    AddProduct(cart);
                    break;

                case "3":
                    RemoveProduct(cart);
                    break;

                case "4":
                    ShowCart(cart);
                    break;

                case "5":
                    Console.WriteLine("\nДоступні промокоди:");
                    Console.WriteLine("SALE10 — знижка 10%");
                    Console.WriteLine("MINUS100 — знижка 100 грн");
                    Console.WriteLine("BIG20 — знижка 20% при сумі від 2000 грн");

                    Console.Write("\nВведіть промокод: ");
                    string code = Console.ReadLine()?.Trim().ToUpper() ?? "";

                    if (promotions.TryGetValue(code, out var discount))
                    {
                        cart.SetDiscount(discount);
                        Console.WriteLine("Промокод успішно застосовано!");
                        Console.WriteLine(
                            $"Сума до оплати: {cart.GetTotal():F2} грн");
                    }
                    else
                    {
                        Console.WriteLine("Такого промокоду не існує.");
                    }
                    break;

                case "6":
                    cart.SetDiscount(null);
                    Console.WriteLine("Знижку скасовано.");
                    Console.WriteLine(
                        $"Сума без знижки: {cart.GetTotal():F2} грн");
                    break;

                default:
                    Console.WriteLine("Невірний пункт меню. Спробуйте ще раз.");
                    break;
            }
        }
    }
}
