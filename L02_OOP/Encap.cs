using System;

class Bank
{
  private int balance;

  public int GetBalance()
  {
    return this.balance;
  }

  public void Deposit(int amount)
  {
    if (amount > 0)
    {
      this.balance += amount;
    }
    return;
  }
}

class Encap
{
  static void Main(string[] args)
  {
    Bank sanchit = new Bank();
    sanchit.Deposit(100000);
    Console.WriteLine($"sanchit ko balance {sanchit.GetBalance()}");
  }
}