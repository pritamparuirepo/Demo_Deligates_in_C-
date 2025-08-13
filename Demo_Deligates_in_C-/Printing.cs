using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo_Deligates_in_C_
{
    // using delegate to invoke print for two types
    public delegate void printpage(string type);
    internal class Printing
    {
       
        public static void PrintPageA4size(string type)
        {
            Console.WriteLine($"Printing {type} page");
        }
        public static void PrintPageA5size(int type)
        {
            Console.WriteLine($"Printing {type} page");
        }

    }
}
