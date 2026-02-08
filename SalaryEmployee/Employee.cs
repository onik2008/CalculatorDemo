using System;
class Employee
{
    private string name;
    private string number;
    private double salary;

    public string Name
    {
        get { return name; }
        set { name = value; }
    }

    public string Number
    {
        get { return number; }
        set { number = value; }
    }

    public double Salary
    {
        get { return salary; }
        set
        {
            if (value > 0)
                salary = value;
            else
                salary = 0;
        }
    }

    public double PF => salary * 0.12;
    public double HRA => salary * 0.20;
    public double DA => salary * 0.15;
    public double GrossSalary => salary + PF + HRA + DA;
    public double NetSalary => GrossSalary - PF;

    public void AcceptDetails()
    {
        Console.Write("Enter Name: ");
        Name = Console.ReadLine();

        Console.Write("Enter Number: ");
        Number = Console.ReadLine();

        Console.Write("Enter Salary: ");
        Salary = Convert.ToDouble(Console.ReadLine());
    }

    public void DisplayDetails()
    {
        Console.WriteLine($"Employee Number: {Number}");
        Console.WriteLine($"Employee Name: {Name}");
        Console.WriteLine($"Employee Basic Salary: {Salary}");
        Console.WriteLine($"Employee Gross Salary: {GrossSalary}");
        Console.WriteLine($"Employee Net Salary: {NetSalary}");
    }
}
