namespace Task_1_Encapsulation;

class BankAccount
{
    private string accountNumber;
    private double balance;

    public BankAccount(string accountNumber, double balance)
    {
        this.accountNumber = accountNumber;
        Balance = balance;
    }

    public string AccountNumber
    {
        get { return accountNumber; }
    }

    public double Balance
    {
        get { return balance; }
        private set
        {
            if (value > 0)
                balance = value;
            else
                Console.WriteLine("Balance must be greater than 0.");
        }
    }

    public void Deposit(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Deposit amount must be greater than 0.");
            return;
        }
        Balance += amount;
        Console.WriteLine($"Deposited {amount}");
    }

    public void Withdraw(double amount)
    {
        if (amount <= 0)
        {
            Console.WriteLine("Withdraw amount must be greater than 0.");
            return;
        }
        if (amount >= balance)
        {
            Console.WriteLine("Insufficient balance.");
            return;
        }
        Balance -= amount;
        Console.WriteLine($"Withdrew {amount}");
    }
}