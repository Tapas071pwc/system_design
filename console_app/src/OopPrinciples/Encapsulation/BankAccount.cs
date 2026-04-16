
using System.Diagnostics.CodeAnalysis;

public class BankAccount
    {
        private decimal balance {get; set;} =0;
        string name ="" ;
        public BankAccount(decimal balance , string name)
            {
                Deposit(balance);
                this.name = name; 
            }
        public void Greet()
        {
            Console.WriteLine("welcome to abc bank");
            Console.WriteLine("Your bank name is " + name);
            Console.WriteLine("You have "+balance + " amount of balance in your account");
        }
        public decimal GetBalance()
    {
        return balance;
    }

    public void Deposit(decimal amount)
    {
        if(amount <= 0)
        {
            throw new ArgumentException("amount should be greater than zero");
        }
        balance += amount;

    }
     public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            throw new ArgumentException("Withdrawal amount must be positive");
        }

        if(amount > balance)
        {
            throw new ArgumentException("insufficient balance");
        }
        balance -= amount;
    } 
    }
