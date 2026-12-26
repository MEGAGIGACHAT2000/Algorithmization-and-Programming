using System;
using System.Collections.Generic;
using System.Text;

namespace PR14
{
    public class Z1
    {
        public static void Run()
        {
            Console.WriteLine("Задание №1 вариант №2");
            Console.Write("Введите значение x: ");
            string vvodx = Console.ReadLine();
            Console.Write("Введите значение y: ");
            string vvody = Console.ReadLine();
            Console.Write("Введите значение z: ");
            string vvodz = Console.ReadLine();

            double x = double.Parse(vvodx);
            double y = double.Parse(vvody);
            double z = double.Parse(vvodz);

            Console.WriteLine("Результаты решения: ");

            if (int.TryParse(vvodx, out int ix) && (int.TryParse(vvody, out int iy)) && int.TryParse(vvodz, out int iz))
            {
                Console.WriteLine($"Метод-перегрузка: {peregr(ix, iy, iz):F3}");
            }
            else
            {
                Console.WriteLine($"Метод-функция: {rashet(x, y, z):F3}");
            }
            proc(x, y, z, out double res);
            Console.WriteLine($"Метод-процедур: {res:F3}");
            Console.ReadLine();

        }
        static void proc(double x, double y, double z, out double a)
        {
            a = rashet(x, y, z);
        }
        static double rashet(double x, double y, double z)
        {
            double min1 = min(x, Math.Exp(y), z);
            double min2 = min(y, Math.Pow(2, x), Math.Pow(z, 2));
            double min3 = min(z, 20, 3 * x);

            return (min1 + min2) / min3;
        }
        static double min(double a, double b, double c)
        {
            double min = a;
            if (b < min) min = b;
            if (c < min) min = c;
            return min;
        }
        static double peregr(int x, int y, int z)
        {
            Console.WriteLine("Перегрузка для целых чисел");
            return rashet((double)x, (double)y, (double)z);
        }
    }
}
