using System;

class Bank
{
  private int balance;

  public int Balance
  {
    get
    {
      return this.balance;
    }

    set
    {
      if (value > 0)
      {
        this.balance += value;
      }
    }
  }
}

class Encap
{
  static void Main(string[] args)
  {
    Bank sanchit = new Bank();
    sanchit.Balance = 100000;
    Console.WriteLine($"sanchit ko balance \'{sanchit.Balance}\' chha.");
  }
}