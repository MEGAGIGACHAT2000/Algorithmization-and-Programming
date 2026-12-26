using System;
using LibPR15;

namespace PR15
{
    public class Z2
    {
        public static void Main()
        {
            Console.WriteLine("Задание №2 вариант №14");
            double[] A = ClassLib.inp(8, "A");
            double[] B = ClassLib.inp(10, "B");
            double[] C = ClassLib.inp(9, "C");

            double Asum = ClassLib.sum(A);
            double Bsum = ClassLib.sum(B);
            double Csum = ClassLib.sum(C);

            ClassLib.print(Asum, Bsum, Csum);

            Console.ReadLine();
        }
    }
}