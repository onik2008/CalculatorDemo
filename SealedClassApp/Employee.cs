using System;
public class Employee
{
    protected int Eid, Eage;
    protected string Ename, Eaddress;
    protected float Salary;

    public virtual void GetEmployeeData()
    {
        Console.WriteLine("ENTER EMPLOYEE DETAILS:");
        Console.WriteLine("ENTER THE ID");
        Eid = int.Parse(Console.ReadLine());
        Console.WriteLine("ENTER THE NAME");
        Ename = Console.ReadLine();
        Console.WriteLine("ENTER THE ADDRESS");
        Eaddress = Console.ReadLine();
        Console.WriteLine("ENTER THE AGE");
        Eage = int.Parse(Console.ReadLine());
        Console.WriteLine("ENTER THE Salary");
        Salary = float.Parse(Console.ReadLine());
    }
    public virtual void DisplayEmployeeData()
    {
        Console.WriteLine("\nEMPLOEE DETAILS ARE:");
        Console.WriteLine("EMPLOYEE ID IS: " + Eid);
        Console.WriteLine("EMPLOYEE NAME IS: " + Ename);
        Console.WriteLine("EMPLOYEE ADDRESS IS:" + Eaddress);
        Console.WriteLine("EMPLOYEE AGE IS : " + Eage);
    }
    public void CalculateSalary()
    {
        Console.WriteLine("EMPLOYEE Salary IS : " + Salary);
    }
}
public sealed class Manager : Employee
{
    double Bonus, CA;
    public override void GetEmployeeData()
    {
        Console.WriteLine("ENTER MANAGER DETAILS:");
        Console.WriteLine("ENTER THE ID");
        Eid = int.Parse(Console.ReadLine());
        Console.WriteLine("ENTER THE NAME");
        Ename = Console.ReadLine();
        Console.WriteLine("ENTER THE BONUS");
        Bonus = double.Parse(Console.ReadLine());
        Console.WriteLine("ENTER THE CA");
        CA = Convert.ToDouble(Console.ReadLine());
    }
    public override void DisplayEmployeeData()
    {
        Console.WriteLine("MANAGER DETAILS ARE:");
        Console.WriteLine("EMPLOYEE ID IS: " + Eid);
        Console.WriteLine("EMPLOYEE NAME IS: " + Ename);
        Console.WriteLine("MANAGER BONUS IS: " + Bonus);
        Console.WriteLine("MANAGER CA IS : " + CA);
    }
    public sealed override void CalculateSalary()
    {
        Console.WriteLine("Manager Salary IS : " + Salary);
    }
}
class GeneralManager : Manager//Error
{
    public sealed override void CalculateSalary()//Error
    {
        Console.WriteLine("Manager Salary IS : " + Salary);
    }
}

