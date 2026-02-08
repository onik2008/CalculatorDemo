using System;
using System.Transactions;
public class SaleTransaction
{
    public string InvoiceNo{get; set;}
    public string CustomerName{get; set;}
    public string ItemName{get; set;}
    public int Quantity{get; set;}
    public double PurchaseAmount{get; set;}
    public double SellingAmount{get; set;}
    public string ProfitOrLossStatus{get; set;}
    public double ProfitOrLossAmount{get; set;}
    public double ProfitMarginpPercent{get; set;}
    public static SaleTranscation LastTranscation;
    public static bool HasLastTransaction = true;

    public void CreateTransaction()
    {
        HasLastTransaction = true;
        Console.WriteLine("Enter Invoice No: ");
        InvoiceNo = Console.ReadLine();
        Console.WriteLine("Enter Customer Name: ");
        CustomerName = Console.ReadLine();
        Console.WriteLine("Enter Item Name: ");
        ItemName = Console.ReadLine();
        Console.WriteLine("Enter Quantity: ");
        Quantity = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter Purchase Amount(total):");
        PurchaseAmount = Convert.ToDouble(Console.ReadLine());
        Console.WriteLine("Enter Selling Amount(total):");
        SellingAmount = Convert.ToInt32(Console.ReadLine());
        double profit = SellingAmount - PurchaseAmount;
        if(profit > 0) ProfitOrLossStatus = "PROFIT";
        else if(profit < 0) ProfitOrLossStatus = "LOSS";
        else ProfitOrLossStatus = "BREAK-EVEN";

        if(profit < 0) ProfitOrLossAmount = -profit;
        else ProfitOrLossAmount = profit;

        ProfitMarginpPercent = (ProfitOrLossAmount/PurchaseAmount)*100;

        Console.WriteLine("Transaction saved successfully");
        Console.WriteLine($"Status: {ProfitOrLossStatus}");
        Console.WriteLine($"Profit/Loss Amount: {ProfitOrLossAmount}");
        Console.WriteLine($"Profit Margin (%) : {ProfitMarginpPercent}");
    }
    public void ViewTransaction()
    {
        Console.WriteLine($"InvoiceNo: {InvoiceNo}");
        Console.WriteLine($"Customer: {CustomerName}");
        Console.WriteLine($"Item: {ItemName}");
        Console.WriteLine($"Quantity: {Quantity}");
        Console.WriteLine($"Purchase Amount: {PurchaseAmount}");
        Console.WriteLine($"Selling Amount: {SellingAmount}");
        Console.WriteLine($"Status: {ProfitOrLossStatus}");
        Console.WriteLine($"Profit/Loss Amount: {ProfitOrLossAmount}");
        Console.WriteLine($"Profit Margin (%): {ProfitMarginpPercent}");
    }
    public void CaluclateProfitLoss()
    {
        double profit = SellingAmount - PurchaseAmount;
        if(profit > 0) ProfitOrLossStatus = "PROFIT";
        else if(profit < 0) ProfitOrLossStatus = "LOSS";
        else ProfitOrLossStatus = "BREAK-EVEN";

        if(profit < 0) ProfitOrLossAmount = -profit;
        else ProfitOrLossAmount = profit;

        ProfitMarginpPercent = (ProfitOrLossAmount/PurchaseAmount)*100;
        
        Console.WriteLine($"InvoiceNo: {InvoiceNo}");
        Console.WriteLine($"Customer: {CustomerName}");
        Console.WriteLine($"Item: {ItemName}");
        Console.WriteLine($"Quantity: {Quantity}");
        Console.WriteLine($"Purchase Amount: {PurchaseAmount}");
        Console.WriteLine($"Selling Amount: {SellingAmount}");
        Console.WriteLine($"Status: {ProfitOrLossStatus}");
        Console.WriteLine($"Profit/Loss Amount: {ProfitOrLossAmount}");
        Console.WriteLine($"Profit Margin (%): {ProfitMarginpPercent}");
    }
}