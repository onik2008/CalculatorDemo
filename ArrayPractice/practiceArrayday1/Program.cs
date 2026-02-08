using System;
class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Input the number of elements to be stored in the array : ");
        int n = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine($"Input {n} elements in the array :");
        int[] arr = new int[n];
        for (int i = 0; i < n; i++)
        {
            Console.WriteLine($"element - {i} :");
            arr[i] = Convert.ToInt32(Console.ReadLine());
        }
        Console.WriteLine("Expected Output:");
        Console.WriteLine("The Even elements are: ");
        for (int i = 0; i < n; i++)
        {

            if (arr[i] % 2 == 0)
            {
                Console.Write($"{arr[i]} ");
            }
        }
        Console.Write("\n");
        Console.WriteLine("The Odd elements are :");
        for (int i = 0; i < n; i++)
        {
            if (arr[i] % 2 != 0)
            {
                Console.Write($"{arr[i]} ");
            }

        }
        Console.WriteLine();
    }


}
