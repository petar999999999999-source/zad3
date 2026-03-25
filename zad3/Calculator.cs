using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zad3
{
    internal class Calculator
    {
        public static double Add(double a, double b)
        {
            return a + b;
        }

        public static double Subtract(double a, double b)
        {
            return a - b;
        }

        public static double Multiply(double a, double b)
        {
            return a * b;
        }

        public static double Divide(double a, double b)
        {
            if (b == 0)
            {
                Console.WriteLine("Грешка: Деление на нула!");
                return 0;
            }
            return a / b;
        }

       
        public static double Power(double x, int n)
        {
            double result = 1;

            for (int i = 0; i < n; i++)
            {
                result *= x;
            }

            return result;
        }

        
        public static double Sqrt(double x)
        {
            if (x < 0)
            {
                Console.WriteLine("Грешка: отрицателно число!");
                return 0;
            }
            return Math.Sqrt(x);
        }
    }
}

