using Microsoft.VisualBasic.CompilerServices;
using System;
class Account
{
    public string AccountHolder;
    public double Balance;

    public Account (string accountHolder, double balance) // Constructor
    {
        AccountHolder= accountHolder;
        Balance = balance;
    }


    public virtual void Withdraw(double amount) // Virtual method to be overridden in derived classes
    {
        if (Balance >= amount)
        {
            Balance -= amount;
            Console.WriteLine($"Withdrawal of {amount} successful. New Balance : {Balance}");
        }
        else
        {
            Console.WriteLine($"Insufficient funds for withdrawal. amount {amount}");
        }
    }

    public void Deposit (double amount ) // Non-virtual method
    {
        Balance += amount;
        Console.WriteLine($"Deposit of {amount} successful. New Balance : {Balance}");
    }

    public void ShowBalance ()
    {
        Console.WriteLine($"Account Holder: {AccountHolder}, Balance: {Balance}");
    }

}

class SavingsAccount : Account
{
    public SavingsAccount(string accountHolder, double balance)
        :base (accountHolder, balance) // Call base class constructor
    {
    }
    public override void Withdraw(double amount)
    {
        if (Balance - amount >= 100)
        {
            Balance -= amount;
            Console.WriteLine($"withdrawal of amount {amount} is successful. New Balance : {Balance}");
        }
        else
        {
             Console.WriteLine("Withdrawal denied. Minimum balance of 100 must be maintained.");
        }
    }
}

class CurrentAccount : Account
{
    public CurrentAccount (string accountholder, double balance)
        :base (accountholder, balance) // Call base class constructor
    {
    }

    public override void Withdraw(double amount)
    {
        Balance -= amount;
        Console.WriteLine($"Withdrawal of {amount} successful. New Balance : {Balance}");
    }
}

class Transaction
{
    public void Deposit (double amount )
    {
        Console.WriteLine($"Deposit of {amount} has been done.");
    }

    public void Deposit (double amount, string accountType)
    {
        Console.WriteLine($"Deposit of {amount} has been done to {accountType} account.");
    }
    public void Deposit (double amount, string accountType, bool isValid)
    {
        Console.WriteLine($"Deposit of {amount} has been done to {accountType} account of {isValid}.");
    }
}

class Program
{
    static void Main()
    {
        Account acc;

        acc = new SavingsAccount("Syed", 50);
        acc.Withdraw(10);


        Console.WriteLine("--------------");


        acc = new CurrentAccount("Syed Meesam", 80);
        acc.Withdraw(20);


        Console.WriteLine("--------------");

        Transaction transaction = new Transaction();

        transaction.Deposit(100);
        transaction.Deposit(200, "Savings");
        transaction.Deposit(300, "Current", true);
    }
}