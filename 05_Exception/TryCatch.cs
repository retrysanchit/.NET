using System;

class TryCatch
{
  static void Main(string[] args)
  {
    try
    {
      int a = 10;
      int b = 0;

      int result = a / b;

      Console.WriteLine(result);
    }
    catch (Exception)
    {
      // e.Message("zero le divide garna mildaina");
      Console.WriteLine("Devide: zero le divide garna mildaina");
    }
    catch (DivideByZeroException) 
    {
      Console.WriteLine("Exception: zero le divide garna mildaina");

    }
    {

    }
  }
}