namespace Task_1_Encapsulation;

class Program
{
    static void Main(string[] args)
    {
        BankAccount account = new BankAccount("ACC1001", 5000);

        Console.WriteLine("Account Number: " + account.AccountNumber);

        account.Deposit(2000);
        account.Withdraw(1500);

        Console.WriteLine("Remaining Balance: " + account.Balance);
    }
}