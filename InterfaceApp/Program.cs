using System;
using System.Net;
class Program
{
    public static void Main(string[] args)
    {
        CreditCardPayment payment1 = new CreditCardPayment();
        Console.WriteLine("Enter the amount: ");
        double amount = Convert.ToDouble(Console.ReadLine());
        payment1.Pay(amount);
        payment1.Refund(amount);

    }
}