using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace five3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите номер телефона:");
            string phoneNumber = Console.ReadLine();
            int hasSeven = 0;
            int hasZero = 0;
            int i = 0;
            while (i < phoneNumber.Length)
            {
                char digit = phoneNumber[i];
                if (digit == 7)
                    hasSeven = 1;
                if (digit == 0)
                    hasZero = 1;
                i++;
            }
            if (hasSeven == 1 && hasZero == 0)
                Console.WriteLine("yes");
            else
                Console.WriteLine("no");
        }
    }
}
