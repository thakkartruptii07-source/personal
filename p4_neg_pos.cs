using System;
class program
{
	static void Main()
	{
		
		Console.WriteLine("enter number");
		int n=Convert.ToInt32(Console.ReadLine());
		if(n>0)
		{
				Console.WriteLine("positive number");
		}
		else if(n<0)
		{
				Console.WriteLine("negative number");
		}
		else 
		{
				Console.WriteLine("zero");
		}
	}
}