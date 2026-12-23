/* 
QUESTION: 2025 Fall - 2b/OR
TASK: Write a program to take the price of an item from the user. Apply discount using
 - Price >= 1000 -> 10% OFF
 - Price >= 500 -> 5% OFF
 - Price < 500 -> 0% OFF
*/

using System;

class Program
{
  static void Main(string[] args)
  {
    // price from user
    Console.Write("Enter the price: ");
    double price = Convert.ToDouble(Console.ReadLine());
    double discountAmount = 0;

    // apply discuont
    if (price < 0)
    {
      Console.WriteLine("Invalid price.");
      return;
    }
    else if (price >= 1000)
      discountAmount = price * 0.10;
    else if (price >= 500)
      discountAmount = price * 0.05;

    double finalPrice = price - discountAmount;

    Console.WriteLine($"Discount: Rs. {discountAmount:F2}");
    Console.WriteLine($"Final Price: Rs. {finalPrice:F2}");
  }
}