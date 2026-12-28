import java.util.*;
abstract class plan
{
	abstract void startupsc();
	void startgpsc()
	{
		System.out.println("hard work");
	}
}
class imp extends plan
{
	void startupsc()
	{
		System.out.println("new book");
	}
}
class abst_plan
{
	public static void main(String args[])
	{
			imp obj=new imp();
			obj.startupsc();
			obj.startgpsc();
		
	}
}