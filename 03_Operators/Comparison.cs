// Topic: Operators and their types
using System;

class Program
{
  static void Main(string[] args)
  {
    int a = 10;
    int b = 20;

    // Comparison Operators // Output
    Console.WriteLine($"Equal: {a == b}"); // False
    Console.WriteLine($"Not Equal: {a != b}"); // True
    Console.WriteLine($"Greater Than: {a > b}"); // False
    Console.WriteLine($"Less Than: {a < b}"); // True
    Console.WriteLine($"Greater Than or Equal To: {a >= b}"); // False
    Console.WriteLine($"Less Than or Equal To: {a <= b}"); // False(I thought it was AND operaiton): True (but it was OR operation)
  }
}