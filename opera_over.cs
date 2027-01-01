using System;
namespace overload
{
	class operatorr
	{
		int a,b;
		public operatorr(int a1, int a2)
		{
			a=a1;
			b=a2;
		}
		public static operatorr operator -(operatorr op)
		{
				op.a= -op.a;
				op.b= -op.b;
				return op;
		}
		public void display()
		{
				Console.WriteLine("a=="+a);
				Console.WriteLine("b=="+b);
		}
		static void Main(String[] args)
		{
 class program()
 {
		
 static void main()
 {
			obj=-obj;
			obj.display();
   	operatorr obj=new operatorr(-30,03);
			operatorr obj=new operatorr(30,-03);
			
		}
	}
}
