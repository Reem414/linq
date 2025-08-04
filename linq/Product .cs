using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using linq;

namespace linq
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        
    }
}


public static class ProductDataGenerator
{
    public static IEnumerable<Product> GetProducts()
    {
        return new List<Product>
        {
            new Product { Id = 1, Name = "Laptop", Price = 1500m },
            new Product { Id = 2, Name = "Smartphone", Price = 800m},
            new Product { Id = 3, Name = "Tablet", Price = 400m },
            new Product { Id = 4, Name = "Monitor", Price = 300m},
            new Product { Id = 5, Name = "Keyboard", Price = 50m },
            new Product { Id = 6, Name = "Phonecase", Price = 60m },
            new Product { Id = 7, Name = "Mouse", Price = 30m },
            new Product { Id = 8, Name = "Glass", Price = 30m},
            new Product { Id = 9, Name = "Wire", Price = 50m },
            new Product { Id = 10, Name = "iPad", Price = 50m}
        };
    }
    public static void Printproduct(IEnumerable<Product> products)
    {
        Console.WriteLine("┌─────┬────────────┬───────────");
        Console.WriteLine("│ ID  │  Name      │ Price     ");
        Console.WriteLine("├─────┼────────────┼───────────");

        foreach (var pro in products)
        {
            Console.WriteLine($"│ {pro.Id,-3} │ {pro.Name,-10} │ {pro.Price,-10}  │");
        }

        Console.WriteLine("└─────┴────────────┴────────────┴──────────────────────┴─────┴─────────────────────┘");
        Console.WriteLine($"\nTotal Product : {products.Count()}");
    }
}

