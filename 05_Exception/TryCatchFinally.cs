using System;

class TryCatchFinally
{
  static void Main(string[] args)
  {
    int[] arr = { 1, 2, 3 };

    try
    {
      Console.WriteLine(arr[5]);
    }
    catch (IndexOutOfRangeException)
    {
      // Console.Write("Invalid Index");
      throw new Exception("Invalid Index Finding, dhanga le code lekh");
    }
    finally
    {
      Console.WriteLine("This will runs again.");
    }
  }
}