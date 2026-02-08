using System;
using System.Runtime.CompilerServices;
class Program
{
    public static void Main(string[] args)
    {
        Student student = new Student();
        student.AcceptDetails();
        student.DisplayDetails();
        Console.ReadKey();
    }
}