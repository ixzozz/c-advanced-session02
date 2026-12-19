using System;
using System.Collections.Generic;

namespace ShopMaster
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Product> catalog = new()
            {
                new Product { Id = 1, Name = "Laptop", Category = "Electronics", Price = 1200, Stock = 10 },
                new Product { Id = 2, Name = "Phone", Category = "Electronics", Price = 800, Stock = 25 },
                new Product { Id = 3, Name = "T-Shirt", Category = "Clothing", Price = 30, Stock = 100 },
                new Product { Id = 4, Name = "Jeans", Category = "Clothing", Price = 60, Stock = 50 },
                new Product { Id = 5, Name = "Chocolate", Category = "Food", Price = 5, Stock = 200 },
                new Product { Id = 6, Name = "Coffee Beans", Category = "Food", Price = 15, Stock = 80 },
                new Product { Id = 7, Name = "C# Book", Category = "Books", Price = 45, Stock = 30 },
                new Product { Id = 8, Name = "Novel", Category = "Books", Price = 20, Stock = 60 },
                new Product { Id = 9, Name = "Headphones", Category = "Electronics", Price = 150, Stock = 40 },
                new Product { Id = 10, Name = "Jacket", Category = "Clothing", Price = 120, Stock = 15 }
            };

            Console.WriteLine("--- Electronics ---");
            var electronics = SearchProducts(catalog, p => p.Category == "Electronics");
            foreach (var p in electronics)
                Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");

            Console.WriteLine();
            Console.WriteLine("--- Under $50 ---");
            var under50 = SearchProducts(catalog, p => p.Price < 50);
            foreach (var p in under50)
                Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");

            Console.WriteLine();
            Console.WriteLine("--- In Stock ---");
            var inStock = SearchProducts(catalog, p => p.Stock > 0);
            foreach (var p in inStock)
                Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");

            Console.WriteLine();
            Console.WriteLine("--- Clothing Under $100 ---");
            var clothingUnder100 = SearchProducts(catalog, p => p.Category == "Clothing" && p.Price < 100);
            foreach (var p in clothingUnder100)
                Console.WriteLine($"{p.Name} - ${p.Price} (Stock: {p.Stock})");

            
            Console.WriteLine();
            Console.WriteLine("--- Short Report ---");
            PrintReport(catalog, p => Console.WriteLine($"{p.Name} - ${p.Price}"));

            Console.WriteLine();
            Console.WriteLine("--- Detailed Report ---");
            PrintReport(catalog, p => Console.WriteLine($"[{p.Category}] {p.Name} | Price: ${p.Price} | Stock: {p.Stock}"));

            Console.WriteLine();
            Console.WriteLine("--- Summary List ---");
            var summaries = TransformProducts(catalog, p => $"{p.Name} (${p.Price})");
            foreach (var item in summaries)
                Console.WriteLine(item);

            Console.WriteLine();
            Console.WriteLine("--- Price Labels ---");
            var priceLabels = TransformProducts(catalog, p => p.Price > 100 ? "Expensive!" : "Affordable");
            for (int i = 0; i < catalog.Count; i++)
                Console.WriteLine($"{catalog[i].Name}: {priceLabels[i]}");

            Console.WriteLine();
            Console.WriteLine("--- Low-Stock Alert ---");
            var lowStock = FilterProducts(catalog, p => p.Stock < 20);
            foreach (var p in lowStock)
                Console.WriteLine($"[LOW STOCK] {p.Name}: only {p.Stock} left!");
        }

       
        static List<Product> SearchProducts(List<Product> products, Func<Product, bool> filter)
        {
            List<Product> result = new();
            foreach (var product in products)
            {
                if (filter(product))
                {
                    result.Add(product);
                }
            }
            return result;
        }

        
        static void PrintReport(List<Product> products, Action<Product> printAction)
        {
            foreach (var product in products)
            {
                printAction(product);
            }
        }

        static List<TResult> TransformProducts<TResult>(List<Product> products, Func<Product, TResult> transformer)
        {
            List<TResult> results = new();
            foreach (var product in products)
            {
                results.Add(transformer(product));
            }
            return results;
        }

        
        static List<Product> FilterProducts(List<Product> products, Predicate<Product> condition)
        {
            List<Product> result = new();
            foreach (var product in products)
            {
                if (condition(product))
                {
                    result.Add(product);
                }
            }
            return result;
        }
    }
}
