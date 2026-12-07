using System;
class RightAngleInverseRight
{
  static void Main(string[] args)
  {
    int n;

    Console.Write("number bhan: ");
    n = Convert.ToInt32(Console.ReadLine());

    for (int i = n; i > 0; i--)
    {
      for (int j = 0; j < i; j++)
      {
        Console.Write("* ");
      }
      Console.Write("\n");
    }
  }
}