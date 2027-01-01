using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ref_and_out
{
    class cls
    {
        public void display(ref int a,out int b)
        {
            a = 56;
            b = 98;
        }
    }
    class program
    {
        static void Main(string[] args)
        {
            int x = 15, y = 10;
            cls obj = new cls();
            Console.WriteLine("x==" + x +" "+ "y==" + y);
            obj.display(ref a,out b);
            Console.WriteLine("x==" + x + " "+ "y==" + y);
            Console.ReadLine();
        }
    }
}
