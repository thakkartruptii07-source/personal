using System;
class tarr
{
	static void Main()
	{
		int[,] arr={{45,55,14},{76,43,75}};;
		for(int i=0;i<arr.Length; i++)
		{
			for(int j=0;j<arr.GetLength(1);j++)
			{
				Console.WriteLine(arr[i,j]);
			}
		}
	}
}