using System;
namespace copy_constructor
{
	class program
	{
		int i;
		public program(int a)
		{
			i=a;
			Console.WriteLine("original:" +i);
		}
		public program(program ob)
		{
			i=ob.i;
			Console.WriteLine("copy: "+i);
		}
		static void Main(String[] args)
		{
			program obj=new program(30);
			program obj1=new program(obj);
		}
	}
}