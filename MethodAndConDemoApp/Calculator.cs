using System;
using System.Dynamic;
//COPY Constructor!!!!!!!!!!!!!
class Calculator
{
    //private int number1;
    // public int Number1
    // {
    //     get
    //     {
            
    //     }
    // }
    private int Number1{get; set ;}
    public int Number2{get; set;}
    public int Result{get; set;}

    public void Calculator()//Deffault Constructor
    {
        Number1 = 0;
        Number2 = 0;
        Result = 0;
    }
    public Calculator(int Number1, int Number2)
    {
        this.Number1 = Number1;
        this.Number2 = Number2;
    }
    public int Add(int number1, int number2)
    {
        Number1 = number1;
        Number2 = number2;
        Result = number1+ number2;
        return Result;
    }
    public void Subtract(int number1, int number2)
    {
        Number1 = number1;
        Number2 = number2;
        Result = Number1-Number2;
        return Result;
    }
    

    
}