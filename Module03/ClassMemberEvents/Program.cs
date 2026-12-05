var acc1=new BanKAccount("Acc1",1000);

acc1.AmountDeposited +=HandleDeposit;

acc1.Deposit(1000);
acc1.Deposit(4000);
acc1.Deposit(3000);
acc1.Deposit(2000);

void HandleDeposit(object? sender ,decimal amountDeposited)
{
    System.Console.WriteLine(" SMS has been sent to client");
}
class BanKAccount
{
    private string? _accountNumber;
    private decimal _balance;

    public event EventHandler<decimal>? AmountDeposited;

    public BanKAccount(string accountNumber ,decimal balance)
    {
        this._accountNumber = accountNumber;
        this._balance = balance;
    }
    public void Deposit(decimal amount)
    {
        this._balance+= amount;
        // publish the event passing the object (sender / publisher), and the corresponding data
        AmountDeposited?.Invoke(this ,amount);
    }
    public string GetAccountInof()
    {
        return $"Account Number : {this._accountNumber}, Balance: ${this._balance}";
    }
}