using System;
class program
{
	static void Main()
	{
		int a=10, b=20;
		Console.WriteLine("before swap :");
		Console.WriteLine("a"+a);
		Console.WriteLine("b"+b);
		a=a+b;
		a=a-b;
		a=a-b;
		Console.WriteLine("after swap :");
		Console.WriteLine("a"+a);
		Console.WriteLine("b"+b);
	}
}