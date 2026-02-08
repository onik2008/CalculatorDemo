// using System;
// class Program
// {
//     int number1;
//     int number2;
//     int result;
//     public static void Main(string[] arg)
//     {
//         Program program = new Program();
//         int choice = 0;
//         Console.WriteLine("1 for Addition");
//         Console.WriteLine("2 for Subtraction");
//         Console.WriteLine("3 for Multiplication");
//         Console.WriteLine("4 for Division");
//         Console.WriteLine("5 for Reminder");
//         Console.WriteLine("6 for Exit");
//         Console.WriteLine("Select option from following List:");
//         choice = Convert.ToInt32(Console.ReadLine());
//         switch(choice)
//         {
//             case 1: program.Add();
//             break;
//             case 2: program.Subtract();
//             break;
//             case 3: program.Multiply();
//             break;
//             case 4: program.Divide();
//             break;
//             case 5: program.Reminder();
//             break;
//             case 6: return;
//             default : Console.WriteLine("Invalid Option Enter Option Between 1 to 5");
//             break;
//         }
//     }

//     public void Add()
//     {
//          Console.WriteLine("Enter First Number: ");
//         number1 = Convert.ToInt32(Console.ReadLine());
//         Console.WriteLine("Enter Second Number: ");
//         number2 = Convert.ToInt32(Console.ReadLine());
//         result = number1+number2;
//         Console.WriteLine($"Addition of Two Numbers {number1} and {number2} is {result}");

//     }
//     public void Subtract()
//     {
//          Console.WriteLine("Enter First Number: ");
//         number1 = Convert.ToInt32(Console.ReadLine());
//         Console.WriteLine("Enter Second Number: ");
//         number2 = Convert.ToInt32(Console.ReadLine());
//         result = number1-number2;
//         Console.WriteLine($"Subtraction of Two Numbers {number1} and {number2} is {result}");

//     }
//     public void Multiply()
//     {
//          Console.WriteLine("Enter First Number: ");
//         number1 = Convert.ToInt32(Console.ReadLine());
//         Console.WriteLine("Enter Second Number: ");
//         number2 = Convert.ToInt32(Console.ReadLine());
//         result = number1*number2;
//         Console.WriteLine($"Multiplication of Two Numbers {number1} and {number2} is {result}");

//     }
//     public void Divide()
//     {
//         Console.WriteLine("Enter First Number: ");
//         number1 = Convert.ToInt32(Console.ReadLine());
//         Console.WriteLine("Enter Second Number: ");
//         number2 = Convert.ToInt32(Console.ReadLine());
//         result = number1/number2;
//         Console.WriteLine($"Division of Two Numbers {number1} and {number2} is {result}");
//     }
//     public void Reminder()
//     {
//         Console.WriteLine("Enter First Number: ");
//         number1 = Convert.ToInt32(Console.ReadLine());
//         Console.WriteLine("Enter Second Number: ");
//         number2 = Convert.ToInt32(Console.ReadLine());
//         result = number1%number2;
//         Console.WriteLine($"Remider of Two Numbers {number1} and {number2} is {result}");
//     }
// }
