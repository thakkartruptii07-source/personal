using System;
class obj_type
{
		static void Main()
		{
				object text="good";
				object number=5757;
				object long_num=30.57;
				Console.WriteLine("type is" +text.GetType());
				Console.WriteLine("type is" +number.GetType());
				Console.WriteLine("type is" +long_num.GetType());
		}
}