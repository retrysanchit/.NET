// enter your name

using System;

class Test
{
  static void Main(string[] args)
  {
    Console.Write("Enter Your Name:\n>> ");

    string input = Console.ReadLine();
    //TODO: find type of  
    Type inputKoType = input.GetType();
    
    Console.WriteLine($"\nI can predit your name is \'{input}\'. Haha input ko datatype {inputKoType} ho.\n");
  }
}