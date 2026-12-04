// Topic: Operators and their types
using System;

class Program
{
  static void Main(string[] args)
  {
    // Logical Operators
    bool x = true;
    bool y = false;

    Console.WriteLine($"Logical AND: {x && y}"); // both must true: False
    Console.WriteLine($"Logical OR: {x || y}"); // one is true: True
    Console.WriteLine($"Logical NOT: {!x}"); // opposite of true: False

  }
}