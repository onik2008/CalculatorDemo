using System;
using System.Data;

public class PatientBill
{
    public string BillId { get; set; }
    public string PatientName { get; set; }
    public bool HasInsurance { get; set; }
    public double ConsultationFee { get; set; }

    public double LabCharges { get; set; }
    public double MedicineCharges { get; set; }
    public double GrossAmount { get; set; }
    public double DiscountAmount { get; set; }
    public double FinalPayable { get; set; }

    public static bool HasLastBill = false;

    public static PatientBill LastBill;
    public void CreateNewBill()
    {
        HasLastBill = true;

        Console.WriteLine("Enter Bill id: ");
        BillId = Console.ReadLine();

        Console.WriteLine("Enter Patient Name: ");
        PatientName = Console.ReadLine();

        Console.WriteLine("Is the Patient insured? (Y/N):");
        string TempHasInsurance = Console.ReadLine();
        if (TempHasInsurance == "Y") HasInsurance = true;
        else HasInsurance = false;

        Console.WriteLine("Enter Consultation Fee: ");
        ConsultationFee = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Enter Lab Charges: ");
        LabCharges = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Enter Medicine Charges: ");
        MedicineCharges = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("Bill created successfully.");

        GrossAmount = ConsultationFee + LabCharges + MedicineCharges;

        if (HasInsurance == true)
            DiscountAmount = GrossAmount * 0.10;
        else
            DiscountAmount = 0;

        FinalPayable = GrossAmount - DiscountAmount;

        Console.WriteLine($"Gross Amount: {GrossAmount:F2}");
        Console.WriteLine($"Discount Amount: {DiscountAmount:F2}");
        Console.WriteLine($"Final Payable: {FinalPayable:F2}");

    }
    public void ViewLastBill()
    {
        Console.WriteLine($"BillId: {BillId}");
        Console.WriteLine($"Patient: {PatientName}");

        if (HasInsurance)
            Console.WriteLine("Insured: Yes");
        else
            Console.WriteLine($"Insured: No");

        Console.WriteLine($"Consultation Fee: {ConsultationFee}");

        Console.WriteLine($"Lab Charges: {LabCharges}");

        Console.WriteLine($"Medicine Charges: {MedicineCharges}");

        Console.WriteLine($"Gross Amount: {GrossAmount}");

        Console.WriteLine($"Discount Amount: {DiscountAmount}");

        Console.WriteLine($"Final Payable:  {FinalPayable}");
    }
    public void ClearLastBill()
    {
        HasLastBill = false;
    }
}