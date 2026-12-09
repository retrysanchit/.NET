using System;

class Bank
{
  private int balance;

  public int Balance // name must be same! no exception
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
      } else
      {
        throw new Exception("values 0 bhanda kam hunna, dhanga le rakh.");
      }
    }
  }
}

class Encap
{
  static void Main(string[] args)
  {
    Bank sanchit = new Bank();
    sanchit.Balance = -18;
    Console.WriteLine($"sanchit ko balance \'{sanchit.Balance}\' chha.");
  }
}