using System;

class Program
{
  static void Main(string[] args)
  {
    int n;
    Console.Write("Number bhan: ");
    n = Convert.ToInt32(Console.ReadLine());

    for (int i = 0; i < n; i++)
    {
      for (int j = 0; j < n; j++)
      {
        Console.Write("* ");
      }
      Console.Write("\n");
    }
  }
}