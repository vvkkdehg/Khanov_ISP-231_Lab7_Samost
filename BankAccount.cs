internal class BankAccount
{
    public string AccountNumber;
    private decimal Balance;

    public void Deposit(decimal amount)
    {
        this.Balance += amount;
        Console.WriteLine($"Счет пополнен на {amount}Р");
    }
    public void Withdraw(decimal amount)
    {
        if (amount > this.Balance)
        {
            Console.WriteLine("Недостаточно средств на счете!");
        }
        else
        {
            this.Balance -= amount;
            Console.WriteLine($"Со счета снято {amount}Р");
        }
    }
    public void PrintBalance()
    {
        Console.WriteLine($"Текущий баланс: {this.Balance}Р");
    }
    
    public BankAccount()
    {
        AccountNumber = "123";
        Balance = 0;
    }

    public BankAccount(string accountNumber, decimal initialBalance = 0)
    {
        this.AccountNumber = accountNumber;
        this.Balance = initialBalance;
    }
}
