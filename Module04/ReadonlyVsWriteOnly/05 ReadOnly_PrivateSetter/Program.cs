var account = new BankAccount();
// account.AccountNo = "123"; // ❌ compile error
Console.WriteLine(account.AccountNo);

class BankAccount
{
    public string? AccountNo { get; private set; }

    public void Update(string value)
    {
        AccountNo = value;
    }
}

