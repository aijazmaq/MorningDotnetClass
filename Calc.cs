using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MorningDotnetClass
{
    public class Calc
    {
        private int number, numer2, result;

        public void PerformCalculation()
        {
            Console.WriteLine("Enter first number: ");
            number = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Enter second number: ");
            numer2 = Convert.ToInt32(Console.ReadLine());

            result = number + numer2;
            Console.WriteLine($"The result is: {result}");
        }

        public int Add(int a, int b)
        {
            int a1 = a;
            int b1 = b;
            int sum = a1/ b1 ;
            return sum;
        }
    }
}
