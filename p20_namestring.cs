using System;

class Program
{
    static void Main()
    {
		Console.Write("enter number of name: ");
		int n = Convert.ToInt32(Console.ReadLine());
        string[] names = new string[n];
		Console.WriteLine();
        Console.WriteLine("Enter names:");

        for (int i = 0; i < n; i++)
        {
            names[i] = Console.ReadLine();
        }
		Console.WriteLine();
        Console.WriteLine("Names are:");

        foreach (string name in names)
        {
            Console.WriteLine(name);
        }
    }
}