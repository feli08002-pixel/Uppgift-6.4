using System;

namespace Uppgift_6._4
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine(Potens(3, 2));
        }

        static double Potens(double bas, int exponent)
        {
            double svar = 1;
            for (int i = 0; i < exponent; i++)
                svar *= bas;
            return svar;
        }
    }
}
