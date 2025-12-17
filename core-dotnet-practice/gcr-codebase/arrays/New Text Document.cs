using System;

class Program
{
    static void Main()
    {
        int[] arr1 = { 1, 2, 3 };
        int[] arr2 = { 4, 5, 6 };
        int[] sum = new int[arr1.Length];

        for (int i = 0; i < arr1.Length; i++)
        {
            sum[i] = arr1[i] + arr2[i];
        }

        Console.WriteLine("Sum of arrays:");
        foreach (int value in sum)
        {
            Console.Write(value + " ");
        }
    }
}
