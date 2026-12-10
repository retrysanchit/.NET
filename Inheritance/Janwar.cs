namespace Inheritance
{
  class Animal: Dog
  {
    public Animal()
    {
      System.Console.WriteLine("PARENT: Animal ke ho ra? euta movie jun nepal ma ban bhako thiyo");
    }
  }

  class Dog
  {
    public Dog()
    {
      System.Console.WriteLine("CHILD: Dog is dogesh bhai.");
    }
  }

  class Billi : Animal
  {
    public Billi():base() // NOTE: This is just for the tech way to tell that call the base class as well.  With or without base class calling the output is same in both way. The 'base()' actually wants to call the base class main like the reallly root.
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