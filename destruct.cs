using System;
namespace destructor
{
		class program
		{
				public program()
				{
						Console.WriteLine("constructor");
						
				}
				~program()
				{
						Console.WriteLine("destructor");
				}
				static void Main(string[] args)
				{
						program obj=new program();
						obj=null;
						GC.Collect();
				}
		}
}