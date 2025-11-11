using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace five5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите число:");
            int n = Convert.ToInt32(Console.ReadLine());
            int sum = 0;
            while (n > 0)
            {
                if (n % 2 == 0 && n % 3 != 0) 
                {
                    sum = (sum + n);
                }
            }
            Console.WriteLine(sum);
        }

    }
}
