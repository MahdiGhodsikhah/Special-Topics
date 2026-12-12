using System;
using System.Collections.Generic;

namespace StoreManagementSystem
{
    // Product class for managing products
    class Product
    {
        private int code;
        private int id;
        private decimal price;
        private int stock;

        // Property for Name with Auto Property
        public string Name { get; set; }

        // Property for Category with Auto Property
        public string Category { get; set; }

        // Property for Code
        public int Code
        {
            get { return code; }
            set { code = value; }
        }

        // Read-only Property for Id
        public int Id
        {
            get { return id; }
        }

        // Property for Price with validation
        public decimal Price
        {
            get { return price; }
            set
            {
                if (value < 0)
                {
                    Console.WriteLine("Error: Price cannot be negative!");
                    price = 0;
                }
                else
                {
                    price = value;
                }
            }
        }

        // Property for Stock with private set
        public int Stock
        {
            get { return stock; }
            private set
            {
                if (value < 0)
                {
                    Console.WriteLine("Error: Stock cannot be negative!");
                    stock = 0;
                }
                else
                {
                    stock = value;
                }
            }
        }

        // Static field for counting created products
        public static int CreatedCount { get; private set; }

        // Constructor without parameters
        public Product()
        {
            this.id = ++CreatedCount;
            this.Name = "Unknown";
            this.Category = "General";
            this.Price = 0;
            this.Stock = 0;
        }

        // Parameterized constructor
        public Product(int id, string name, string category, decimal price, int stock) : this()
        {
            this.id = id;
            CreatedCount = Math.Max(CreatedCount, id);
            this.Name = name;
            this.Category = category;
            this.Price = price;
            this.Stock = stock;
        }

        // Method to display product information
        public void ShowInfo()
        {
            Console.WriteLine("\n========== Product Information ==========");
            Console.WriteLine("ID: {0}", Id);
            Console.WriteLine("Name: {0}", Name);
            Console.WriteLine("Category: {0}", Category);
            Console.WriteLine("Price: ${0:N0}", Price);
            Console.WriteLine("Stock: {0}", Stock);
            Console.WriteLine("=========================================");
        }

        // Method to increase stock
        public void IncreaseStock(int amount)
        {
            if (amount > 0)
            {
                Stock += amount;
                Console.WriteLine("{0} units added to {1} stock. New stock: {2}", amount, Name, Stock);
            }
            else
            {
                Console.WriteLine("Error: Amount must be positive!");
            }
        }

        // Method to decrease stock
        public void DecreaseStock(int amount)
        {
            if (amount > 0 && amount <= Stock)
            {
                Stock -= amount;
                Console.WriteLine("{0} units removed from {1} stock. New stock: {2}", amount, Name, Stock);
            }
            else if (amount > Stock)
            {
                Console.WriteLine("Error: Insufficient stock!");
            }
            else
            {
                Console.WriteLine("Error: Amount must be positive!");
            }
        }

        // Sell method without discount
        public bool Sell(int count)
        {
            if (count <= 0)
            {
                Console.WriteLine("Error: Count must be positive!");
                return false;
            }

            if (count > Stock)
            {
                Console.WriteLine("Error: Insufficient stock! Current stock: {0}", Stock);
                return false;
            }

            Stock -= count;
            decimal totalPrice = count * Price;
            Console.WriteLine("Sale successful: {0} units of {1} for ${2:N0}", count, Name, totalPrice);
            Console.WriteLine("Remaining stock: {0}", Stock);
            return true;
        }

        // Sell method with discount (Method Overloading)
        public bool Sell(int count, decimal discountPercent)
        {
            if (discountPercent < 0 || discountPercent > 100)
            {
                Console.WriteLine("Error: Discount percentage must be between 0 and 100!");
                return false;
            }

            if (count <= 0)
            {
                Console.WriteLine("Error: Count must be positive!");
                return false;
            }

            if (count > Stock)
            {
                Console.WriteLine("Error: Insufficient stock! Current stock: {0}", Stock);
                return false;
            }

            Stock -= count;
            decimal totalPrice = count * Price;
            decimal discount = totalPrice * (discountPercent / 100);
            decimal finalPrice = totalPrice - discount;

            Console.WriteLine("Sale successful with discount:");
            Console.WriteLine("  Quantity: {0} units of {1}", count, Name);
            Console.WriteLine("  Original price: ${0:N0}", totalPrice);
            Console.WriteLine("  Discount ({0}%): ${1:N0}", discountPercent, discount);
            Console.WriteLine("  Final price: ${0:N0}", finalPrice);
            Console.WriteLine("  Remaining stock: {0}", Stock);
            return true;
        }

