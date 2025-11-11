using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace five
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите числа");
            int n = Convert.ToInt32(Console.ReadLine());
            Console.WriteLine("Кол-во четверок:");
            int count = 0;
            while (n > 0)
            {
                if (n % 10 == 4)
                    count++;
                n /= 10;
            }
            Console.WriteLine(count);
        }
    }
}
