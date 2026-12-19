using System;

class Animal
{
  public void sound()
  {
    Console.WriteLine("Animal makes the sound");
  }
}

class Dog:Animal
{

  void sound()
  {
    Console.WriteLine("Dog is Barking");
  }
}

class Program
{
  static void Main(string[] args)
  {
    Animal animal = new Animal();
    animal.sound();
  }
}