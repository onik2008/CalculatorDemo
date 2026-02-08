using System;
namespace CalculatorApp
{
    public delegate int CalculatorDelegate(int num1, int num2);
    class Program
    {
        public static void Main(string[] args)
        {
            Calculator calculator = new Calculator();
            CalculatorDelegate calcutAdd = new CalculatorDelegate(calculator.Add);
            CalculatorDelegate calcutSubtract = new CalculatorDelegate(calculator.Subtract);
            CalculatorDelegate calcutMultiply = new CalculatorDelegate(calculator.Multiply);
            CalculatorDelegate calcutDivid = new CalculatorDelegate(calculator.Divide);
            CalculatorDelegate calcutMulticast;  
            

            int sum = calcutAdd(30,40);
            Console.WriteLine("Sum of the Two Number is {0}",sum);
            int subtract = calcutSubtract(38,20);
            Console.WriteLine("Subtraction of the Two Number is {0}", subtract);
            int multiply = calcutMultiply(30, 2);
            Console.WriteLine("Multiply of the Two Number is {0}",multiply);
            int divid = calcutDivid(30,2);
            Console.WriteLine("Divid of the Two Number is {0}", divid);

            calcutMulticast = calcutAdd;
            calcutMulticast += calcutSubtract;
            calcutMulticast += calcutMultiply;
            calcutMulticast += calcutDivid;
            Console.WriteLine("Called Multicast Delegate {0}", calcutMulticast(30,3));

        }
    }
}