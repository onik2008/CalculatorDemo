using System;
using System.Runtime.InteropServices;
class Program{
public static void Main(string[] args){
Program program = new Program();

//1
// Console.WriteLine("Hello, World!");

//2
//  int number1 = Convert.ToInt32(Console.ReadLine());
//  Console.WriteLine($"number is {number1}");

//3
//  float number2 = 0.0f;
// number2 = Convert.ToSingle(Console.ReadLine());
//  Console.WriteLine($"floating number is {number2}");

//4
// string string1 = Console.ReadLine();
// Console.WriteLine($"String is {string1}");

// 5
// float num1 = Convert.ToSingle(Console.ReadLine());
// float num2 = Convert.ToSingle(Console.ReadLine());
// Console.WriteLine($"Addition +: {num1 + num2}");
// Console.WriteLine($"Subtraction -: {num1 - num2}");
// Console.WriteLine($"Multiplication x: {num1 * num2}");
// Console.WriteLine($"Division /: {num1/num2}");

//6
// double radius = Convert.ToDouble(Console.ReadLine());
// Console.WriteLine($"Area of a Circle is: {3.14 * radius * radius}");

//7
// int oddeven = Convert.ToInt32(Console.ReadLine());
// if(oddeven%2==0){
//     Console.WriteLine($"{oddeven} is even");
// }
// else{
//     Console.WriteLine($"{oddeven} is odd");
// }

//8
// int max1 = Convert.ToInt32(Console.ReadLine());
// int max2 = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine($"Greater Number is: {Math.Max(max1, max2)}");

//9
// int posneg = Convert.ToInt32(Console.ReadLine());
// if(posneg < 0){
//     Console.WriteLine($"{posneg} is negative");
// }
// else if(posneg == 0){
//     Console.WriteLine($"{posneg} is Zero");
// }
// else{
//     Console.WriteLine($"{posneg} is Positive");
// }

//10
// int g1 = Convert.ToInt32(Console.ReadLine());
// int g2 = Convert.ToInt32(Console.ReadLine());
// int g3 = Convert.ToInt32(Console.ReadLine());
// if(g2 > g1){
//     if(g3>g2){
//         Console.WriteLine($"{g3} is greatest");
//     }
//     else{
//         Console.WriteLine($"{g2} is greatest");
//     }
// }
// else{
//     if(g1 > g3){
//         Console.WriteLine($"{g1} is greatest");
//     }
//     else{
//         Console.WriteLine($"{g3} is greatest");
//     }
// }


//11
// int g1 = Convert.ToInt32(Console.ReadLine());
// int g2 = Convert.ToInt32(Console.ReadLine());
// int g3 = Convert.ToInt32(Console.ReadLine());
// int gr = (g1 > g2) ? ((g1 > g2)?g1 : g3) : ((g2 > g3)?g2:g3);
// Console.WriteLine($"{gr} is greatest");

//12
// program.Student();

//13
// Employee e = new Employee();
// e.printEmployee();

//17
// program.nNumbers();

//18
// program.nEven();

//19
// program.nSum();

//20
// program.mulTable();

//21
// int number = Convert.ToInt32(Console.ReadLine());
// int power = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine($"Number {number} raised to the Power {power} is {Math.Pow(number, power)}");

//22
// program.nFibonnaci();


//23
// int n = Convert.ToInt32(Console.ReadLine());
// program.isArmstrong1(n);

//24
// int as1 = Convert.ToInt32(Console.ReadLine());
// int as2 = Convert.ToInt32(Console.ReadLine());
// for(int i = as1; i<=as2; i++){
//     if(program.isArmstrong2(i)){
//         Console.WriteLine($"{i} is Armstrong Number");
//     }
// }

//25
// int n = Convert.ToInt32(Console.ReadLine());
// Console.WriteLine($"{n} is {program.isPrime(n)} prime number");


//26
// int patt = Convert.ToInt32(Console.ReadLine());
// program.printPattern26(patt);


//     1
//    1 2
//   1 2 3
//  1 2 3 4
// 1 2 3 4 5

//    1
//   1 2 
//  1 2 3
// 1 2 3 4


//29
// int odd1 = Convert.ToInt32(Console.ReadLine());
// int odd2 = Convert.ToInt32(Console.ReadLine());
// program.printOdd(odd1, odd2);

//30
// int n = Convert.ToInt32(Console.ReadLine());
// int sum = 0;
// for(int i=3; i<n; i++){
//     if(i%3==0 || i%5==0)
//     sum += i;
// }
// Console.WriteLine($"The Sum of all the Multiples of 3 or 5 Below {n} : {sum}");



}

//26
// public void printPattern26(int a){
//     int space = a-1;
//     for(int i=1; i<=a; i++){
//         for(int s=0; s<space; s++){
//             Console.Write(" ");
//         }
//         space--;
//         for(int j=1; j<=i; j++){
//             Console.Write($"{j} ");
//         }
//         Console.WriteLine();
//     }
// }


//29
// public void printOdd(int odd1, int odd2){
//     for(int i=odd1; i<=odd2; i++){
//         if(i%2==1){
//             Console.WriteLine(i);
//         }
//     }
// }


//25
// public bool isPrime(int n){
//     if(n<2) return false;
//     if(n%2==0) return true;
//     for(int i=3; i*i <= n; i+=2){
//         if(n%i == 0) return false;
//     }
//     return TaskCompletionSource;
// }


//24
// public bool isArmstrong2(int n){
//     int length = n.ToString().Length;
//     int sum = 0;
//     int m = n;
//     while(m!=0){
//         sum += (int)Math.Pow((m%10),length);
//         m /= 10;
//     }
//     if(sum == n)
//     return true;
//     return false;
// }
//23 
// public void isArmstrong1(int n){
//     int length = n.ToString().Length;
//     int sum = 0;
//     int m = n;
//     while(m!=0){
//         sum += (int)Math.Pow((m%10),length);
//         m /= 10;
//     }
//     if(sum == n)
//     Console.WriteLine($"{n} is Armstrong");
//     else
//     Console.WriteLine($"{n} is not Armstrong");
// }

//22
// public void nFibonnaci(){
//     int n = Convert.ToInt32(Console.ReadLine());
//     int[] fb = new int[n];
//     fb[1] = 1;
    
//     for(int i=2; i<n; i++){
//         fb[i] = fb[i-1] + fb[i-2];
//     }
//     for(int i=0; i<n; i++){
//     Console.WriteLine($"Fibbonaci at {i+1} : {fb[i]}");
//     }
// }



//20
// public void mulTable(){
//     int n = Convert.ToInt32(Console.ReadLine());
//     for(int i=1; i<=n; i++){
//         Console.WriteLine($"{n} x {i} = {n*i}");
//     }
// }


//19
// public void nSum(){
//     int n = Convert.ToInt32(Console.ReadLine());
//     int i = 1;
//     int sum = 0;
//     while(i <=n){
//         sum += i++;
//     }
//     Console.WriteLine($"Total Sum upto n whole numbers is {sum}");
// }


//18
// public void nEven(){
//     int n = Convert.ToInt32(Console.ReadLine());
//     for(int i=2; i<n+1; i++){
//         if(i%2==0){
//             Console.WriteLine(i);
//         }
//     }
// }



//17
// public void nNumbers(){
//     int n = Convert.ToInt32(Console.ReadLine());
//     int i = 0;
//     while(i < n){
//         Console.WriteLine(++i);
//     }
// }
//12
// public void Student(){
// string name = Console.ReadLine();
// string rollNo = Console.ReadLine();
// int[] marks = new int[6];
// int n = marks.Length;
// int total = 0;
// for(int i=0; i<n; i++){
//     marks[i] = Convert.ToInt32(Console.ReadLine());
//     total += marks[i];
// }
// float avg = (float)total/n;
// Console.WriteLine($"Student Name is {name} and roll no is {rollNo}");
// Console.WriteLine($"Total Marks: {total}");
// Console.WriteLine($"Average is: {avg}");
// Console.WriteLine($"Percentage: {(total/600.0)*100}");
// }
}

// 13
class Employee
{
    string name;
    string number;
    double salary;
    double pf, hra, da, netSalary, grossSalary;
    public void printEmployee()
    {
        name = Console.ReadLine();
        number = Console.ReadLine();
        salary = Convert.ToDouble(Console.ReadLine());
        pf = salary * 0.12;
        hra = salary * 0.2;
        da = salary * 0.15;
        grossSalary = salary + pf + hra + da;
        netSalary = grossSalary - pf;
        Console.WriteLine($"Employee Number: {number}");
        Console.WriteLine($"Employee Name: {name}");
        Console.WriteLine($"Employee Basic Salary: {salary}");
        Console.WriteLine($"Employee Gross Salary: {grossSalary}");
        Console.WriteLine($"Employee Net Salary: {netSalary}");
    }
}