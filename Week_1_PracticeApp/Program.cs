using System;

class Program
{
    public static void Main(string[] args)
    {
        // 1

        // Console.WriteLine("Enter a year: ");
        // int year = Convert.ToInt32(Console.ReadLine());
        // if(year%4==0 && year % 100 != 0)
        // {
        //     Console.WriteLine($"{year} is a leap year");
        // }
        // else if(year%400 == 0)
        // {
        //     Console.WriteLine($"{year} is a leap year");
        // }
        // else
        // {
        //     Console.WriteLine($"{year} is not a leap year");
        // }




        // 2

        // Console.WriteLine("Enter the Temperature in Celsius Reading:");
        // float celTemp = Convert.ToSingle(Console.ReadLine());
        // float farTemp = ((cellTemp*9.0)/5.0)+32.0;
        // Console.WriteLine($"Temperature in Celsius: {celTemp}");
        // Console.WriteLine($"Temperature in Fahrenheit: {farTemp}");



        //3

        // Console.WriteLine("Enter non negative or Enter q to Stop");
        // while (true)
        // {
        //     string factorialInput = Console.ReadLine();
        //     if(factorialInput == "q")
        //     {
        //         break;
        //     }
        //     int temp = Convert.ToInt32(factorialInput);
        //     int ans = 1;
        //     while (temp != 0)
        //     {
        //         ans *= temp;
        //         temp--;
        //     }
        //     Console.WriteLine(ans);
        // }


        //4

        // Console.WriteLine("Enter a integer number:");
        // int n = Convert.ToInt32(Console.ReadLine());
        // for(int i=2;n!=0; i+=2)
        // {
        //     Console.WriteLine(i);
        //     n--;
        // }


        //5

        Console.WriteLine("Enter a natural number");
        int naturalSumInput = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine($"Sum of first {naturalSumInput} natural number is: {((naturalSumInput+1) * naturalSumInput)/2}");
    }
}