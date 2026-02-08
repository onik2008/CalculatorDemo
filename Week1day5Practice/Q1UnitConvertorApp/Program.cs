using System;

class Program
{
    static void Main(string[] args)
    {
        UnitConverter converter = new UnitConverter();

        Console.Write("Enter value: ");
        double value = Convert.ToDouble(Console.ReadLine());

        Console.Write("From unit: ");
        string fromUnit = Console.ReadLine();

        Console.Write("To unit (press Enter to skip): ");

        double result;
        string toUnit = Console.ReadLine();
        if (toUnit == "")
            result = converter.Convert(value, fromUnit);
        else
            result = converter.Convert(value, fromUnit, toUnit);

        Console.WriteLine($"Converted value: {result}");


    }
}
