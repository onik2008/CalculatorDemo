using System;

class AddTwoNumber
{
    public delegate void dg_OddNumber();

    public event dg_OddNumber ev_OddNumber;

    public void Add()
    {
        int result = 5 + 4;
        Console.WriteLine(result);

        if (result % 2 != 0 && ev_OddNumber != null)
        {
            ev_OddNumber();
        }
    }
}

class Program
{
    static void Main(string[] args)
    {
        AddTwoNumber a = new AddTwoNumber();

        a.ev_OddNumber += new AddTwoNumber.dg_OddNumber(EventMessage);

        a.Add();
    }

    public static void EventMessage()
    {
        Console.WriteLine("Odd number detected!");
    }
}
