using System;
namespace method_over
{
	class methodover
	{
		public int method()
		{
			return 0;			
		}
		public int method(int a,int b)
		{
			return a+b;			
		}
		public int method(int a,int b,int c)
		{
			return a+b+c;			
		}
		static void Main(String[] args)
		{
				methodover m_o = new methodover();
				Console.WriteLine(m_o.method());
				Console.WriteLine(m_o.method(03,03));
				Console.WriteLine(m_o.method(30,05));
		}
	}
}