        // Method to calculate total stock value
        public decimal CalculateTotalPrice()
        {
            return Stock * Price;
        }
    }

    // StoreManager class for managing the store
    class StoreManager
    {
        private List<Product> products = new List<Product>();

        // Add a product
        public void AddProduct(Product product)
        {
            // Check for duplicate ID
            foreach (Product p in products)
            {
                if (p.Id == product.Id)
                {
                    Console.WriteLine("Error: A product with this ID already exists!");
                    return;
                }
            }

            products.Add(product);
            Console.WriteLine("Product {0} added successfully.", product.Name);
        }

        // Add multiple products
        public void AddProducts(List<Product> newProducts)
        {
            foreach (Product product in newProducts)
            {
                AddProduct(product);
            }
        }

        // Show all products
        public void ShowAllProducts()
        {
            if (products.Count == 0)
            {
                Console.WriteLine("No products available in the store!");
                return;
            }

            Console.WriteLine("\n╔══════════════════════════════════════════════════════════════╗");
            Console.WriteLine("║                    All Products List                         ║");
            Console.WriteLine("╠═════╦═══════════════╦═══════════════╦═══════════╦══════════╣");
            Console.WriteLine("║ ID  ║     Name      ║   Category    ║   Price   ║  Stock   ║");
            Console.WriteLine("╠═════╬═══════════════╬═══════════════╬═══════════╬══════════╣");

            foreach (Product product in products)
            {
                Console.WriteLine("║ {0,-3} ║ {1,-13} ║ {2,-13} ║ {3,9:N0} ║ {4,8} ║",
                    product.Id, product.Name, product.Category, product.Price, product.Stock);
            }

            Console.WriteLine("╚═════╩═══════════════╩═══════════════╩═══════════╩══════════╝");
        }

        // Find product by ID
        public Product? GetProductById(int id)
        {
            foreach (Product product in products)
            {
                if (product.Id == id)
                {
                    return product;
                }
            }
            return null;
        }

        // Update product information
        public void UpdateProduct(int id, string newName, string newCategory, decimal newPrice)
        {
            Product product = GetProductById(id);
            if (product == null)
            {
                Console.WriteLine("Product with ID {0} not found!", id);
                return;
            }

            product.Name = newName;
            product.Category = newCategory;
            product.Price = newPrice;
            Console.WriteLine("Product information updated successfully.");
        }

        // Delete product
        public void DeleteProduct(int id)
        {
            Product product = GetProductById(id);
            if (product == null)
            {
                Console.WriteLine("Product with ID {0} not found!", id);
                return;
            }

            products.Remove(product);
            Console.WriteLine("Product {0} deleted successfully.", product.Name);
        }

        // Show products more expensive than specified amount
        public void GetExpensiveProducts(decimal minPrice)
        {
            Console.WriteLine("\nProducts more expensive than ${0:N0}:", minPrice);
            bool found = false;

            foreach (Product product in products)
            {
                if (product.Price > minPrice)
                {
                    Console.WriteLine("  - {0}: ${1:N0}", product.Name, product.Price);
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("  No products found!");
            }
        }

        // Show out of stock products
        public void GetOutOfStockProducts()
        {
            Console.WriteLine("\nOut of stock products:");
            bool found = false;

            foreach (Product product in products)
            {
                if (product.Stock == 0)
                {
                    Console.WriteLine("  - {0} (Category: {1})", product.Name, product.Category);
                    found = true;
                }
            }

            if (!found)
            {
                Console.WriteLine("  All products are in stock!");
            }
        }

        // Calculate total store value
        public decimal CalculateStoreValue()
        {
            decimal total = 0;
            foreach (Product product in products)
            {
                total += product.CalculateTotalPrice();
            }
            return total;
        }

        // Clear all products
        public void ClearProducts()
        {
            products.Clear();
            Console.WriteLine("All products have been deleted.");
        }

        // Get product count
        public int GetProductCount()
        {
            return products.Count;
        }
    }
}
