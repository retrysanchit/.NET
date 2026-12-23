using System;

class TryCatchFinally
{
  static void Main(string[] args)
  {
    // int[] arr = { 1, 2, 3 };
    int age = 3;

    try
    {
      // Console.WriteLine(arr[5]);

      if (age < 5)
      {
        throw new Exception("age sano xa, U legal no");
      }
    }
    catch (Exception e)
    {
      Console.WriteLine("Exception: " + e.Message);
    }
    finally
    {
      Console.WriteLine("Finally: This will runs again.");
    }
  }
}