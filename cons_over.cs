using System;
namespace overload
{
	class program
	{
		int age;
		string name;
		public program()
		{
			age=0;
			name="unknown";
		
		}
		public program(string n1)
		{
			age=10;
			this.name=n1;
		}
		public program(int a1,string n1)
		{
			this.age=a1;
			this.name=n1;
		}
		public void display()
		{
			Console.WriteLine("name=="+name);
			Console.WriteLine("age=="+age);
		}
	}
	class demo
	{
		static void Main(string[] args)
		{
			program p1=new program();
			program p2=new program("trupti");
			program p3=new program(82,"trupti");
			
			p1.display();
			p2.display();
			p3.display();
		}
	}
}