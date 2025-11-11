using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace five4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int n = Convert.ToInt32(Console.ReadLine());
            int i = 0;
            while (n > 0)
            {
                int c = n % 10;
                i = i * 10 + c;
                n = n / 10;
            }    
            Console.WriteLine(i);
        }
    }
}
