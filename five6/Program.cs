using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace five6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int a = 0;
            int b = 0;
            int n = Convert.ToInt32(Console.ReadLine());
            while (n != 0)
            {
                if (n > 0)
                {
                    a++;
                }
                else if (n < 0)
                {
                    b++;
                }
                n = Convert.ToInt32(Console.ReadLine());
            }
            int result = a - b;
            Console.WriteLine(result);
        }
    }
}
