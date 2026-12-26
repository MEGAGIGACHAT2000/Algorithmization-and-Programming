using System;

namespace LibPR15
{
    public class ClassLib
    {
        public static double[] inp(int n, string name)
        {
            double[] arr = new double[n];
            Console.WriteLine($"Введите значения элементов массива {name} (размер массива: {n})");
            for (int i = 0; i < n; i++)
            {
                Console.Write($"{name}[{i + 1}] = ");
                arr[i] = double.Parse(Console.ReadLine());
            }
            return arr;
        }
        public static double sum(double[] arr)
        {
            double s = 0;
            for (int i = 0; i < arr.Length; i++)
            {
                s += arr[i] * arr[i];
            }
            return s;
        }
        public static void print(double a, double b, double c)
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
