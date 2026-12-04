using System;

class Implishit
{
  static void Main(string[] args)
  {
    int myInt = 143;
    Console.WriteLine($"{myInt} : {myInt.GetType()}");

    long my_long = myInt;
    Console.WriteLine($"{my_long} : {my_long.GetType()}");

    double my_double = my_long;
    Console.WriteLine($"{my_double} : {my_double.GetType()}");

    float my_float = myInt;
    Console.WriteLine($"{my_float} : {my_float.GetType()}");

  }
}