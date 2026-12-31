using System;
namespace copy_constructor
{
	class program
	{
		static int i;
		static program()
		{
			Console.WriteLine("static:" +i);
		}
		static void Main(string[] args)
		{
			program obj=new program();
			
		}
	}
}
