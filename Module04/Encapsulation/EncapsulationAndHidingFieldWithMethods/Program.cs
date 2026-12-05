using System.Linq.Expressions;

var account = new BankAccount("ACC1", 10000m);

while(true)
{
    Console.Clear(); // clear the screen

    Console.WriteLine("1. Deposit");
    Console.WriteLine("2. Withdraw");
    Console.WriteLine("3. Check Balance");
    Console.WriteLine("4. Exit");

    var choice = Console.ReadLine();

    string? userInputAmount;

    switch(choice)
    {
        case "1": 
            Console.WriteLine("-------------- Deposit ------------------");
            Console.Write("Deposit amount: $");
            userInputAmount = Console.ReadLine();

            if(!decimal.TryParse(userInputAmount, out var depositAmount)) 
            { 
                Console.WriteLine("Invalid amount"); 
            } 

            try
            {
                account.Deposit(depositAmount);
            }
            catch(Exception ex)
            {
                Console.WriteLine($"Deposit failed {ex.Message}");
            }
            
        break;
        case "2": 
            Console.WriteLine("-------------- Withdraw ------------------");
            Console.Write("Withdraw amount: $");
            userInputAmount = Console.ReadLine();

            if(!decimal.TryParse(userInputAmount, out var withdrawAmount))
            {
                Console.WriteLine("Invalid amount");
            }
            try
            {
                account.Withdraw(withdrawAmount);
            }
            catch(Exception ex)
            { 
                Console.WriteLine($"Withdraw failed {ex.Message}");

            }
        break;
        case "3": 
            Console.WriteLine("-------------- Balance check ------------------");
            Console.WriteLine($"Balance: ${account.GetBalance()}");
        break;
        case "4": 
        return;
        default:
            Console.WriteLine("Invalid choice");
            break;
    }
    Console.Write("Press any key to return to main menu");
    Console.ReadKey();
}

class BankAccount
{
    private string? _accountNo;
    private decimal _balance;

    public BankAccount(string accountNo, decimal balance)
    {
        _accountNo = accountNo;
        _balance = balance;
    }

    public decimal GetBalance()
    {
        return _balance;
    }

    public string? GetAccountNo()
    {
        return _accountNo;
    }

    public void Deposit(decimal amount)
    {
        if(amount <= 0) 
        { 
            throw new ArgumentException("Deposit amount must be greater than zero"); 
        } 
        
        _balance += amount; 
    }

    public void Withdraw(decimal amount)
    {
        if(amount <= 0)
        {
            throw new ArgumentException("Withdraw amount must be greater than zero");
        }
        
        
        if(amount > _balance)
        {
            throw new InvalidOperationException("Insufficient Balance");
        }
        
        _balance -= amount;
    }
}

