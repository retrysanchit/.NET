using System;

namespace Inheritance
{
  class Car
  {
    public void display(string info)
    {
      Console.WriteLine($"Parent: Your car info is: {info}");
      return;
    }

  }
  class BMW : Car
  {
    string model = "m3 competition";

    string Model
    {
      get { return model; }
    }

    public void favCar()
    {
      Console.WriteLine($"Child: Your fav car is {model}");
      return;
    }

  }


  class SimpleInheritance
  {
    static void Main(string[] args)
    {
      Car car1 = new Car();
      car1.display("Porsche 911 GT3RS");

      BMW car2 = new BMW();
      car2.display("BMW M5 Competition");
      car2.favCar();
    }
  }
}