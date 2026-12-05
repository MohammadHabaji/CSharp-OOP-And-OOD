var customer1 =new Customer
{
    CustomerName= "Mohammad"
};
customer1[0]=new BankAccount("Acc1",10000);
customer1[1]=new BankAccount("Acc2",20000);
customer1[2]=new BankAccount("Acc3",30000);

System.Console.WriteLine($"Customer : {customer1.CustomerName} default account is {customer1[0].GetAccountInfo()}");

System.Console.WriteLine("All Customer Account");

customer1.PrintAccounts();
class Customer
{
    public const int MaxAccount=3;
    public string? CustomerName{get;set;}
    BankAccount[] accounts= new BankAccount[Customer.MaxAccount];

    public BankAccount this[int index]
    {
        get
        {
            ValidateAccountIdex(index);

                return accounts[index];

        }
        set
        {
               ValidateAccountIdex(index);
                accounts[index]=value;

        }
    }

    private void ValidateAccountIdex(int index)
    {
             if(index <0 || index >= accounts.Length)
            {
                throw new IndexOutOfRangeException($"Invalid Index: {index}");
            }
    }

    public void PrintAccounts()
    {
        System.Console.WriteLine($"{CustomerName} Account");

        for (int i =0; i < accounts.Length; i++)
        {
            if(accounts[i] != null)
            {
                System.Console.WriteLine(accounts[i].GetAccountInfo());
            }
            else
            {
                System.Console.WriteLine($"Account at position {i} is empty");
            }
        }

    }

}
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