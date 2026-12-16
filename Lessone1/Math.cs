using System;
using System.Collections.Generic;
using System.Text;

namespace Leason1
{
    public class Math
    {
        public double Sum(double[] numbers)
        {
            var result = 0.0;

            foreach (var elem in numbers) 
            {
                result += elem;
            }

            return result;
        }


        public double Max(double[] numbers)
        {
            var result = 0.0;

            foreach(var elem in numbers)
            {
                if(result < elem)
                {
                    result = elem;
                }
            }

            return result;
        }

        public double Min(double[] numbers)
        {
            var result = 0.0;

            foreach (var elem in numbers)
            {
                if (result > elem)
                {
                    result = elem;
                }
            }

            return result;
        }

        public double Factorial(int number)
        {
            double result = 1;

            for(int i = number; i > 1; i--)
            {
                result *= i;
            }            

            return result;
        }
    }
}
