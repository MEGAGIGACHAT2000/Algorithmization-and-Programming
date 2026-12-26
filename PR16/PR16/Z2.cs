using System;
using System.Collections.Generic;
using System.Text;

namespace PR16
{
    public class Z2
    {
        static void print(int n)
        {
            if (n < 10)
            {
                Console.Write(n + " ");
                return;
            }
            print(n / 10);
            Console.WriteLine((n%10) + " ");
        }
        public static void Run()
        {
            Console.WriteLine("Задание №2, Вариант №8");
            Console.Write("Введите значение начала интервала: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Введите значение конца интервала: ");
            int b = int.Parse(Console.ReadLine());

            if (a > b)
            {
                int t = a;
                a = b;
                b = t;
            }
            Console.WriteLine($"Вывод цифр в интервале от {a} до {b}");
            for (int i = a; i <= b; i++)
            {
                Console.Write($"{i} - ");
                print(i);
                Console.WriteLine();
            }
        }
    }
}
