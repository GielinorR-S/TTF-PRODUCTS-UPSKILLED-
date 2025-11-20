// (c) Copyright Skillage I.T.
// (c) This file is Skillage I.T. software and is made available under license.
// (c) This software is developed by: Jayden C
// (c) Date: 20/10/2025    Time: 12.20pm
// (c) File Name: Program.cs    Version: 1-0

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace TTFProductApp
{
    /// <summary>
    /// Represents a product from TTF inventory
    /// </summary>
    public class Product
    {
        /// <summary>
        /// Unique identifier for the product
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Name of the product
        /// </summary>
        public string ProductName { get; set; }

        /// <summary>
        /// Price of the product in decimal format
        /// </summary>
        public decimal Price { get; set; }
    }

    /// <summary>
    /// Main program class for TTF product management system
    /// Handles loading, displaying, and calculating product data
    /// </summary>
    public class Program
    {
        private static List<Product> products = new List<Product>();
        private static string filePath = "TTFproducts.csv";

        /// <summary>
        /// Main entry point of the application
        /// Initializes the product system and displays results
        /// </summary>
        /// <param name="args">Command line arguments</param>
        public static void Main(string[] args)
        {
            LoadProducts();
            DisplayProducts();

            // Test calculations
            decimal averagePrice = CalculateAveragePrice();
            Console.WriteLine($"Average Price: ${averagePrice:F2}");

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }

        /// <summary>
        /// Loads products from CSV file into memory
        /// Reads the file and parses product data
        /// </summary>
        public static void LoadProducts()
        {
            try
            {
                var lines = File.ReadAllLines(filePath);

                // Skip header row
                for (int i = 1; i < lines.Length; i++)
                {
                    var values = lines[i].Split(',');

                    if (values.Length == 3)
                    {
                        var product = new Product
                        {
                            Id = int.Parse(values[0]),
                            ProductName = values[1],
                            Price = decimal.Parse(values[2])
                        };
                        products.Add(product);
                    }
                }
                Console.WriteLine($"Loaded {products.Count} products successfully.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading products: {ex.Message}");
            }
        }

        /// <summary>
        /// Displays all products in the console
        /// Formats output for easy reading
        /// </summary>
        public static void DisplayProducts()
        {
            Console.WriteLine("\n=== TTF Products ===");
            Console.WriteLine("ID\tName\t\t\tPrice");
            Console.WriteLine("--\t----\t\t\t-----");

            foreach (var product in products)
            {
                Console.WriteLine($"{product.Id}\t{product.ProductName}\t\t${product.Price:F2}");
            }
        }

        /// <summary>
        /// Calculates the average price of all products
        /// </summary>
        /// <returns>Average price as decimal value</returns>
        public static decimal CalculateAveragePrice()
        {
            if (products.Count == 0) return 0;

            decimal total = 0;
            foreach (var product in products)
            {
                total += product.Price;
            }
            return total / products.Count;
        }

        /// <summary>
        /// Calculates average price for testing purposes (public version)
        /// </summary>
        /// <param name="productList">List of products to calculate average for</param>
        /// <returns>Average price as decimal</returns>
        public static decimal CalculateAveragePriceForTest(List<Product> productList)
        {
            if (productList == null || productList.Count == 0) return 0;

            decimal total = 0;
            foreach (var product in productList)
            {
                total += product.Price;
            }
            return total / productList.Count;
        }
    }
}