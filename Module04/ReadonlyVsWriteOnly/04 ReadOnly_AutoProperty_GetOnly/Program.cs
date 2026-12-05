var account = new BankAccount("ACC1");
// account.AccountNo = "123"; // ❌ compile error
Console.WriteLine(account.AccountNo);


class BankAccount
{
    public string? AccountNo { get; }

    public BankAccount(string accountNo)
    {
        AccountNo = accountNo;
    }
}

