using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace five7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int sum = 0;
            int count = 0;
            while (true) 
            {
                int n = Convert.ToInt32(Console.ReadLine());
                if (n == 0)
                {
                    break;
                }
                sum = sum + n;
                count++;
            }
            double result = sum / count;
            Console.WriteLine(result);



            
        }
    }
}
