using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace static_memberfunc
{
    class Program
    {
        public static int mul(int a,int b,int c)
        {
            return a * b * c;
        }
        static void Main(string[] args)
        {
            Console.WriteLine(Program.mul(10, 10, 2));
            Console.ReadLine();
        }
    }
}
