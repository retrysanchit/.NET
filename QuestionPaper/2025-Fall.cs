/* 
QUESTION: 2025 Fall
TASK: Create a class Employee with private fields: name (string), salary (double).
 - Create Properties Name and Salary
 - Ensure Salary cannot be negative 
*/

using System;

class Employee
{
  private string name;
  private double salary;

  public string Name
  {
    get { return this.name; }
    set
    {
      if (value.Trim() == "")
        throw new Exception("Name field required");
      else
        this.name = value;
    }

  }

  public double Salary
  {
    get { return this.salary; }
    set
    {
      if (value >= 0)
        this.salary += value;
      else
        throw new Exception("Salary cannot be in negative.");
    }
  }
}

class Program
{
  static void Main(string[] args)
  {
    Employee empOne = new Employee();
    empOne.Name = "Sanchit";
    empOne.Salary = 150;

    Employee empTwo = new Employee();
    empTwo.Name = "Shital";
    empTwo.Salary = 200;

    Employee empThree = new Employee();
    empThree.Name = "Sashi";
    empThree.Salary = 99;

    // Output
    Console.WriteLine("=== OUTPUT ===");
    Console.WriteLine($"{empOne.Name} has Rs. {empOne.Salary} salary.");
    Console.WriteLine($"{empThree.Name} has Rs. {empThree.Salary} salary.");
    Console.WriteLine($"{empTwo.Name} has Rs. {empTwo.Salary} salary.");

  }
}

