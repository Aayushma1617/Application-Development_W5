namespace workshop5;

public class encapsulation
{
    private string accountNumber;
    private double balance;

    public encapsulation(string accountNumber, double initialBalance)
    {
        this.accountNumber = accountNumber;
        Balance = initialBalance;
    }

    public string AccountNumber
    {
        get { return accountNumber; }
    }

    public double Balance
    {
        get { return balance; }
        private set
        {
            if (value > 0)
                balance = value;
            else
                Console.WriteLine("Balance cannot be negative or zero.");
        }
    }

    public void Deposit(double amount)
    {
        if (amount > 0)
        {
            Balance += amount;
            Console.WriteLine($"Deposited: {amount}");
        }
        else
        {
            Console.WriteLine("Deposit amount must be greater than 0.");
        }
    }

    public void Withdraw(double amount)
    {
        if (amount <= 0)
            Console.WriteLine("Withdraw amount must be greater than 0.");
        else if (amount >= balance)
            Console.WriteLine("Insufficient balance.");
        else
        {
            Balance -= amount;
            Console.WriteLine($"Withdrawn: {amount}");
        }
    }
}