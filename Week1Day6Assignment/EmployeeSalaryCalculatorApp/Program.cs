using System;
namespace EmployeeApp
{
    class Program
    {
        public static void Main(string[] args)
        {
            int n = Convert.ToInt32(Console.ReadLine());
            if (n <= 0)
            {
                Console.WriteLine("Please enter a valid positive integer.");
                return;
            }
            Console.WriteLine("Salaries of the employees:");
            for (int i = 0; i < n; i++)
            {
                string s = (Console.ReadLine()).ToLower();
                if (s == "fulltimeemployee")
                {
                    Employee emp = new FullTimeEmployee();
                    emp.HourlyRate = Convert.ToDouble(Console.ReadLine());
                    emp.HoursWorked = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine($"Salary of Employee {i + 1} (FullTimeEmployee) : {emp.CalculateSalary()}");
                }
                else if (s == "parttimeemployee")
                {
                    Employee emp = new PartTimeEmployee();
                    emp.HourlyRate = Convert.ToDouble(Console.ReadLine());
                    emp.HoursWorked = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine($"Salary of Employee {i + 1} (PartTimeEmployee): {emp.CalculateSalary()}");
                }
                else if (s == "intern")
                {
                    Employee emp = new Intern();
                    emp.HourlyRate = Convert.ToDouble(Console.ReadLine());
                    emp.HoursWorked = Convert.ToDouble(Console.ReadLine());
                    Console.WriteLine($"Salary of Employee {i + 1} (Intern): {emp.CalculateSalary()}");
                }
            }
        }
    }
}