namespace Bank_System;

public class Account
{
    public string AccountNumber { get; set; }
    public string Currency { get; set; }
    
    private double balance;

    public double Balance
    {
        get;
        private set
        {
            if (value < 0)
                throw new ArgumentException("Balance must not be negative");

            field = value;
        }
    }

    public Account(string accountNumber, string currency, double balance)
    {
        if (accountNumber.Length != 22)
            throw new ArgumentException("Account number must be exactly 22 characters long");

        if (currency.Length != 3)
            throw new ArgumentException("Currency must be exactly 3 characters long");

        AccountNumber = accountNumber;
        Currency = currency;
        Balance = balance;
    }

    public void Deposit(double amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Deposit amount must be positive");

        Balance += amount;
    }

    public void Withdraw(double amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Withdraw amount must be positive");

        if (amount > Balance)
            throw new InvalidOperationException("Insufficient funds");

        Balance -= amount;
    }

    public void Transfer(Account otherAccount, double amount)
    {
        if (Currency != otherAccount.Currency)
            throw new InvalidOperationException("Currencies do not match");

        Withdraw(amount);
        otherAccount.Deposit(amount);
    }
}

public class Client
{
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public string PersonalNumber { get; set; }
    public Account Account { get; set; }

    public Client(string firstName, string lastName, string personalNumber, Account account)
    {
        if (personalNumber.Length != 11)
            throw new ArgumentException("Personal number must be exactly 11 characters long");

        FirstName = firstName;
        LastName = lastName;
        PersonalNumber = personalNumber;
        Account = account;
    }

    public void PrintClientInfo()
    {
        Console.WriteLine($"User {FirstName} {LastName}, personal ID: {PersonalNumber}, balance: {Account.Balance} {Account.Currency}");
    }
}

class Program
{
    static void Main(string[] args)
    {
        Client giorgi = new Client("Giorgi", "Nizharadze", "57001001567",
            new Account("GE29TB1234567890123456", "GEL", 5000));

        Client nino = new Client("Nino", "Kapanadze", "01002054321",
            new Account("GE45BG6543210987654321", "GEL", 200));

        giorgi.Account.Deposit(500);
        giorgi.Account.Withdraw(100);
        giorgi.Account.Transfer(nino.Account, 1000);

        giorgi.PrintClientInfo();
        nino.PrintClientInfo();
    }
}
