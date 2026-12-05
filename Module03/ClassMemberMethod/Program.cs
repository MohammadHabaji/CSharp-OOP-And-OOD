var accountA= new BancAccount();

accountA.Balance=1000m;
accountA.AccountNumber="ACC123";
System.Console.WriteLine("Before Deposit");
System.Console.WriteLine($"Account No: {accountA.AccountNumber}, Balance ${accountA.Balance}");

accountA.Deposit(1000);

System.Console.WriteLine("After Deposit");
System.Console.WriteLine($"Account No: {accountA.AccountNumber}, Balance ${accountA.Balance}");

System.Console.WriteLine("Before withdraw");
System.Console.WriteLine($"Account No: {accountA.AccountNumber}, Balance ${accountA.Balance}");

accountA.Withdraw(1000);

System.Console.WriteLine("After withdraw");
System.Console.WriteLine($"Account No: {accountA.AccountNumber}, Balance ${accountA.Balance}");
class BancAccount
{
public string? AccountNumber { get; set; }
public decimal Balance { get; set; }


// Method
// <AccessModifier> <ReturnType> <MethodName>(<ParameterType> <ParameterName>)
// {
//      // Method logic
//      // Operates on object data 
//      // May return a value
// }

public void Deposit(decimal amount)
    {
        if (amount > 0)
        {
            Balance+=amount;
        }
    }

public void Withdraw(decimal amount)
    {
        if (Balance >= amount)
        {
            Balance-=amount;
        }
    }
}