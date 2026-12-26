using System;

namespace PR9
{
    class Z2
    {
        static void Main(string[] args)
        {
            while (true)
            {
                double e = 0.01;
                double x;

                Console.Write("Введите значение x: ");

                while (!double.TryParse(Console.ReadLine(), out x) || Math.Abs(x) <= 1)
                {
                    Console.WriteLine("Ошибка! x по модулю должно быть больше 1: ");
                }

                double f = Math.Log(Math.Abs(x + 1.0 / x - 1.0));

                double s = 0;
                double a = 2.0 / x;
                double n = 0;

                Console.WriteLine("Итерация | Слагаемое     | Сумма              | F(x)");

                do
                {
                    s += a;
                    n++;

                    Console.WriteLine($"{n,-8} | {a,-13:F3} | {s,-18:F3} | {f,-23:F3}");

                    a = a * (2.0 * n - 1) / (2.0 * n + 1) / (Math.Pow(x, 2));
                }
                while (Math.Abs(a) >= e);

                Console.ReadKey();
            }
        }
    }
}