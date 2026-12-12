using System;
using System.Collections.Generic;

namespace BankManagementSystem
{
    // Interface for transaction operations
    interface ITransactionable
    {
        bool Deposit(decimal amount);
        bool Withdraw(decimal amount);
        void ShowTransactions();
    }

    // Abstract base class for bank account
    abstract class BankAccount : ITransactionable
    {
        protected int accountNumber;
        protected string ownerName;
        protected decimal balance;
        protected List<string> transactions;

        // Property for AccountNumber (read-only)
        public int AccountNumber
        {
            get { return accountNumber; }
        }

        // Property for OwnerName
        public string OwnerName
        {
            get { return ownerName; }
            set { ownerName = value; }
        }

        // Property for Balance (read-only)
        public decimal Balance
        {
            get { return balance; }
            protected set { balance = value; }
        }

        // Static counter for account number
        protected static int accountCounter = 1000;

        // Constructor
        protected BankAccount(string ownerName, decimal initialBalance)
        {
            this.accountNumber = ++accountCounter;
            this.ownerName = ownerName;
            this.balance = initialBalance >= 0 ? initialBalance : 0;
            this.transactions = new List<string>();

            if (initialBalance > 0)
            {
                transactions.Add(string.Format("{0} - Account opened with initial balance: ${1:N0}",
                    DateTime.Now.ToString("yyyy/MM/dd HH:mm"), initialBalance));
            }
        }

        // Abstract method for displaying information
        public abstract void ShowInfo();

        // Abstract method for calculating interest
        public abstract decimal CalculateInterest();

        // Implementation of Deposit method from Interface
        public virtual bool Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Error: Amount must be positive!");
                return false;
            }

