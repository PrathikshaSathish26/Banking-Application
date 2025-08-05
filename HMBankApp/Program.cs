using HMBank.DAO;
using HMBank.Entity;
using HMBank.Exception;

class Program
{
    static void Main()
    {
        IBankServiceProvider bank = new BankServiceProviderImpl();

        while (true)
        {
            Console.WriteLine("\n=== HMBank Main Menu ===");
            Console.WriteLine("1. Create Account");
            Console.WriteLine("2. Deposit");
            Console.WriteLine("3. Withdraw");
            Console.WriteLine("4. Get Account Balance");
            Console.WriteLine("5. Transfer Funds");
            Console.WriteLine("6. View Account Details");
            Console.WriteLine("7. List All Accounts");
            Console.WriteLine("8. Apply Interest (Savings)");
            Console.WriteLine("9. Exit");
            Console.Write("Enter choice: ");

            string choice = Console.ReadLine();

            try
            {
                switch (choice)
                {
                    case "1":
                        CreateAccount(bank);
                        break;
                    case "2":
                        Deposit(bank);
                        break;
                    case "3":
                        Withdraw(bank);
                        break;
                    case "4":
                        GetBalance(bank);
                        break;
                    case "5":
                        Transfer(bank);
                        break;
                    case "6":
                        GetDetails(bank);
                        break;
                    case "7":
                        ListAccounts(bank);
                        break;
                    case "8":
                        bank.CalculateInterest();
                        Console.WriteLine("Interest applied to all savings accounts.");
                        break;
                    case "9":
                        Console.WriteLine("Exiting...");
                        return;
                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }
            }
            catch (System.Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    }

    static void CreateAccount(IBankServiceProvider bank)
    {
        Console.WriteLine("Enter Customer First Name:");
        string fname = Console.ReadLine();
        Console.WriteLine("Enter Last Name:");
        string lname = Console.ReadLine();
        Console.WriteLine("Enter DOB (yyyy-mm-dd):");
        DateTime dob = DateTime.Parse(Console.ReadLine());
        Console.WriteLine("Enter Email:");
        string email = Console.ReadLine();
        Console.WriteLine("Enter Phone:");
        string phone = Console.ReadLine();
        Console.WriteLine("Enter Address:");
        string address = Console.ReadLine();
        Console.WriteLine("Enter Account Type (savings/current/zero_balance):");
        string accType = Console.ReadLine();
        Console.WriteLine("Enter Initial Balance:");
        float balance = float.Parse(Console.ReadLine());

        var customer = new Customer
        {
            FirstName = fname,
            LastName = lname,
            DOB = dob,
            Email = email,
            PhoneNumber = phone,
            Address = address
        };

        bank.CreateAccount(customer, accType, balance);
        Console.WriteLine("Account created successfully.");
    }

    static void Deposit(IBankServiceProvider bank)
    {
        Console.WriteLine("Enter Account Number:");
        long accNo = long.Parse(Console.ReadLine());
        Console.WriteLine("Enter Amount to Deposit:");
        float amount = float.Parse(Console.ReadLine());

        float newBalance = bank.Deposit(accNo, amount);
        Console.WriteLine("Deposit successful. New Balance: " + newBalance);
    }

    static void Withdraw(IBankServiceProvider bank)
    {
        Console.WriteLine("Enter Account Number:");
        long accNo = long.Parse(Console.ReadLine());
        Console.WriteLine("Enter Amount to Withdraw:");
        float amount = float.Parse(Console.ReadLine());

        float newBalance = bank.Withdraw(accNo, amount);
        Console.WriteLine("Withdraw successful. New Balance: " + newBalance);
    }

    static void GetBalance(IBankServiceProvider bank)
    {
        Console.WriteLine("Enter Account Number:");
        long accNo = long.Parse(Console.ReadLine());
        float balance = bank.GetAccountBalance(accNo);
        Console.WriteLine("Account Balance: " + balance);
    }

    static void Transfer(IBankServiceProvider bank)
    {
        Console.WriteLine("Enter From Account Number:");
        long from = long.Parse(Console.ReadLine());
        Console.WriteLine("Enter To Account Number:");
        long to = long.Parse(Console.ReadLine());
        Console.WriteLine("Enter Amount to Transfer:");
        float amount = float.Parse(Console.ReadLine());

        bank.Transfer(from, to, amount);
        Console.WriteLine("Transfer successful.");
    }

    static void GetDetails(IBankServiceProvider bank)
    {
        Console.WriteLine("Enter Account Number:");
        long accNo = long.Parse(Console.ReadLine());

        Account acc = bank.GetAccountDetails(accNo);
        Console.WriteLine(acc.ToString());
    }

    static void ListAccounts(IBankServiceProvider bank)
    {
        var accounts = bank.ListAccounts();
        foreach (var acc in accounts)
        {
            Console.WriteLine(acc.ToString());
        }
    }
}