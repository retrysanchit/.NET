using System;

class DecisionProgram
{
  static void Main(string[] args)
  {
    Console.Write("Aafno age bhana: ");
    int userAge = Convert.ToInt32(Console.ReadLine());

    // if statement
    if (userAge >= 18)
      Console.WriteLine("timi aba adult bhayeu.");
    else{
      Console.WriteLine("Timro ta age nai chhoto cha, aba feri try gar.");
      return;
      }

    Console.Write("Timi sanga ID chha? (Y/N): ");
    bool hasID = false;

    string hasIDInput = Console.ReadLine();

    if (hasIDInput.ToUpper().Equals("Y",StringComparison.OrdinalIgnoreCase))
      hasID = true;
    else if (hasIDInput.ToUpper().Equals("N",StringComparison.OrdinalIgnoreCase))
      hasID = false;
    else
    {
      Console.WriteLine("Dherai janne bhako, aba feri try gar.");
      return;
    }


    if (userAge >= 18)
    {
      if (hasID)
      {
        Console.WriteLine("Aba timi bhitra jana sakchau.");
      }
      else
      {
        Console.WriteLine("ID chaiyo, aba feri try gar.");
      }
    }
    else
    {
      Console.WriteLine("ID chaina, aba feri try gar.");
    }
  }
}