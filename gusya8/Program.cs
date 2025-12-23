using System;

class Program
{
    static void Main(string[] args)
    {
        BankCard card = new BankCard();
        card.Deposit(1000);
        card.Withdraw(300);

        Console.WriteLine(card.GetBalance());
    }
}

class BankCard
{
    private decimal balance;

    public void Deposit(decimal amount)
    {
        if (amount > 0)
            balance += amount;
    }

    public bool Withdraw(decimal amount)
    {
        if (amount <= balance)
        {
            balance -= amount;
            return true;
        }
        return false;
    }

    public decimal GetBalance()
    {
        return balance;
    }
}
