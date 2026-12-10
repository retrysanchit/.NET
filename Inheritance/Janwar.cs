namespace Inheritance
{
  class Animal
  {
    public Animal()
    {
      System.Console.WriteLine("PARENT: Animal ke ho ra? euta movie jun nepal ma ban bhako thiyo");
    }
  }

  class Dog : Animal
  {
    public Dog()
    {
      System.Console.WriteLine("CHILD: Dog is dogesh bhai.");
    }
  }

  class Billi : Dog
  {
    public Billi():base()
    {
      System.Console.WriteLine("Baby CHILD: Billi doing meow");
    }
  }
  class Janwar
  {
    static void Main(string[] args)
    {
      // Dog wolfie = new Dog();
      Billi janu = new Billi();
    }
  }
}