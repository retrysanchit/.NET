using System;

class Sum
{
  static void Main(string[] args)
  {
    Console.Write("#1 ke lekhne bhan: ");
    int num1 = Convert.ToInt32(Console.ReadLine());
    
    Console.Write("#2 ke lekhne bhan: ");
    int num2 = Convert.ToInt32(Console.ReadLine());

    Console.WriteLine($">> {num1} ra {num2} lai jodda {num1+num2} hunxa.");
  }
}