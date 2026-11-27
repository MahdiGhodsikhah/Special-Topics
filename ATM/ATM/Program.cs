
internal class Program
{
    private static void Main(string[] args)
    {
        long balance = 100_000_000L;

        Console.Write("Enter your password (4 digits): ");
        int.TryParse(Console.ReadLine(), out int pass);

        if (pass == 4321)
        {
            while (true)
            {
                Console.WriteLine("\n1. Show balance");
                Console.WriteLine("2. Deposit");
                Console.WriteLine("3. Withdraw");
                Console.WriteLine("4. Exit");

                Console.Write("\nChoose an option: ");

                int.TryParse(Console.ReadLine(), out int result);

                switch (result)
                {
                    case 1:
                        showBalance(balance);
                        break;

                    case 2:
                        deposit(ref balance);
                        break;

                    case 3:
                        withdraw(ref balance);
                        break;

                    case 4:
                        return;

                    default:
                        Console.WriteLine("Invalid option!");
                        break;
                }
            }

            void showBalance(long balance)
            {
                Console.WriteLine($"\nYour balance is: {balance}");
            }

            void deposit(ref long balance)
            {
                Console.Write("\nEnter amount to deposit: ");

                if (!long.TryParse(Console.ReadLine(), out long depositAmount)
                    || depositAmount <= 0)
                {
                    Console.WriteLine("Invalid amount!");
                }
                else
                {
                    balance += depositAmount;

                    Console.WriteLine(
                        $"Your new balance is: {balance}");
                }
            }

            void withdraw(ref long balance)
            {
                Console.Write("\nEnter amount to withdraw: ");

                if (!long.TryParse(Console.ReadLine(), out long withdrawAmount)
                    || withdrawAmount <= 0 || withdrawAmount > balance)
                {
                    Console.WriteLine("Invalid amount!");
                }
                else
                {
                    balance -= withdrawAmount;

                    Console.WriteLine(
                        $"Your new balance is: {balance}");
                }
            }
        }
        else
        {
            Console.WriteLine("Wrong password!");
        }
    }
}
