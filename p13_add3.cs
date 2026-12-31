using System;

class Program
{
    static void Main()
    {
        int sum = 0;
		Console.Write("enter ending value: ");
		int n = Convert.ToInt32(Console.ReadLine());
        for (int i = 1; i <= n; i += 3)
        {
            Console.Write(i + " ");
            sum += i;
        }

        Console.WriteLine("\nSum = " + sum);
    }
}