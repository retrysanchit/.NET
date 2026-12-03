using System;

class Student
{
  string name;
  public static int count = 0;

  public Student(string name)
  {
    this.name = name;
    count++;
  }

  public void display()
  {
    string college = "NCIT";
    Console.WriteLine($"Timro name \'{name}\' ho ra ahile \'{count}\' bhako xa. ke timi \'{college}\' ma padhxau ???");
  }
}
class Program
{
  static void Main(string[] args)
  {
    Student s1 = new Student("Sanchit");
    s1.display();
    
    Student s2 = new Student("Sashi");
    s2.display();

    Console.WriteLine($"Ahile samma {Student.count} jana student exist bhaye.");
  }
}