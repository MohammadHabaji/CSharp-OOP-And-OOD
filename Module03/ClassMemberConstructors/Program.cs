var accA = new BankAccount("Acc1", 10000);

Console.WriteLine($"Account No.: {accA.AccountNo}, Balance: ${accA.Balance}");
// var accB = new BankAccount(); // Wont work unless default constructor is created public BankAccount() {}


class BankAccount
{
    public String? AccountNo { get; set; }

    public decimal Balance { get; set; }

    // Constructor
    // <AccessModifier> <ClassName>(<ParameterType> <parameterName>)
    // {
    //     // Initializes object state
    //     // Runs automatically when an object is created
    //     // Used to assign initial values to fields or properties
    // }

    // public BankAccount()
    // {

    // }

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

