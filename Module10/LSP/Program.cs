﻿var withdrawableAccounts = new List<WithdrawableAccount>
{
    new CheckingAccount("Checking", 2000),
    new SavingAccount("Saving", 2000),
};

foreach (var account in withdrawableAccounts)
{
    Console.WriteLine($"Processing {account.Name}");

    account.Deposit(100);
    account.Withdraw(500);
}

var depositOnlyAccount = new List<Account>
{
    new FixedDepositAccount("FD", 2000)
};

foreach (var account in depositOnlyAccount)
{
    Console.WriteLine($"Processing {account.Name}");
    account.Deposit(100);
}

abstract class Account
{
    public string Name { get; }
    public decimal Balance { get; protected set; }

    protected Account(string name, decimal balance)
    {
        Name = name;
        Balance = balance;
    }

    public abstract void Deposit(decimal amount);
}

abstract class WithdrawableAccount : Account
{
    protected WithdrawableAccount(string name, decimal balance)
    : base(name, balance)
    {

    }

    public abstract void Withdraw(decimal amount);
}

class CheckingAccount : WithdrawableAccount
{
    public CheckingAccount(string name, decimal balance)
        : base(name, balance)
    {
    }

    public override void Deposit(decimal amount)
    {
        Balance += amount;
    }

    public override void Withdraw(decimal amount)
    {
        Balance -= amount;
    }
}

class SavingAccount : WithdrawableAccount
{
    public SavingAccount(string name, decimal balance)
        : base(name, balance)
    {
    }

    public override void Deposit(decimal amount)
    {
        Balance += amount;
    }

    public override void Withdraw(decimal amount)
    {
        Balance -= amount;
    }
}

class FixedDepositAccount : Account
{
    public FixedDepositAccount(string name, decimal balance)
        : base(name, balance)
    {
    }

    public override void Deposit(decimal amount)
    {
        Balance += amount;
    }
}