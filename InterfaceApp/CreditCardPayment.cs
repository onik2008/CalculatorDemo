using System;
using System.Dynamic;

interface IPayment
{
    public void Pay(double amount);
    public void Refund(double amount);
}
class CreditCardPayment : IPayment
{
    public void Pay(double amount)
    {
        Console.WriteLine($"Paid {amount} using credit card");
    }
    public void Refund(double amount)
    {
        Console.WriteLine($"Refunded {amount} to credit card");
    }
}