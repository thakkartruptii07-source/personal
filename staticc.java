class staticc{
	
	public static void main(String args[])
	{
		staticc obj=new staticc();
		obj.nonstatic();
		sstatic();
	}
	void nonstatic()
	{
		System.out.println("i am non-static...created to my object");
	}
	static void sstatic()
	{
		System.out.println("i m static...not create my object");
	}
}