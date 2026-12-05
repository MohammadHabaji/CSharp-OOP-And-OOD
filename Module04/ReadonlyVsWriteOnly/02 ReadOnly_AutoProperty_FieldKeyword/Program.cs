var account = new BankAccount();
// account.AccountNo = "123"; // ❌ compile error
Console.WriteLine(account.AccountNo);

class BankAccount
{
    public string? AccountNo
    { 
        get
        {
            return field;
        }
    }

    public void Update()
    {
        // field = "123"; // ❌ compile error
        // AccountNo = "123"; // ❌ compile error
    }
}
