using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace static_datamember
{
    class Program
    {
        static int count;
        public Program()
        {
            count++;
        }
        static void Main(string[] args)
        {
            Program ps = new Program();
                Console.WriteLine(Program.count);
            Program ps1 = new Program();
                Console.WriteLine(Program.count);
            Program ps2 = new Program();
                Console.WriteLine(Program.count);
            Console.ReadLine();
        }
    }
}
