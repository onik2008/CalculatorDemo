using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Choose Program (1 to 15): ");
        int choice = Convert.ToInt32(Console.ReadLine());

        switch (choice)
        {
            // 1. Store elements in array and print
            case 1:
                int[] arr1 = new int[10];
                Console.WriteLine("Input 10 elements in the array:");
                for (int i = 0; i < 10; i++)
                {
                    Console.Write($"element - {i} : ");
                    arr1[i] = Convert.ToInt32(Console.ReadLine());
                }
                Console.WriteLine("Elements in array are:");
                for (int i = 0; i < 10; i++)
                    Console.Write(arr1[i] + " ");
                break;

            // 2. Read n elements and display in reverse
            case 2:
                Console.Write("Input number of elements: ");
                int n2 = Convert.ToInt32(Console.ReadLine());
                int[] arr2 = new int[n2];
                for (int i = 0; i < n2; i++)
                {
                    Console.Write($"element - {i} : ");
                    arr2[i] = Convert.ToInt32(Console.ReadLine());
                }
                for (int i = n2 - 1; i >= 0; i--)
                    Console.Write(arr2[i] + " ");
                break;

            // 3. Sum of array elements
            case 3:
                Console.Write("Input number of elements: ");
                int n3 = Convert.ToInt32(Console.ReadLine());
                int[] arr3 = new int[n3];
                int sum = 0;
                for (int i = 0; i < n3; i++)
                {
                    arr3[i] = Convert.ToInt32(Console.ReadLine());
                    sum += arr3[i];
                }
                Console.WriteLine("Sum = " + sum);
                break;

            // 4. Copy one array to another
            case 4:
                Console.Write("Input number of elements: ");
                int n4 = Convert.ToInt32(Console.ReadLine());
                int[] a1 = new int[n4];
                int[] a2 = new int[n4];
                for (int i = 0; i < n4; i++)
                    a1[i] = Convert.ToInt32(Console.ReadLine());
                for (int i = 0; i < n4; i++)
                    a2[i] = a1[i];
                for (int i = 0; i < n4; i++)
                    Console.Write(a2[i] + " ");
                break;

            // 5. Count duplicate elements
            case 5:
                Console.Write("Input number of elements: ");
                int n5 = Convert.ToInt32(Console.ReadLine());
                int[] arr5 = new int[n5];
                int dup = 0;
                for (int i = 0; i < n5; i++)
                    arr5[i] = Convert.ToInt32(Console.ReadLine());
                for (int i = 0; i < n5; i++)
                {
                    for (int j = i + 1; j < n5; j++)
                    {
                        if (arr5[i] == arr5[j])
                        {
                            dup++;
                            break;
                        }
                    }
                }
                Console.WriteLine("Duplicate count: " + dup);
                break;

            // 6. Print unique elements
            case 6:
                Console.Write("Input number of elements: ");
                int n6 = Convert.ToInt32(Console.ReadLine());
                int[] arr6 = new int[n6];
                for (int i = 0; i < n6; i++)
                    arr6[i] = Convert.ToInt32(Console.ReadLine());
                for (int i = 0; i < n6; i++)
                {
                    bool unique = true;
                    for (int j = 0; j < n6; j++)
                    {
                        if (i != j && arr6[i] == arr6[j])
                        {
                            unique = false;
                            break;
                        }
                    }
                    if (unique)
                        Console.Write(arr6[i] + " ");
                }
                break;

            // 7. Merge two sorted arrays
            case 7:
                Console.Write("Input size of first array: ");
                int n7a = Convert.ToInt32(Console.ReadLine());
                int[] x = new int[n7a];
                for (int i = 0; i < n7a; i++)
                    x[i] = Convert.ToInt32(Console.ReadLine());

                Console.Write("Input size of second array: ");
                int n7b = Convert.ToInt32(Console.ReadLine());
                int[] y = new int[n7b];
                for (int i = 0; i < n7b; i++)
                    y[i] = Convert.ToInt32(Console.ReadLine());

                int[] m = new int[n7a + n7b];
                int i1 = 0, i2 = 0, k = 0;
                while (i1 < n7a && i2 < n7b)
                    m[k++] = (x[i1] < y[i2]) ? x[i1++] : y[i2++];
                while (i1 < n7a) m[k++] = x[i1++];
                while (i2 < n7b) m[k++] = y[i2++];
                for (int i = 0; i < m.Length; i++)
                    Console.Write(m[i] + " ");
                break;

            // 8. Frequency of each element
            case 8:
                Console.Write("Input number of elements: ");
                int n8 = Convert.ToInt32(Console.ReadLine());
                int[] arr8 = new int[n8];
                bool[] visited = new bool[n8];
                for (int i = 0; i < n8; i++)
                    arr8[i] = Convert.ToInt32(Console.ReadLine());
                for (int i = 0; i < n8; i++)
                {
                    if (visited[i]) continue;
                    int count = 1;
                    for (int j = i + 1; j < n8; j++)
                    {
                        if (arr8[i] == arr8[j])
                        {
                            visited[j] = true;
                            count++;
                        }
                    }
                    Console.WriteLine(arr8[i] + " occurs " + count + " times");
                }
                break;

            // 9. Max and Min
            case 9:
                Console.Write("Input number of elements: ");
                int n9 = Convert.ToInt32(Console.ReadLine());
                int[] arr9 = new int[n9];
                for (int i = 0; i < n9; i++)
                    arr9[i] = Convert.ToInt32(Console.ReadLine());
                int max = arr9[0], min = arr9[0];
                for (int i = 1; i < n9; i++)
                {
                    if (arr9[i] > max) max = arr9[i];
                    if (arr9[i] < min) min = arr9[i];
                }
                Console.WriteLine("Max = " + max);
                Console.WriteLine("Min = " + min);
                break;

            // 10. Separate odd and even
            case 10:
                Console.Write("Input number of elements: ");
                int n10 = Convert.ToInt32(Console.ReadLine());
                int[] arr10 = new int[n10];
                for (int i = 0; i < n10; i++)
                    arr10[i] = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("Even:");
                for (int i = 0; i < n10; i++)
                    if (arr10[i] % 2 == 0) Console.Write(arr10[i] + " ");
                Console.WriteLine("\nOdd:");
                for (int i = 0; i < n10; i++)
                    if (arr10[i] % 2 != 0) Console.Write(arr10[i] + " ");
                break;

            // 11. Sort ascending
            case 11:
                Console.Write("Input size: ");
                int n11 = Convert.ToInt32(Console.ReadLine());
                int[] arr11 = new int[n11];
                for (int i = 0; i < n11; i++)
                    arr11[i] = Convert.ToInt32(Console.ReadLine());
                for (int i = 0; i < n11 - 1; i++)
                    for (int j = i + 1; j < n11; j++)
                        if (arr11[i] > arr11[j])
                        {
                            int t = arr11[i];
                            arr11[i] = arr11[j];
                            arr11[j] = t;
                        }
                for (int i = 0; i < n11; i++)
                    Console.Write(arr11[i] + " ");
                break;

            // 12. Sort descending
            case 12:
                Console.Write("Input size: ");
                int n12 = Convert.ToInt32(Console.ReadLine());
                int[] arr12 = new int[n12];
                for (int i = 0; i < n12; i++)
                    arr12[i] = Convert.ToInt32(Console.ReadLine());
                for (int i = 0; i < n12 - 1; i++)
                    for (int j = i + 1; j < n12; j++)
                        if (arr12[i] < arr12[j])
                        {
                            int t = arr12[i];
                            arr12[i] = arr12[j];
                            arr12[j] = t;
                        }
                for (int i = 0; i < n12; i++)
                    Console.Write(arr12[i] + " ");
                break;

            // 15. Delete element at position
            case 15:
                Console.Write("Input size: ");
                int n15 = Convert.ToInt32(Console.ReadLine());
                int[] arr15 = new int[n15];
                for (int i = 0; i < n15; i++)
                    arr15[i] = Convert.ToInt32(Console.ReadLine());
                Console.Write("Position to delete: ");
                int pos = Convert.ToInt32(Console.ReadLine());
                int[] newArr = new int[n15 - 1];
                for (int i = 0, j = 0; i < n15; i++)
                {
                    if (i == pos - 1) continue;
                    newArr[j++] = arr15[i];
                }
                for (int i = 0; i < newArr.Length; i++)
                    Console.Write(newArr[i] + " ");
                break;
        }
    }
}
