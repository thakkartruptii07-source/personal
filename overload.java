class overload
{
	public static void main(String args[])
	{
		add(03,30);
		add(10,25,35);
		add(8,7.5f);
	}
	static void add(int a,int b)
	{
		System.out.println("a+b=" +(a+b));
	}
	static void add(int a,int b,int c)
	{
		System.out.println("a+b+c=" +(a+b+c));
	}
	static void add(int a,float b)
	{
		System.out.println("a+b=" +(a+b));
	}
}
	