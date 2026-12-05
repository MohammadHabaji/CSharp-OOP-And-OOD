var account = new BankAccount();
// account.AccountNo = "123"; // ❌ compile error
Console.WriteLine(account.AccountNo);

class BankAccount
{
    private string? _accountNo;

    public string? AccountNo
    {
        get
        {
            return _accountNo;
        }
    }

    // Internal mutation allowed
    public void Update(string value)
    {
        _accountNo = value;
    }
}
