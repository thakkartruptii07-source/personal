using System;

class Program
{
    static void Main()
    {
        int n;

        do
        {
            Console.Write("Enter a number: ");
            n = Convert.ToInt32(Console.ReadLine());

        } while (n != 0);

        Console.WriteLine("Zero entered");
    }
}