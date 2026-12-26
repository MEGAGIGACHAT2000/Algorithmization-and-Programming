using System;
using System.Collections.Generic;
using System.Text;

namespace PR16
{
    public class Z1
    {
        static int sum(int n)
        {
            if (n<=1) return n;

            return n + sum(n - 1);
        }
        public static void Run()
        {
            Console.WriteLine("Задание №1, Вариант №8");
            Console.Write("Введите значение m: ");
            int m = int.Parse(Console.ReadLine());
            Console.Write("Введите значение k: ");
            int k = int.Parse(Console.ReadLine());

            int first = sum(m);
            int second = sum(2 * k);
            int res = first + second;

            Console.WriteLine($"Сумма от 1 до {m} = " + first);
            Console.WriteLine($"Сумма от 1 до {2*k} = " + second);
            Console.WriteLine($"Результирующая сумма = " + res);
        }
    }
}
