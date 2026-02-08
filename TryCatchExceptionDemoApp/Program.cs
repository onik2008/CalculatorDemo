using System;
class Program
{
    public static void Main(string[] args)
    {

        try
        {
            int[] arr = new int[5];

            for(int i=0; i<9; i++)
            {
                Console.WriteLine(arr[i]);
            }
            throw new MyException();
        }
        catch(MyException ex)
        {
            //Console.WriteLine(ex.Message);
        }
        catch(IndexOutOfRangeException ex)
        {
            Console.WriteLine(ex.Message);
        }


    }
}