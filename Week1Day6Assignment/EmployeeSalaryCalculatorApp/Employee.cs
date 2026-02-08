using System;

namespace EmployeeApp
{
    public class Employee
    {
        public double HourlyRate {get; set;}
        public double HoursWorked {get; set;}
        public virtual double CalculateSalary()
        {
            return HourlyRate * HoursWorked;
        }
    }
    public class FullTimeEmployee : Employee
    {
        public override double CalculateSalary()
        {
            return HourlyRate * HoursWorked  ;
        }
    }
    public class PartTimeEmployee : Employee
    {
        public override double CalculateSalary()
        {
            return HourlyRate * HoursWorked * 0.8;
        }
    }
    public class Intern : Employee
    {
        public override double CalculateSalary()
        {
            return HourlyRate * HoursWorked * 0.6;
        }

    }
}