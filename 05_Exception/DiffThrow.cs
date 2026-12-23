using System;

class DiffThrow
{
  static void Main()
  {
    try
    {
      A();
    }
    catch (Exception e)
    {
      Console.WriteLine("ERROR: in Main");
      Console.WriteLine(e.Message);
      Console.WriteLine(e.StackTrace);
    }

  }

  static void A()
  {
    B();
  }

  static void B()
  {
    try
    {
      // C();
      int a = 2/0;
    }
    catch (Exception e)
    {
      Console.WriteLine("LOG: error in method B");
      throw e;
    }
  }

  static void C()
  {
    throw new Exception("Something gone wrong bro");
  }
}