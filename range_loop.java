class range_loop
{
	public static void main(String args[])
	{
			range_loop user=new range_loop
			user.add(52,54,78,15,69,78,23,98,75);
	}
	void add(int...a)
	{
			int sum=0;
			int item=0;
			for(int b : a)
			{
					sum+=b;
					item++;
			}
			System.out.println(sum);
			System.out.println(item);
	}
}