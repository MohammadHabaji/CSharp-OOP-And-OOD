var account = new BankAccount("ACC1");
// account.AccountNo = "123"; // ❌ compile error
Console.WriteLine(account.AccountNo);

class BankAccount
{
    private readonly string? _accountNo = "ACC1";

    public string? AccountNo
    {
        get
        {
            return _accountNo;
        }
    }

    public BankAccount(string accountNo)
    {
        _accountNo = accountNo;
    }
}

