var acc1 = new BankAccount("Acc1");

acc1.Balance = 10000;

Console.WriteLine($"Account No.: {acc1.AccountNo}, Balance :${acc1.Balance}");
class BankAccount
{
    public String? AccountNo { get; set; }

    public decimal Balance { get; set; }

    public BankAccount(string accountNo) : this(accountNo, 0)
    {

    }

    public BankAccount(string accountNo, decimal balance)
    {
        AccountNo = accountNo;
        Balance = balance;
    }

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

