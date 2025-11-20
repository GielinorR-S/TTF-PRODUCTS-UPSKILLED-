// (c) Copyright Skillage I.T.
// (c) This file is Skillage I.T. software and is made available under license.
// (c) This software is developed by: Jayden C
// (c) Date: 20/10/2025    Time: 12.20pm
// (c) File Name: UnitTest1.cs    Version: 1-0

using Microsoft.VisualStudio.TestTools.UnitTesting;
using TTFProductApp;
using System.Collections.Generic;

namespace TTFProductTests
{
    /// <summary>
    /// Unit tests for TTF Product Application
    /// Tests product creation and price calculations
    /// </summary>
    [TestClass]
    public class ProductTests
    {
        /// <summary>
        /// Tests basic product creation with valid data
        /// Verifies all properties are set correctly
        /// </summary>
        [TestMethod]
        public void ProductCreation_Test()
        {
            // Arrange & Act
            var product = new Product
            {
                Id = 1,
                ProductName = "Test Product",
                Price = 10.99m
            };

            // Assert
            Assert.AreEqual(1, product.Id);
            Assert.AreEqual("Test Product", product.ProductName);
            Assert.AreEqual(10.99m, product.Price);
        }

        /// <summary>
        /// Tests average price calculation with sample products
        /// Verifies mathematical correctness of average calculation
        /// </summary>
        [TestMethod]
        public void CalculateAveragePrice_WithSampleProducts_ReturnsCorrectAverage()
        {
            // Arrange - Create test data
            var testProducts = new List<Product>
            {
                new Product { Id = 1, ProductName = "Test1", Price = 10.0m },
                new Product { Id = 2, ProductName = "Test2", Price = 20.0m },
                new Product { Id = 3, ProductName = "Test3", Price = 30.0m }
            };

            // Act - Use the public method from main project
            decimal average = Program.CalculateAveragePriceForTest(testProducts);

            // Assert
            Assert.AreEqual(20.0m, average);
        }

        /// <summary>
        /// Tests average calculation with empty product list
        /// Verifies edge case handling for zero products
        /// </summary>
        [TestMethod]
        public void CalculateAveragePrice_WithEmptyList_ReturnsZero()
        {
            // Arrange
            var emptyProducts = new List<Product>();

            // Act
            decimal average = Program.CalculateAveragePriceForTest(emptyProducts);

            // Assert
            Assert.AreEqual(0m, average);
        }

        /// <summary>
        /// Tests average calculation with null product list
        /// Verifies null reference handling
        /// </summary>
        [TestMethod]
        public void CalculateAveragePrice_WithNullList_ReturnsZero()
        {
            // Act & Assert
            decimal average = Program.CalculateAveragePriceForTest(null);
            Assert.AreEqual(0m, average);
        }

        /// <summary>
        /// Helper method to test the average calculation logic
        /// Used for internal test calculations
        /// </summary>
        /// <param name="productList">List of products to calculate average for</param>
        /// <returns>Average price as decimal</returns>
        private decimal CalculateAveragePriceForTest(List<Product> productList)
        {
            if (productList == null || productList.Count == 0)
                return 0;

            decimal total = 0;
            foreach (var product in productList)
            {
                total += product.Price;
            }
            return total / productList.Count;
        }
    }
}