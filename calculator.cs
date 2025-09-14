using System;

namespace SimpleCalculator
{
    public class Calculator
    {
        public double Add(double m, double n)
        {
            return m + n;
        }

        public double Subtract(double m, double n)
        {
            return m - n;
        }

        public double Multiply(double m, double n)
        {
            return m * n;
        }

        public double Divide(double m, double n)
        {
            if (n == 0)
            {
                throw new DivideByZeroException("Cannot divide by zero.");
            }
            return m / n;
        }
    }
}
 
