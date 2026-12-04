// Topic: Operators and their types
using System;

class Program
{
  static void Main(string[] args)
  {
    int a = 10;
    int b = 20;

    // Arithmetic Operators
    Console.WriteLine($"Addition: {a + b}"); // 30
    Console.WriteLine($"Subtraction: {a - b}"); // -10
    Console.WriteLine($"Multiplication: {a * b}"); // 200
    Console.WriteLine($"Division: {a / b}"); // 0.5 but because its in integer float value will be neglect
    Console.WriteLine($"Modulus: {a % b}"); // 10
  }
}