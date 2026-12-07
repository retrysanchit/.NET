using System;
class RightAngleInverse
{
  static void Main(string[] args)
  {
    int n;

    Console.Write("number bhan: ");
    n = Convert.ToInt32(Console.ReadLine());

    // Space Part
    for (int i = n; i > 0; i--)
    {
      for (int j = 0; j < i; j++)
      {
        Console.Write("# ");
      }

      // First Right Angle Part
      for (int j = 0; j <= i; j++)
      {
        for (int k = 0; k < j; k++)
        {
          Console.Write("* ");
        }
      }

      Console.Write("\n");
    }
  }
}