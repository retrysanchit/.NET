using System;

class Program
{
  static void Main(string[] args)
  {
    int @class = 25;
    Console.WriteLine("1. Artificial movie is coming at {0}th December!",@class);
    Console.WriteLine("2. Artificial movie is coming at " + @class +  "th December!");
    Console.WriteLine($"3. Artificial movie is coming at {@class}th December!");
  }
}