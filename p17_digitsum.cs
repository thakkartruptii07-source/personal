using System;

class Program
{
    static void Main()
    {
        Console.Write("enter ending value: ");
		int n = Convert.ToInt32(Console.ReadLine());
        int sum = 0;

        while (n > 0)
        {
            int digit = n % 10;
            sum = sum + digit;
            n = n / 10;
        }

        Console.WriteLine("Sum of digits = " + sum);
    }
}