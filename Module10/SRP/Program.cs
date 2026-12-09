var account = new Account("Mohammad", "Mohammad@localhost", 1000);
var emailService = new EmailService();

account.Withdraw(200);
emailService.SendActivityEmail(account, " Successful Withdrawal of $200");
account.Deposit(500);
emailService.SendActivityEmail(account, " Successful Deposit of $500");

class Account
{

    public string Name { get; }
    public string Email { get; }
    public decimal Balance { get; private set; }

    public Account(string name, string email, decimal balance)
    {
        Name = name;
        Email = email;
        Balance = balance;
    }
    public void Deposit(decimal amount)
    {
        if (amount < 0)
        {
            throw new ArgumentException("Deposit amount cannot be negative");
        }
        Balance += amount;

    }
    public void Withdraw(decimal amount)
    {
        if (Balance < amount)
        {
            throw new ArgumentException("OVERDRAFT when trying to withdraw");
        }

        Balance -= amount;
    }


   
}
class EmailService
{
    public void SendActivityEmail(Account account, string Message)
    {
        Console.WriteLine(
         $"\n\n\t\t To: {account.Email}" +
         $"\n\t\t Subject: Fake Bank Account Activity" +
         $"\n\n\t\t Dear {account.Name}," +
         $"\n\n\t\t\t A recent activity on your account occures at {DateTime.Now.ToString("yyyy-MM-dd hh:mm")}" +
         "\n\t\t\t\t ===> {0}" +
         $"\n\n\t\t Thank You,\n\t\t Fake Bank." +
         $"\n\n\t\t--------------------------- ", Message);
}
}

