using System;

class Program
{
    public static void Main(string[] args)
    {

        while (true)
        {
            Console.WriteLine("================== Medisure Clinic Billing =================");
            Console.WriteLine("1. Create New Bill (Enter Patient Details)");
            Console.WriteLine("2. View Last Bill");
            Console.WriteLine("3. Clear Last Bill");
            Console.WriteLine("4. Exit");

            Console.WriteLine("Enter your option: ");
            int selectedOption = Convert.ToInt32(Console.ReadLine());
            if (selectedOption == 4)
            {
                Console.WriteLine("Thank you. Application closed normally.");
                break;
            }
            else if (selectedOption == 1)
            {
                PatientBill.LastBill = new PatientBill();
                PatientBill.LastBill.CreateNewBill();
                Console.WriteLine("-----------------------------------------------");
            }
            else if (selectedOption == 2)
            {
                Console.WriteLine("------------------ Last Bill ------------------");
                if (PatientBill.HasLastBill == true)
                {
                    PatientBill.LastBill.ViewLastBill();
                }
                else
                {
                    Console.WriteLine("No bill available. Please Create a new bill first");
                }
                Console.WriteLine("-----------------------------------------------");
            }
            else if (selectedOption == 3)
            {
                Console.WriteLine("------------------ Last Bill Cleared ------------------");
                PatientBill.HasLastBill = false;
                PatientBill.LastBill = null;
                Console.WriteLine("-----------------------------------------------");
            }
        }
    }
}
