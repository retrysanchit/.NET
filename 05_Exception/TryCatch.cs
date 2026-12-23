using System;

class TryCatch
{
  static void Main(string[] args)
  {
    try
    {
      int a = 10;
    int b = 0;

    int result = a/b;

    Console.WriteLine(result);
    }
    catch (DivideByZeroException)
    {
      // e.Message("zero le divide garna mildaina");
      Console.WriteLine("zero le divide garna mildaina");
    }
  }
}