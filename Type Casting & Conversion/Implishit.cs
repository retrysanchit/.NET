using System;

class Implishit
{
  static void Main(string[] args)
  {
    int before_number = 143;
    Console.WriteLine($"{before_number} : {before_number.GetType()}");

    string manual_string_explicshit = Convert.ToString(before_number);
    Console.WriteLine($"{manual_string_explicshit} : {manual_string_explicshit.GetType()}");

    int from_string_to_int = int.Parse(manual_string_explicshit);
    Console.WriteLine($"{from_string_to_int} : {from_string_to_int.GetType()}");

  }
}