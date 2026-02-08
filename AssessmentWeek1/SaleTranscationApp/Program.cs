using System;
class Program
{
    public static void Main(string[] args)
    {
        while (true)
        {
            Console.WriteLine("================== QuickMart Traders 111111 =================");
            Console.WriteLine("1. Create New Transaction (Enter Purchase & Selling Details)");
            Console.WriteLine("2. View Last Transaction");
            Console.WriteLine("3. Calculate Profit/Loss (Recompute & Print)");
            Console.WriteLine("4. Exit");

            Console.WriteLine("Enter your option: ");
            int selectedOption = Convert.ToInt32(Console.ReadLine());
            if(selectedOption == 4)
            {
                Console.WriteLine("Thank you. Application closed normally.");
                break;
            }
            else if(selectedOption == 1)
            {
                SaleTransaction.LastTranscation = new SaleTransaction();
                SaleTransaction.LastTranscation.CreateTransaction();
                Console.WriteLine("-----------------------------------------------");
            }
            else if(selectedOption == 2)
            {
                Console.WriteLine("------------------ Last Transaction ------------------");
                if (SaleTransaction.HasLastTransaction == true)
                {
                    SaleTransaction.LastTranscation.ViewTransaction();
                }
                else
                {
                    Console.WriteLine("No transaction available. Please create a new transaction first.");
                }
                Console.WriteLine("-----------------------------------------------");

            }
            else if(selectedOption == 3)
            {
                 if (SaleTransaction.HasLastTransaction == true)
                {
                    SaleTransaction.LastTranscation.ViewTransaction();
                }
                else
                {
                    Console.WriteLine("No transaction available. Please create a new transaction first.");
                }
                Console.WriteLine("-----------------------------------------------");

            }

        }
    }
}