using System;

class Bank
{
  public int balance;
}

class Problem
{
  static void Main(string[] args)
  {
    Bank sanchit = new Bank();

    sanchit.balance = 1000000;

    Console.WriteLine($"sanchit ko balance {sanchit.balance}");
  }
}