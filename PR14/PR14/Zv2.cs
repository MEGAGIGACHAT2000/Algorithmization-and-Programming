using System;
using System.Collections.Generic;
using System.Text;

namespace PR14
{
    public class Zv2
    {
        enum Color { White, Blue, Red }
        public static void Run()
        {
            Console.WriteLine("Задача с двумя звездочками");

            Color[] perv = { Color.White, Color.Blue, Color.Blue, Color.Red, Color.Red, Color.White };
            print(perv, "До сортировки: ");
            sort(perv);
            print(perv, "После сортировки: ");
            Color[] vtor = { Color.White, Color.White, Color.Blue, Color.Red, Color.Red, Color.Blue };
            print(vtor, "До сортировки: ");
            sort(vtor);
            print(vtor, "После сортировки: ");
            Color[] tret = { Color.Blue, Color.White, Color.Blue, Color.Red, Color.Red, Color.White };
            print(tret, "До сортировки: ");
            sort(tret);
            print(tret, "После сортировки: ");

            Console.ReadLine();
        }
        static void sort(Color[] c)
        {
            int l = 0;
            int m = 0;
            int h = c.Length - 1;

            while (m <= h)
            {
                if (c[m] == Color.White)
                {
                    obmen(c, l, m);
                    l++;
                    m++;
                }
                else if (c[m] == Color.Blue)
                {
                    m++;
                }
                else
                {
                    obmen(c, m, h);
                    h--;
                }
            }
        }
        static void obmen(Color[] a, int i, int j)
        {
            Color t = a[i];
            a[i] = a[j];
            a[j] = t;
        }
        static void print(Color[] c, string nazv)
        {
            Console.Write($"{nazv}: ");
            foreach (var v in c)
            {
                string cvet = v == Color.White ? "Белый" : (v == Color.Blue ? "Синий" : "Красный");
                Console.Write($"{cvet}, ");
            }
            Console.WriteLine();
        }
    }
}
