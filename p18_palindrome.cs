using System;

class Program
{
    static void Main()
    {
        Console.Write("enter ending value: ");
		int n = Convert.ToInt32(Console.ReadLine());
        int temp = n;
        int rev = 0;

        while (n > 0)
        {
            int digit = n % 10;
            rev = rev * 10 + digit;
            n = n / 10;
        }

        if (temp == rev)
            Console.WriteLine("Palindrome Number");
        else
            Console.WriteLine("Not Palindrome");
    }
}