using BankManagementSystem;
using StoreManagementSystem;
using StudentManagementSystem;

internal class Program
{
    private static void Main(string[] args)
    {
        // Set encoding for proper display
        try
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.Clear();
        }
        catch { }
        
        Console.WriteLine("╔════════════════════════════════════════════════════════╗");
        Console.WriteLine("║              OOP Exercise - Main Menu                  ║");
        Console.WriteLine("╠════════════════════════════════════════════════════════╣");
        Console.WriteLine("║  1. Bank Management System                             ║");
        Console.WriteLine("║  2. Store Management System                            ║");
        Console.WriteLine("║  3. Student Management System                          ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════╝");
        Console.Write("\nEnter your choice (1-3): ");
        
        int.TryParse(Console.ReadLine(), out int choise);
        
        try { Console.Clear(); } catch { }
        
        if (choise == 1)
        {
            programm1();
        }
        else if (choise == 2)
        {
            programm2();
        }
        else if (choise == 3)
        {
            programm3();
        }
        else
        {
            Console.WriteLine("Invalid choice! Please run the program again.");
            Console.ReadKey();
        }
    }
    public static void programm1()
    {
        // Set encoding for proper display
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        
        Console.WriteLine("╔════════════════════════════════════════════════════════╗");
        Console.WriteLine("║      Bank Management System - OOP Exercise 3           ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");

        // Create bank manager
        BankManager bank = new BankManager();

        // Create current accounts
        Console.WriteLine("\n=== Creating Current Accounts ===");
        CurrentAccount current1 = new CurrentAccount("Ali Ahmadi", 5000000, 2000000);
        CurrentAccount current2 = new CurrentAccount("Zahra Mohammadi", 3000000, 1000000);

        bank.AddAccount(current1);
        bank.AddAccount(current2);

        // Create savings accounts
        Console.WriteLine("\n=== Creating Savings Accounts ===");
        SavingsAccount savings1 = new SavingsAccount("Mohammad Rezaei", 10000000, 15, 3);
        SavingsAccount savings2 = new SavingsAccount("Fatemeh Karimi", 20000000, 18, 5);

        bank.AddAccount(savings1);
        bank.AddAccount(savings2);

        // Show all accounts
        bank.ShowAllAccounts();

        // Deposit and withdrawal in current account
        Console.WriteLine("\n\n╔════════════════════════════════════════════════════════╗");
        Console.WriteLine("║        Current Account Operations                      ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════╝");
        current1.ShowInfo();
        current1.Deposit(1000000);
        current1.Withdraw(2000000);
        current1.Withdraw(5000000); // With overdraft

        // Deposit and withdrawal in savings account
        Console.WriteLine("\n\n╔════════════════════════════════════════════════════════╗");
        Console.WriteLine("║        Savings Account Operations                      ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════╝");
        savings1.ShowInfo();
        savings1.Deposit(2000000);
        savings1.Withdraw(1000000); // Withdrawal 1
        savings1.Withdraw(500000);  // Withdrawal 2
        savings1.Withdraw(500000);  // Withdrawal 3
        savings1.Withdraw(100000);  // Withdrawal 4 - Should give error

        // Calculate and apply interest
        Console.WriteLine("\n\n╔════════════════════════════════════════════════════════╗");
        Console.WriteLine("║        Calculate and Apply Interest                    ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════╝");
        decimal interest1 = savings1.CalculateInterest();
        Console.WriteLine("Interest for account {0}: ${1:N0}", savings1.AccountNumber, interest1);
        savings1.ApplyInterest();

        decimal interest2 = savings2.CalculateInterest();
        Console.WriteLine("\nInterest for account {0}: ${1:N0}", savings2.AccountNumber, interest2);
        savings2.ApplyInterest();

        // Transfer funds
        Console.WriteLine("\n\n╔════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                 Fund Transfer                          ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════╝");
        bank.Transfer(current2.AccountNumber, savings1.AccountNumber, 500000);

        // Show transactions
        Console.WriteLine("\n\n╔════════════════════════════════════════════════════════╗");
        Console.WriteLine("║              Account Transactions                      ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════╝");
        current1.ShowTransactions();
        savings1.ShowTransactions();

        // Bank statistics
        Console.WriteLine("\n\n╔════════════════════════════════════════════════════════╗");
        Console.WriteLine("║              Bank Statistics                           ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════╝");
        Console.WriteLine("Number of accounts: {0}", bank.GetAccountCount());
        Console.WriteLine("Total balance: ${0:N0}", bank.GetTotalBalance());

        // Show Polymorphism
        Console.WriteLine("\n\n╔════════════════════════════════════════════════════════╗");
        Console.WriteLine("║        Polymorphism and Abstract Demo                  ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════╝");

        BankAccount[] allAccounts = { current1, current2, savings1, savings2 };

        Console.WriteLine("\nCalculate interest for all accounts:");
        foreach (BankAccount account in allAccounts)
        {
            decimal interest = account.CalculateInterest();
            string accountType = account is CurrentAccount ? "Current" : "Savings";
            Console.WriteLine("  Account {0} ({1}): ${2:N0} interest",
                account.AccountNumber, accountType, interest);
        }

        // Final status
        Console.WriteLine("\n\n╔════════════════════════════════════════════════════════╗");
        Console.WriteLine("║              Final Account Status                      ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════╝");
        bank.ShowAllAccounts();

        Console.WriteLine("\n\nProgram completed successfully!");
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
    public static void programm2()
    {
        // Set encoding for proper display
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        
        Console.WriteLine("╔════════════════════════════════════════════════════════╗");
        Console.WriteLine("║     Store Management System - OOP Exercise 2           ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");

        // Create store manager
        StoreManager store = new StoreManager();

        // Create products
        Product p1 = new Product(1, "Asus Laptop", "Laptop", 25000000, 10);
        Product p2 = new Product(2, "Wireless Mouse", "Accessories", 150000, 50);
        Product p3 = new Product(3, "Mechanical KB", "Accessories", 800000, 20);
        Product p4 = new Product(4, "Samsung Monitor", "Monitor", 5000000, 15);
        Product p5 = new Product(5, "Bluetooth Headset", "Audio", 500000, 0); // Out of stock

        // Add products to store
        Console.WriteLine("\n=== Adding Products ===");
        store.AddProduct(p1);
        store.AddProduct(p2);
        store.AddProduct(p3);

        // Add multiple products with AddProducts
        List<Product> newProducts = new List<Product>();
        newProducts.Add(p4);
        newProducts.Add(p5);
        store.AddProducts(newProducts);

        // Show all products
        store.ShowAllProducts();

        // Find product
        Console.WriteLine("\n\n=== Product Search ===");
        Product found = store.GetProductById(2);
        if (found != null)
        {
            found.ShowInfo();
        }

        // Sell product without discount
        Console.WriteLine("\n\n=== Sale Without Discount ===");
        p1.Sell(2);

        // Sell product with discount
        Console.WriteLine("\n\n=== Sale With Discount ===");
        p3.Sell(5, 10); // 10% discount

        // Test sale with insufficient stock
        Console.WriteLine("\n\n=== Test Sale with Insufficient Stock ===");
        p5.Sell(1);

        // Increase and decrease stock
        Console.WriteLine("\n\n=== Stock Management ===");
        p2.IncreaseStock(30);
        p4.DecreaseStock(5);

        // Update product
        Console.WriteLine("\n\n=== Update Product ===");
        store.UpdateProduct(2, "Gaming Mouse", "Accessories", 200000);

        // Show expensive products
        Console.WriteLine("\n\n=== Expensive Products ===");
        store.GetExpensiveProducts(1000000);

        // Show out of stock products
        Console.WriteLine("\n\n=== Out of Stock Products ===");
        store.GetOutOfStockProducts();

        // Calculate total store value
        Console.WriteLine("\n\n=== Total Store Value ===");
        decimal totalValue = store.CalculateStoreValue();
        Console.WriteLine("Total store value: ${0:N0}", totalValue);

        // Show final status
        Console.WriteLine("\n\n=== Final Store Status ===");
        store.ShowAllProducts();

        // Delete a product
        Console.WriteLine("\n\n=== Delete Product ===");
        store.DeleteProduct(5);

        Console.WriteLine("\n\nNumber of products: {0}", store.GetProductCount());
        Console.WriteLine("Total products created: {0}", Product.CreatedCount);

        Console.WriteLine("\n\nProgram completed successfully!");
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
    public static void programm3()
    {
        // Set encoding for proper display
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;
        
        Console.WriteLine("╔════════════════════════════════════════════════════════╗");
        Console.WriteLine("║    Student Management System - OOP Exercise 1          ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");

        // Create three students using different constructors

        // First student - constructor without parameters
        Student student1 = new Student();
        student1.Name = "Ali Ahmadi";
        student1.Age = 20;
        int[] grades1 = { 15, 18, 12, 16, 14 };
        student1.SetGrades(grades1);

        // Second student - constructor with two parameters
        Student student2 = new Student("Zahra Mohammadi", 19);
        int[] grades2 = { 17, 19, 16, 18, 20 };
        student2.SetGrades(grades2);

        // Third student - constructor with four parameters
        int[] grades3 = { 8, 9, 7, 10, 6 };
        Student student3 = new Student(100, "Mohammad Rezaei", 21, grades3);

        // Show first student information
        Console.WriteLine("\n=== First Student ===");
        student1.ShowInfo();
        GradeHelper.PrintGrades(student1.GetGrades());
        Console.WriteLine("Highest grade: {0}", GradeHelper.GetMax(student1.GetGrades()));
        Console.WriteLine("Lowest grade: {0}", GradeHelper.GetMin(student1.GetGrades()));
        student1.ShowStatus();

        // Show second student information
        Console.WriteLine("\n=== Second Student ===");
        student2.ShowInfo();
        GradeHelper.PrintGrades(student2.GetGrades());
        Console.WriteLine("Highest grade: {0}", GradeHelper.GetMax(student2.GetGrades()));
        Console.WriteLine("Lowest grade: {0}", GradeHelper.GetMin(student2.GetGrades()));
        student2.ShowStatus();

        // Show third student information
        Console.WriteLine("\n=== Third Student ===");
        student3.ShowInfo();
        GradeHelper.PrintGrades(student3.GetGrades());
        Console.WriteLine("Highest grade: {0}", GradeHelper.GetMax(student3.GetGrades()));
        Console.WriteLine("Lowest grade: {0}", GradeHelper.GetMin(student3.GetGrades()));
        student3.ShowStatus();

        // Store grades in 2D array
        Console.WriteLine("\n\n╔════════════════════════════════════════════════════════╗");
        Console.WriteLine("║          Display Grades with 2D Array                  ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════╝\n");

        int[,] allGrades = new int[3, 5];

        // Fill 2D array
        for (int i = 0; i < 5; i++)
        {
            allGrades[0, i] = grades1[i];
            allGrades[1, i] = grades2[i];
            allGrades[2, i] = grades3[i];
        }

        // Display 2D array with for loop
        Console.WriteLine("=== Display with for loop ===");
        for (int i = 0; i < 3; i++)
        {
            Console.Write("Student {0}: ", i + 1);
            for (int j = 0; j < 5; j++)
            {
                Console.Write("{0} ", allGrades[i, j]);
            }
            Console.WriteLine();
        }

        // Display 2D array with foreach loop
        Console.WriteLine("\n=== Display all grades with foreach ===");
        Console.Write("All grades: ");
        foreach (int grade in allGrades)
        {
            Console.Write("{0} ", grade);
        }
        Console.WriteLine();

        // Show total number of students created
        Console.WriteLine("\n\nTotal students created: {0}", Student.CreatedCount);

        // Show Method Overloading
        Console.WriteLine("\n\n╔════════════════════════════════════════════════════════╗");
        Console.WriteLine("║            Method Overloading Demo                     ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════╝");

        int intResult = GradeHelper.Add(10, 15);
        double doubleResult = GradeHelper.Add(10.5, 15.3);
        Console.WriteLine("Sum of integers (10 + 15): {0}", intResult);
        Console.WriteLine("Sum of doubles (10.5 + 15.3): {0}", doubleResult);

        // Test age change
        Console.WriteLine("\n\n╔════════════════════════════════════════════════════════╗");
        Console.WriteLine("║                 Test Age Change                        ║");
        Console.WriteLine("╚════════════════════════════════════════════════════════╝");
        student1.ChangeAge(22);
        student3.ChangeAge(-5); // This should give error

        Console.WriteLine("\n\nProgram completed successfully!");
        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}
