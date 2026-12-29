using System;

class Program
{
    static void Main()
    {
		 Console.Write("enter ending value: ");
		int n = Convert.ToInt32(Console.ReadLine());
        for (int i = 1; i <= n; i+=2)
            Console.Write(i + " ");
    }
}