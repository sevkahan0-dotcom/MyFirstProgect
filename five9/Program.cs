using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace five9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num = Convert.ToInt32(Console.ReadLine());
            int prev = num;
            int i = 0;

            while (num != 0)
            {
                if ((prev > 0 && num < 0) || (prev < 0 && num > 0))
                {
                    i++;
                }
                prev = num;
                num = Convert.ToInt32(Console.ReadLine());
            }
            Console.WriteLine(i);
        }
    }
}
