var acc1 = new BankAccount("ACC1", 10000);
var acc2 = new BankAccount("ACC2", 5000);

var accCombined = acc1 + acc2;

Console.WriteLine($"Combined: {accCombined.GetAccountInfo()}");

var accDiff = acc1 - acc2;

Console.WriteLine($"Diff.: {accDiff.GetAccountInfo()}");
class BankAccount
{

    private String? accountNo;
    private decimal balance;

    public BankAccount(string accountNo, decimal balance)
    {
        this.accountNo = accountNo;
        this.balance = balance;
    }

    public static BankAccount operator +(BankAccount left, BankAccount right)
    {
        return new BankAccount($"{left.accountNo}+{right.accountNo}", left.balance + right.balance);
    }

    public static BankAccount operator -(BankAccount left, BankAccount right)
    {
        return new BankAccount($"{left.accountNo}-{right.accountNo}", left.balance - right.balance);
    }

    public static BankAccount operator &(BankAccount left, BankAccount right)
    {
        return new BankAccount($"{left.accountNo}-{right.accountNo}", left.balance - right.balance);
    }
    public string GetAccountInfo()
    {
        return $"Account No.: {this.accountNo}, Balance :${this.balance}";
    }
}
