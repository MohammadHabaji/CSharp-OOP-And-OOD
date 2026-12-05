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
            Console.WriteLine($"Balance: ${account.Balance}");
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
    public string? AccountNo { get; }

    public decimal Balance
    {
        get;
        private set
        {
            if(value <= 0) 
            { 
                throw new ArgumentException("Amount must be greater than zero"); 
            } 
            field = value;
        }
    }
    public BankAccount(string accountNo, decimal balance)
    {
        AccountNo = accountNo;
        Balance = balance;
    }



    public void Deposit(decimal amount)
    {
        if(amount <= 0) 
        { 
            throw new ArgumentException("Deposit amount must be greater than zero"); 
        } 
        
        Balance += amount; 
    }

    public void Withdraw(decimal amount)
    {  
        if(amount <= 0) 
        { 
            throw new ArgumentException("Deposit amount must be greater than zero"); 
        }

        if(amount > Balance)
        {
            throw new InvalidOperationException("Insufficient Balance");
        }
        
        Balance -= amount;
    }
}

