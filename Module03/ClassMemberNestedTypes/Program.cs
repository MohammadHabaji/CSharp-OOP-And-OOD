var acc1=new BankAccount("acc1",10000);
acc1.Withdraw(12222222);


class BankAccount
{
     private string? _accountNo;
     private decimal _balance;

     private bool _isAccountFrozen;
     public BankAccount(string accountNu, decimal balance){
        this._accountNo= accountNu;
        this._balance= balance;
        
    }
    public void Deposit(decimal amount)
    {

        if (_isAccountFrozen)
        {
            System.Console.WriteLine(ErrorCodes.FrozenAccount);
        }
        else
        {
            this._balance+=amount;
        }
        
    }
    public void Withdraw(decimal amount)
    {

        if (_isAccountFrozen)
        {
            System.Console.WriteLine(ErrorCodes.FrozenAccount);
        }
        else if (amount > this._balance)
        {
            System.Console.WriteLine(ErrorCodes.InsufficientFunds);

        }
        else
        {
             this._balance= amount;
        }
       
    } 
    public string GetAccountInfo()
    {
        if (_isAccountFrozen)
        {
         return  ErrorCodes.FrozenAccount ;
        }
        else
        {
             return $"Account No: {this._accountNo}, Balance = ${this._balance}";
        }
       
    }

    //Nested Type

    class ErrorCodes
    {
        public const string InsufficientFunds ="INSUFFICIENT_FUNDS";
        public const string FrozenAccount ="BANK_ACCOUNT_FROZEN";
    }
}