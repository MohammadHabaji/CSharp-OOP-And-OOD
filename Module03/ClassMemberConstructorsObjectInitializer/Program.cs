var acc1 = new BankAccount
{
    AccountNo = "Acc1",
    Balance = 10000
};

Console.WriteLine($"Account No. {acc1.AccountNo}, Balance: ${acc1.Balance}");

class BankAccount
{
    public String? AccountNo { get; set; }

    public decimal Balance { get; set; }


    public void Deposit(decimal amount)
    {
        if (amount > 0)
        {
            Balance += amount;
        }
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= Balance)
        {
            Balance -= amount;
        }
    }
}

