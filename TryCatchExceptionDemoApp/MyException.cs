using System;
public class MyException : Exception
{
    public MyException()
    {
        Console.WriteLine("User Defined exception");
    }
}
