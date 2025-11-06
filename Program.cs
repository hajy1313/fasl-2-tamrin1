using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace tamrin_1_fasl_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int num1;
            int num2;
            int num3;
            bool flag1 = int.TryParse(Console.ReadLine(), out num1);
            bool flag2 = int.TryParse(Console.ReadLine(), out num2);
            bool flag3 = int.TryParse(Console.ReadLine(), out num3);
            if (flag1 == false || flag2 == false || flag3 == false)
            {
                Console.WriteLine("invalid input");
            }
            else if(num1 > num2 && num1 > num3 && Math.Pow(num1, 2) == Math.Pow(num2, 2) + Math.Pow(num3, 2))

            {
                Console.WriteLine("Yes");
            }

            else if (num2 > num1 && num2 > num3 && Math.Pow(num2, 2) == Math.Pow(num1, 2) + Math.Pow(num3, 2))
            {
                Console.WriteLine("Yes");
            }

            else if (num3 > num2 && num3 > num1 && Math.Pow(num3, 2) == Math.Pow(num2, 2) + Math.Pow(num1, 2))
            {
                Console.WriteLine("Yes");
            }
            else
            {
                Console.WriteLine("No");
            }


        }
    }
}
