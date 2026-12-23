/* 
QUESTION: 2025 Fall - 2a
TASK: Create a class Employee with private fields: name (string), salary (double).
 - Create Properties Name and Salary
 - Ensure Salary cannot be negative 
*/

using System;

class Employee
{
  private string name = "";
  private double salary;

  public string Name
  {
    get { return name; }
    set { name = value; }
  }

  public double Salary
  {
    get { return salary; }
    set
    {
      if (value >= 0)
        salary = value;
      else
        throw new Exception("Salary cannot be in negative.");
    }
  }
}

class Program
{
  static void Main(string[] args)
  {
    Employee emp = new Employee();
    emp.Name = "Sanchit";
    emp.Salary = 150;

    Console.WriteLine($"{emp.Name} has Rs. {emp.Salary} salary.");

  }
}

