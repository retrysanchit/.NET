using System;

class TryCatchEnglishInput
{
  static void Main(string[] args)
  {
    string input = Console.ReadLine();
    try
    {
      int number = Convert.ToInt32(input);

      Console.WriteLine($"timro lekheko number: {number}");
    }
    catch (FormatException)
    {
      // e.Message("zero le divide garna mildaina");
      Console.WriteLine("number matra lekhna milxa.");
    }
  }
}