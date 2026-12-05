var acc1 = new BankAccount("Acc1", 10000);

Console.WriteLine(acc1.GetAccountInfo());

class BankAccount
{
    private String? accountNo;
    private decimal balance;

    public BankAccount(string accountNo, decimal balance)
    {
        this.accountNo = accountNo;
        this.balance = balance;
    }

    public void Deposit(decimal amount)
    {
        if (amount > 0)
        {
            this.balance += amount;
        }
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= this.balance)
        {
            this.balance -= amount;
        }
    }

    public string GetAccountInfo()
    {
        return $"Account No.: {this.accountNo}, Balance :${this.balance}";
    }
}

