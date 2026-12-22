import java.util.*;
class array
{
	public static void main(String args[])
	{
		Scanner sc=new Scanner(System.in);
		int array[]=new int[3];
		for(int a=0;a<=2;a++)
		{
			array[a]=sc.nextInt();
			System.out.println(array[a]);

			
		}
		Arrays.sort(array);
			System.out.println("large number"+array[2]);
			
			System.out.println("small number"+array[0]);
	}
}