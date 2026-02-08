using System;
using System.Threading.Tasks.Dataflow;
class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter question to solve: ");
        string question_name = Console.ReadLine();
        switch (question_name)
        {
            case "44":
                Console.WriteLine("Enter a string: ");
                string str1 = Console.ReadLine();
                Console.WriteLine($"String is {str1}");
                break;

            case "45":
                Console.WriteLine("Enter 10 strings consecutively: ");
                string[] str2 = new string[10];
                for (int i = 0; i < str2.Length; i++)
                {
                    str2[i] = Console.ReadLine();
                }
                for (int i = 0; i < str2.Length; i++)
                {
                    Console.Write($"{str2[i]} ");
                }
                Console.WriteLine();
                break;

            case "46a":
                string[,] str3 = new string[2, 2];
                int rank = str3.Rank;
                int rows = str3.GetLength(0);
                int cols = str3.GetLength(1);
                Console.WriteLine("Enter input for given matrix cells: ");
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        Console.Write($"Input for cell {i}i {j}j : ");
                        str3[i, j] = Console.ReadLine();
                    }
                }
                for (int i = 0; i < rows; i++)
                {
                    for (int j = 0; j < cols; j++)
                    {
                        Console.Write($"{str3[i, j]} ");
                    }
                    Console.WriteLine();
                }
                break;

            case "46b":
                int[,] mat1 = { { 1, 2, 3 }, { 4, 5, 6 } };
                int[,] mat2 = { { 7, 8, 9 }, { 10, 11, 12 } };
                int[,] mat3 = new int[2, 3];
                Console.WriteLine("sum of matrixs is : ");
                for (int i = 0; i < mat1.GetLength(0); i++)
                {
                    for (int j = 0; j < mat2.GetLength(1); j++)
                    {
                        mat3[i, j] = mat1[i, j] + mat2[i, j];
                        Console.Write($"{mat3[i, j]} ");
                    }
                    Console.WriteLine();
                }
                break;

            case "47":
                int[] arr1 = { 4, 5, 18, 9, 12, 1 };
                int min_arr1 = arr1[0];
                int max_arr1 = arr1[0];
                for (int i = 1; i < arr1.Length; i++)
                {
                    if (arr1[i] > max_arr1)
                        max_arr1 = arr1[i];
                    else if(arr1[i] < min_arr1)
                        min_arr1 = arr1[i];
                }
                Console.WriteLine($"Minimum and Maximum element is: {min_arr1} and {max_arr1} respectively.");
                break;

            case "48":
                int[,] mat4 = new int[2,3]{ { 1, 2, 3 }, { 4, 5, 6 } };
                int[,] mat5 = { { 7, 8, 9 }, { 10, 11, 12 }, { 13, 14, 15 } };
                int[,] mat6 = new int[2, 3];
                Console.WriteLine("Multiplication of matrixs is : ");
                for (int i = 0; i < mat4.GetLength(0); i++)
                {
                    for (int j = 0; j < mat5.GetLength(1); j++)
                    {
                        int temp = 0;

                        for (int k = 0; k < mat4.GetLength(1); k++)
                        {
                            temp += mat4[i,k] * mat5[k,j];
                        }
                        mat6[i,j] = temp;
                        Console.Write($"{mat6[i,j]} ");
                    }
                    Console.WriteLine();
                }
                break;

            // case 49:
            //     int[,]



        }

    }
}

// 44)program to read a string and display it on the screen*/

// 45)program to read 10 strings and display them on the screen*/

// 46a)program to accept 2x2 matrices and display in matrix*/


// 46b)program to add 2 matrices*/

// 47)program to find the largest and smallest element in the 
// array*/

// 48) matrix multiplication 2 by 2 */


// 49)transpose of a matrix i.e swaping elements between row and column*/

// 50) program to find whether the given matrix is diagonal 
// matrix or not */

// 51) program to find whether the given matrix is diagonal 
// matrix or not */

// 52) program to reverse the contents of a string using string function */

// 53) program to reverse the contents of a string without using 
// string function */


// 54)program to convert from lowerletter to upperletter and vise versa
//  lowerletter-32=UPPERLETTER;
//  UPPERLETTER+32=lowerletter;
// */


// 55)/* program to convert a string to uppercase and lowercase without 
// using string functions
// HINT:
// lowerletter-32=UPPERLETTER;
// UPPERLETTER+32=lowerletter;

//  */

// 56)program to compare 2 strings  using standard library functions*/



// 57)program to compare 2 strings without using standard library functions*/


// 58)program to concatenate 2 strings  using standard library functions*/

// 59)program to concatenate 2 strings without using standard 
// library functions*/

// 60)program  to search a string in main string */