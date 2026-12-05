
var account = new BankAccount
{
    AccountNo = "ACC1",
    Balance = 1000m
};


account.AccountNo = "ACC2";
account.Balance = 2000m;

class BankAccount
{
    public string? AccountNo { get; set; }

    public decimal Balance { get; set; }
}
