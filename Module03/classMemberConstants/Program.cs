var acc1= new BankAccount("Acc123",10000);
System.Console.Write($"Enter Amount (Max Withdrawable amount is {BankAccount.MaxWithdrawLimit}): ");

var amountToWithdraw=int.Parse(Console.ReadLine()!);
acc1.Withdraw(amountToWithdraw);
System.Console.WriteLine(acc1.GetAccountInfo());

class BankAccount
{
    public const decimal MaxWithdrawLimit=5000m;
    private string? _accountNo;
    private decimal _balance;

    public BankAccount(string accountBNo, decimal _balance)
    {
        this._accountNo= accountBNo;
        this._balance= _balance;
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            System.Console.WriteLine("Deposit amount must be greater than zero");
            return;
        }
        this._balance+=amount;
    }
    public void Withdraw(decimal amount)
    {
        if (amount > MaxWithdrawLimit)
        {
            System.Console.WriteLine($"Max Withdrawable limit is {MaxWithdrawLimit}");
            return;
        }
        if (amount > this._balance)
        {
            System.Console.WriteLine("Insufficient funds");
            return;
        }
        this._balance-=amount;
    }

    public string GetAccountInfo()
    {
        return $"Account N0: {this._accountNo}, Balance : ${this._balance} ";
    } 

}