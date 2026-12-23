using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication1
{
    class Program
    {
        int id;
        string name;
        static void Main(string[] args)
        {
            Program ps = new Program();
            ps.id = 10;
            ps.name= "radha";
            Console.WriteLine(ps.id);
            Console.WriteLine(ps.name);
            Console.ReadLine();
        }
    }
}
