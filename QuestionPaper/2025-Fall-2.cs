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
    string priceAsString = Console.ReadLine();
    double price = Convert.ToInt32(priceAsString);
    double discountPrice = price;

    // apply discuont
    if (price >= 1000)
      discountPrice = price - (price * 0.1);
    else if (price >= 500)
      discountPrice = price - (price * 0.05);
    else if (price < 500 && price >= 0)
      discountPrice = price * 0;

    Console.WriteLine($"Your bill will be Rs. {(price - discountPrice):F2} with Rs. {discountPrice:F2} OFF");
  }
}