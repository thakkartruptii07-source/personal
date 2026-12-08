namespace myFnamespace
{
	class one
	{
		public void get()
		{
			System.Console.Writeln("get method");
		}
	}
}
namespace mySnamespace
{
	class two
	{
		public void show()
		{
			System.Console.Writeln("show method");
		}
    }
}
namespace mythirdnamespace
{
	using myFnamespace;
	using mySnamespace;
	public class three
	{
		static void Main()
		{
			myFnamespace.one obj=new myFnamespace.one();
			mySnamespace.two obj1=new mySnamespace.two();
			obj.get();
			obj1.show();
		}
	}
}