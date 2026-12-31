using System;

class Program
{
    static void Main()
    {
        int sum = 0;
		Console.Write("enter ending value: ");
		int n = Convert.ToInt32(Console.ReadLine());
        for (int i = 0; i <= n; i += 2)
        {
            Console.Write(i + " ");
            sum += i;
        }

        Console.WriteLine("\nSum = " + sum);
    }
}