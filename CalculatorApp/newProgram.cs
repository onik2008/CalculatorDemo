using System;
    class newProgram
    {
        public static void Main(string[] args)
        {
            // Console.WriteLine("Hello World");
            // Console.ReadLine();
            //Write a program to print number from 1 to 10
            // int i=0;

            // while(i<=10)
            // {
            //     Console.WriteLine($"Number is {i}");
            //     i++;
            // }
            
            // int i=0;
            // do{
            //     Console.WriteLine($"Number is {i}");
            //     i++;
            // }
            // while(i<10);

            // int i=10;
            // do{
            //     Console.WriteLine($"Number is {i}");
            //     i--;
            // }
            // while(i>0);

            // for (int i=0; i <=10; i++)
            // {
            //     Console.WriteLine($"Number is {i}");
            // }

            // for (int i=10; i >=1; i--)
            // {
            //     Console.WriteLine($"Number is {i}");
            // }

            int[] arr=[10,20,30,40,50,60,70,80,90,100];

            int j=0;
            while(j<arr.Length)
            {
                Console.WriteLine($"While array index at {j} is {arr[j]}");
                j++;
            }

            // for(int i=0; i<arr.Length; i++)
            // {
            //     Console.WriteLine($"Array index at {i} is {arr[i]}");
            // }


            // foreach(int num in arr)
            // {
            //     Console.WriteLine(i);
            // }



        //     Calculator calc = new Calculator();
        //     int choice=0;
        //     Console.WriteLine("1 For Addition");
        //     Console.WriteLine("2 For Subtraction");
        //     Console.WriteLine("3 For Multiplication");
        //     Console.WriteLine("4 For Division");
        //     Console.WriteLine("5 For Modulus");
        //     Console.WriteLine("6 For Exit");
        //     Console.WriteLine("Select option form Following");
        //     choice = Convert.ToInt32(Console.ReadLine());
        //     switch(choice)
        //     {
        //         case 1:
        //             calc.Add();
        //             break;
        //         case 2:
        //             calc.Subtract();
        //             break;
        //         case 3:
        //             calc.Multiply();
        //             break;
        //         case 4:
        //             calc.Divide();
        //             break;
        //         case 5:
        //             calc.Modulus();
        //             break;
        //         case 6:
        //             Console.WriteLine("Exiting...");
        //             break;
        //         default:
        //             Console.WriteLine("Invalid choice");
        //             break;
        //     }
        // }
    }
}
