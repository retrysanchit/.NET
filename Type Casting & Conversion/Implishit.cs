using System;
using static EasyMethod;

class EasyMethod
{
  public static void print(string input)
  {
    Console.Write(input);
  }
}

class Implishit
{
  static void Main(string[] args)
  {
    int before_number = 143;
    print(before_number.GetType());

    string manual_string_explicshit = beforeNumber;
    print(manual_string_explicshit.GetType());
  }
}