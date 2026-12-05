
var accountA=new BancAccount();
accountA.AccountNumber="Mohammad";
accountA.Balance= 500m;
System.Console.WriteLine(accountA.AccountNumber);
System.Console.WriteLine(accountA.Balance);


class BancAccount
{
    private string? accountNumber;
    private decimal balance;

    //Property
    //<AccessModifier> DataType> <PropertyName>
    // {
    //     get{return field;}
    //     set{field = value;}
    // }

    public decimal Balance
    {
        get{return balance;}
        set{balance=value;}
    }
    public String? AccountNumber
    {
        get{return accountNumber;}
        set{accountNumber = value;}
    }
}