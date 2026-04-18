using ConsoleApp3.Database;
using Microsoft.EntityFrameworkCore;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

using (var db = new ShopDB())
{
    // Task 1
    Console.WriteLine("1. All products and their categories:");
    var products = db.Products.Include(p => p.Category).ToList();
    foreach (var p in products)
    {
        Console.WriteLine($"{p.Name} (Category: {p.Category.Name})");
    }

    // Task 2
    Console.WriteLine();
    Console.WriteLine("2. Orders and their item counts:");
    var ordersWithItems = db.Orders.Include(o => o.OrderItems).ToList();

    foreach (var o in ordersWithItems)
    {
        Console.WriteLine($"- Order No.{o.Id} from {o.CustomerName}: {o.OrderItems.Count} items");
    }

    // Task 3
    Console.WriteLine();
    Console.WriteLine("3. Detailed order composition:");
    var detailedOrders = db.Orders.Include(o => o.OrderItems).ThenInclude(oi => oi.Product).ToList();

    foreach (var o in detailedOrders)
    {
        Console.WriteLine($"Order No.{o.Id}:");
        foreach (var item in o.OrderItems)
        {
            Console.WriteLine($"- {item.Product.Name} - {item.Quantity} pieces");
        }
    }

    // Task 4
    Console.WriteLine();
    Console.WriteLine("4. Category statistics:");
    var categories = db.Categories.Include(c => c.Products).ToList();

    foreach (var c in categories)
    {
        Console.WriteLine($"{c.Name}: {c.Products.Count} products");
    }

    // Task 5
    Console.WriteLine();
    Console.WriteLine("5. Full information for order 1:");
    var oneOrder = db.Orders.Include(o => o.OrderItems).ThenInclude(oi => oi.Product).ThenInclude(p => p.Category).FirstOrDefault(o => o.Id == 1);

    if (oneOrder != null)
    {
        Console.WriteLine($"Customer: {oneOrder.CustomerName}");
        foreach (var item in oneOrder.OrderItems)
        {
            Console.WriteLine($"Product: {item.Product.Name} (Category: {item.Product.Category.Name})");
        }
    }

    // Task 6
    Console.WriteLine();
    Console.WriteLine("6. Orders with total > 1000:");
    var bigOrders = db.Orders.Where(o => o.OrderItems.Sum(oi => oi.Quantity * oi.Product.Price) > 1000).ToList();

    foreach (var o in bigOrders)
    {
        var total = o.OrderItems.Sum(oi => oi.Quantity * oi.Product.Price);
        Console.WriteLine($"- Order No.{o.Id} ({o.CustomerName}): {total}");
    }
}

// Eager Loading and Lazy Loading
Console.WriteLine();
using (var db = new ShopDB())
{
    Console.WriteLine("Eager Loading");

    var products = db.Products.Include(p => p.Category).ToList();

    foreach (var p in products)
    {
        Console.WriteLine($"Товар: {p.Name} | Категорія: {p.Category.Name}");
    }
}

using (var db = new ShopDB())
{
    Console.WriteLine("Lazy Loading");

    var products = db.Products.ToList();

    foreach (var p in products)
    {
        var category = db.Categories.FirstOrDefault(c => c.Id == p.CategoryId);

        Console.WriteLine($"Товар: {p.Name} | Категорія: {category?.Name ?? "Немає"}");
    }
}

// Підхід eager loading краще тому що він спочатку завантажує всі дані для одного запиту, тоді як lazy loading спочатку витягує все з таблиці, і лише тоді робить запити що набагато повільніше і гірше для програми.