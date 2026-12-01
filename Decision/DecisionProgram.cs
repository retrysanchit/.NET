using System;

class DecisionProgram
{
  static void Main(string[] args)
  {
        // if statement
        int userAge = Convert.ToInt32(Console.ReadLine());

        if (userAge >= 18)
        {
            Console.WriteLine("timi aba adult bhayeu");
        } else
        {
          Console.WriteLine("Condition fail bhayo");
        }

        Console.WriteLine("Do you have ID? (Y/N): ");
        bool hasID = false;
        
        string hasIDInput = Convert.ToBoolean(Console.Read());
        if (hasIDInput == "Y" | "y")

        

        if (userAge >= 18)
        {
            if (hasID)
            {
                Console.WriteLine("Entry allowed.");
            }
            else
            {
                Console.WriteLine("ID required.");
            }
        }
        else
        {
            Console.WriteLine("Entry denied.");
        }
  }
}