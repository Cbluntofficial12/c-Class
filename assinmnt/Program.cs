using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assinmnt
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine(Math.Max(10, 20));//30, 40, 12, 14, 16, 18, 22, 24, 28, 55, 57, 23));
            int [] numbers = { 10, 20, 30, 40, 12, 14, 16, 18, 22, 24, 28, 55, 57, 23 };
            int max = numbers.Max();
            Console.WriteLine($"Maximum Value: {max}");


            //ass 2

        }
    }
}
