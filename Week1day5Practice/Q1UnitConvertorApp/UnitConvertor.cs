using System;

public class UnitConverter
{
    public double Convert(double value, string fromUnit, string toUnit)
    {
        if (fromUnit == "meters" && toUnit == "kilometers")
            return value * 0.001;
        if (fromUnit == "kilometers" && toUnit == "meters")
            return value * 1000;
        if (fromUnit == "miles" && toUnit == "feet")
            return value * 5280;
        if (fromUnit == "feet" && toUnit == "miles")
            return value / 5280;

        if (fromUnit == "grams" && toUnit == "kilograms")
            return value * 0.001;
        if (fromUnit == "kilograms" && toUnit == "grams")
            return value * 1000;
        if (fromUnit == "pounds" && toUnit == "ounces")
            return value * 16;
        if (fromUnit == "ounces" && toUnit == "pounds")
            return value / 16;

        if (fromUnit == "celsius" && toUnit == "fahrenheit")
            return (value * 9 / 5) + 32;
        if (fromUnit == "fahrenheit" && toUnit == "celsius")
            return (value - 32) * 5 / 9;
        if (fromUnit == "celsius" && toUnit == "kelvin")
            return value + 273.15;
        if (fromUnit == "kelvin" && toUnit == "celsius")
            return value - 273.15;
        return value;
    }

    public double Convert(double value, string fromUnit)
    {
        string defaultUnit = GetDefaultUnit(fromUnit);
        return Convert(value, fromUnit, defaultUnit);
    }

    private string GetDefaultUnit(string fromUnit)
    {
        fromUnit = fromUnit.ToLower();

        if (fromUnit == "meters" || fromUnit == "kilometers" ||
            fromUnit == "miles" || fromUnit == "feet")
            return "meters";

        if (fromUnit == "grams" || fromUnit == "kilograms" ||
            fromUnit == "pounds" || fromUnit == "ounces")
            return "kilograms";

        if (fromUnit == "celsius" || fromUnit == "fahrenheit" ||
            fromUnit == "kelvin")
            return "celsius";

        return fromUnit;

    }
}
