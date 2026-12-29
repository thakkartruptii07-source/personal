using System;

class Program
{
    static void Main()
    {
		Console.Write("enter ending value: ");
		int n = Convert.ToInt32(Console.ReadLine());
        for (int i = 2; i <= n; i++)
        {
            int count = 0;

            for (int j = 1; j <= i; j++)
            {
                if (i % j == 0)
                    count++;
            }

            if (count == 2)
                Console.Write(i + " ");
        }
    }
}