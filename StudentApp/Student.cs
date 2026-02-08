using System;

class Student
{
    private int rollNo;
    private string name;
    private int marks;
    private double average;
    private string division;
    public int MyProperty { get; set; }
    public int RollNo
    {
        get{return rollNo;}
        set{rollNo = value;}
    }
    public string Name
    {
        get{return name;}
        set{name = value;}
    }
    public int Marks
    {
        get{return marks;}
        set{marks = value;}
    }
    public string Division
    {
        get{return division;}
        set{division = value;}
    }
    public double Average
    {
        get{return average;}
        set{average = value;}
    }
    public void AcceptDetails()
    {
        Console.Write("Enter Name: ");
        Name = Console.ReadLine();

        Console.Write("Enter Roll No: ");
        RollNo = Convert.ToInt32(Console.ReadLine());

        Console.Write("Enter Marks: ");
        Marks = Convert.ToInt32(Console.ReadLine());
        Average = Marks/6.0;
    }
    public void DisplayDetails()
    {
        int result =( Marks * 100 )/600;
        Console.WriteLine($"Result is : {result}%");
        if(result >= 90)
        {
            Console.WriteLine("GRADE A");
        }
        else if(result>=80 &&  result < 90)
        {
            Console.WriteLine("GRADE B");
        }
        else if(result>=70 &&  result < 80)
        {
            Console.WriteLine("GRADE C");
        }
         else if(result>=60 &&  result < 70)
        {
            Console.WriteLine("GRADE D");
        }
        else if(result < 60)
        {
            Console.WriteLine("GRADE F");
        }
    }
}