using System;
using System.Text;
class Program
{
    public static void Main(string[] args)
    {
        StringBuilder sb = new StringBuilder("Hello, World!");
        for(int i=0; i<sb.Length; i++)
        {
            Console.Write(sb[i]);
        }
        Console.WriteLine();
        StringBuilder sb1 = new StringBuilder();
        sb1.AppendLine("world!");
        sb1.Append("Hello ");
        sb1.AppendLine("World!");
        sb1.AppendLine("Hello C#");
        Console.WriteLine(sb1);
        Console.WriteLine("----------------");
        Console.WriteLine(sb1.Append("Hi"));
        Console.WriteLine("----------------");
        Console.Write(sb1);
        

        // StringBuilder sbAmount = new StringBuilder("Your total amount is ");
        // sbAmount.AppendFormat("{0:c}");

    }
}