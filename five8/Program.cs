using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace five8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int prev = Convert.ToInt32(Console.ReadLine());
            int n = 0;
            int count = 0;
            while (n == 0)
            {
                int a = Convert.ToInt32(Console.ReadLine());
                if (a == 0)
                {
                    n = 1;
                }
                else
                {
                    if (a > prev)
                    {
                        count++;
                    }
                    prev = n;
                }
 
            }
            Console.WriteLine(count);

            
        }
    }
}
