using System;
using System.Collections.Generic;
using System.Text;

namespace PR14
{
    public class Z2
    {
        public static void Run()
        {
            Console.WriteLine("Задание №2 вариант №14");
            double[] A = inp(8, "A");
            double[] B = inp(10, "B");
            double[] C = inp(9, "C");

            double Asum = sum(A);
            double Bsum = sum(B);
            double Csum = sum(C);

            print(Asum, Bsum, Csum);

            Console.ReadLine();
        }
        static double[] inp(int n, string name)
        {
            double[] arr = new double[n];
            Console.WriteLine($"Введите значения элементов массива {name} (размер массива: {n})");
            for (int i = 0; i < n; i++)
            {
                Console.Write($"{name}[{i+1}] = ");
                arr[i] = double.Parse(Console.ReadLine());
            }
            return arr;
        }
        static double sum(double[] arr)
        {
            double s = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                s += arr[i] * arr[i];
            }
            return s;
        }
        static void print(double a, double b, double c)
        {
            Console.WriteLine("\nПромежуточные результаты: ");
            Console.WriteLine($"Сумма квадратов массива A: {a:F2}");
            Console.WriteLine($"Сумма квадратов массива B: {b:F2}");
            Console.WriteLine($"Сумма квадратов массива C: {c:F2}");

            if (c == 0)
            {
                Console.WriteLine("\nОшибка! Деление на ноль невозможно");
            }
            else
            {
                double r = (a + b) / c;
                Console.WriteLine($"Результат: {r}");
            }
        }
    }
}