            balance += amount;
            transactions.Add(string.Format("{0} - Deposit: ${1:N0} - Balance: ${2:N0}",
                DateTime.Now.ToString("yyyy/MM/dd HH:mm"), amount, balance));
            Console.WriteLine("Deposit successful: ${0:N0} - New balance: ${1:N0}", amount, balance);
            return true;
        }

        // Implementation of Withdraw method from Interface
        public virtual bool Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Error: Amount must be positive!");
                return false;
            }

            if (amount > balance)
            {
                Console.WriteLine("Error: Insufficient balance! Current balance: ${0:N0}", balance);
                return false;
            }

            balance -= amount;
            transactions.Add(string.Format("{0} - Withdrawal: ${1:N0} - Balance: ${2:N0}",
                DateTime.Now.ToString("yyyy/MM/dd HH:mm"), amount, balance));
            Console.WriteLine("Withdrawal successful: ${0:N0} - New balance: ${1:N0}", amount, balance);
            return true;
        }

        // Display transactions
        public void ShowTransactions()
        {
            Console.WriteLine("\n=== Transactions for Account {0} ===", accountNumber);
            if (transactions.Count == 0)
            {
                Console.WriteLine("  No transactions recorded.");
                return;
            }

            foreach (string transaction in transactions)
            {
                Console.WriteLine("  " + transaction);
            }
        }
    }

    // Current Account class (Inheritance from BankAccount)
    class CurrentAccount : BankAccount
    {
        private decimal overdraftLimit; // Overdraft limit

        public decimal OverdraftLimit
        {
            get { return overdraftLimit; }
            set
            {
                if (value >= 0)
                {
                    overdraftLimit = value;
                }
            }
        }

        // Constructor
        public CurrentAccount(string ownerName, decimal initialBalance, decimal overdraftLimit)
            : base(ownerName, initialBalance)
        {
            this.overdraftLimit = overdraftLimit >= 0 ? overdraftLimit : 0;
        }

        // Override Withdraw method to apply overdraft
        public override bool Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Error: Amount must be positive!");
                return false;
            }

            if (amount > balance + overdraftLimit)
            {
                Console.WriteLine("Error: Amount exceeds allowed limit!");
                Console.WriteLine("Balance: ${0:N0} + Overdraft limit: ${1:N0} = ${2:N0}",
                    balance, overdraftLimit, balance + overdraftLimit);
                return false;
            }

            balance -= amount;
            transactions.Add(string.Format("{0} - Withdrawal: ${1:N0} - Balance: ${2:N0}",
                DateTime.Now.ToString("yyyy/MM/dd HH:mm"), amount, balance));
            Console.WriteLine("Withdrawal successful: ${0:N0} - New balance: ${1:N0}", amount, balance);
            return true;
        }

        // Implementation of ShowInfo method
        public override void ShowInfo()
        {
            Console.WriteLine("\n╔══════════ Current Account ══════════╗");
            Console.WriteLine("  Account Number: {0}", accountNumber);
            Console.WriteLine("  Account Owner: {0}", ownerName);
            Console.WriteLine("  Balance: ${0:N0}", balance);
            Console.WriteLine("  Overdraft Limit: ${0:N0}", overdraftLimit);
            Console.WriteLine("╚═════════════════════════════════════╝");
        }

        // Implementation of CalculateInterest (current account has no interest)
        public override decimal CalculateInterest()
        {
            return 0;
        }
    }

    // Savings Account class (Inheritance from BankAccount)
    class SavingsAccount : BankAccount
    {
        private decimal interestRate; // Annual interest rate (percentage)
        private int withdrawalLimit; // Withdrawal count limit
        private int withdrawalCount; // Number of withdrawals made

        public decimal InterestRate
        {
            get { return interestRate; }
            set
            {
                if (value >= 0 && value <= 100)
                {
                    interestRate = value;
                }
            }
        }

        public int WithdrawalLimit
        {
            get { return withdrawalLimit; }
            set
            {
                if (value >= 0)
                {
                    withdrawalLimit = value;
                }
            }
        }

        // Constructor
        public SavingsAccount(string ownerName, decimal initialBalance, decimal interestRate, int withdrawalLimit)
            : base(ownerName, initialBalance)
        {
            this.interestRate = (interestRate >= 0 && interestRate <= 100) ? interestRate : 0;
            this.withdrawalLimit = withdrawalLimit >= 0 ? withdrawalLimit : 0;
            this.withdrawalCount = 0;
        }

        // Override Withdraw method to apply limit
        public override bool Withdraw(decimal amount)
        {
            if (withdrawalCount >= withdrawalLimit)
            {
                Console.WriteLine("Error: Withdrawal limit ({0} times) has been reached!", withdrawalLimit);
                return false;
            }

            bool success = base.Withdraw(amount);
            if (success)
            {
                withdrawalCount++;
                Console.WriteLine("Withdrawals: {0}/{1}", withdrawalCount, withdrawalLimit);
            }
            return success;
        }

        // Implementation of ShowInfo method
        public override void ShowInfo()
        {
            Console.WriteLine("\n╔══════════ Savings Account ══════════╗");
            Console.WriteLine("  Account Number: {0}", accountNumber);
            Console.WriteLine("  Account Owner: {0}", ownerName);
            Console.WriteLine("  Balance: ${0:N0}", balance);
            Console.WriteLine("  Interest Rate: {0}% annually", interestRate);
            Console.WriteLine("  Withdrawals: {0}/{1}", withdrawalCount, withdrawalLimit);
            Console.WriteLine("╚═════════════════════════════════════╝");
        }

        // Implementation of CalculateInterest
        public override decimal CalculateInterest()
        {
            decimal interest = balance * (interestRate / 100);
            return interest;
        }

        // Apply interest to account
        public void ApplyInterest()
        {
            decimal interest = CalculateInterest();
            if (interest > 0)
            {
                balance += interest;
                transactions.Add(string.Format("{0} - Interest {1}%: ${2:N0} - Balance: ${3:N0}",
                    DateTime.Now.ToString("yyyy/MM/dd HH:mm"), interestRate, interest, balance));
                Console.WriteLine("Interest of ${0:N0} added to account. New balance: ${1:N0}", interest, balance);
            }
        }

        // Reset withdrawal count
        public void ResetWithdrawalCount()
        {
            withdrawalCount = 0;
            Console.WriteLine("Withdrawal count has been reset.");
        }
    }

    // Bank Manager class
    class BankManager
    {
        private List<BankAccount> accounts;

        public BankManager()
        {
            accounts = new List<BankAccount>();
        }

        // Add account
        public void AddAccount(BankAccount account)
        {
            accounts.Add(account);
            Console.WriteLine("New account with number {0} created for {1}.",
                account.AccountNumber, account.OwnerName);
        }

        // Find account
        public BankAccount? FindAccount(int accountNumber)
        {
            foreach (BankAccount account in accounts)
            {
                if (account.AccountNumber == accountNumber)
                {
                    return account;
                }
            }
            return null;
        }

        // Transfer funds
        public bool Transfer(int fromAccount, int toAccount, decimal amount)
        {
            BankAccount source = FindAccount(fromAccount);
            BankAccount destination = FindAccount(toAccount);

            if (source == null)
            {
                Console.WriteLine("Error: Source account not found!");
                return false;
            }

            if (destination == null)
            {
                Console.WriteLine("Error: Destination account not found!");
                return false;
            }

            if (amount <= 0)
            {
                Console.WriteLine("Error: Amount must be positive!");
                return false;
            }

            Console.WriteLine("\n=== Fund Transfer ===");
            Console.WriteLine("From account {0} to account {1}", fromAccount, toAccount);

            if (source.Withdraw(amount))
            {
                destination.Deposit(amount);
                Console.WriteLine("✓ Transfer of ${0:N0} completed successfully.", amount);
                return true;
            }

            return false;
        }

        // Show all accounts
        public void ShowAllAccounts()
        {
            if (accounts.Count == 0)
            {
                Console.WriteLine("No accounts registered!");
                return;
            }

            Console.WriteLine("\n╔════════════════════════════════════════╗");
            Console.WriteLine("║         All Accounts List              ║");
            Console.WriteLine("╚════════════════════════════════════════╝");

            foreach (BankAccount account in accounts)
            {
                account.ShowInfo();
            }
        }

        // Calculate total balance
        public decimal GetTotalBalance()
        {
            decimal total = 0;
            foreach (BankAccount account in accounts)
            {
                total += account.Balance;
            }
            return total;
        }

        // Get account count
        public int GetAccountCount()
        {
            return accounts.Count;
        }
    }
}
