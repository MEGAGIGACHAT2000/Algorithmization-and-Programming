using System;
using System.Collections.Generic;
using System.Text;

namespace PR10
{
    static class Z1
    {
        public static void Run()
        {
            Console.WriteLine("Задание 1, вариант №1");
            Console.Write("Введите размер вектора A: ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Введите размер вектора B: ");
            int b = int.Parse(Console.ReadLine());

            int[] A = new int[a];
            int[] B = new int[b];

            Console.Write("Выберите вариант заполнения: 1 - вручную, 2 - случайно ");
            int n = int.Parse(Console.ReadLine());

            switch (n)
            {
                case 1:
                    Console.WriteLine("Введите элементы вектора A: ");
                    for (int i = 0; i < a; i++)
                    {
                        A[i] = int.Parse(Console.ReadLine());
                    }

                    Console.WriteLine("Введите элементы вектора B: ");
                    for (int i = 0; i < b; i++)
                    {
                        B[i] = int.Parse(Console.ReadLine());
                    }
                    break;
                case 2:
                    Random r = new Random();
                    for (int i = 0; i < a; i++)
                    {
                        A[i] = r.Next(-99, 100);
                    }
                    for (int i = 0; i < b; i++)
                    {
                        B[i] = r.Next(-99, 100);
                    }
                    break;
                default:
                    Console.WriteLine("Неверный выбор: выберите либо 0, либо 1");
                    Console.ReadKey();
                    break;
            }

            Console.WriteLine("A = " + string.Join(", ", A));
            Console.WriteLine("B = " + string.Join (", ", B));

            int[] C = new int[a];
            int k = 0;

            for (int i = 0; i < a; i++)
            {
                if (A[i] % 2 != 0 && !InArray(B, A[i]))
                {
                    C[k] = A[i];
                    k++;
                }
            }

            int[] Cfin = new int[k];
            for (int i = 0; i < k; i++)
            {
                Cfin[i] = C[i];
            }
            Console.WriteLine("\nC = " + (k == 0 ? "пустой" : string.Join(", ", Cfin)));

            double p = 1;
            int c = 0;
            bool z = false;

            for (int i = 0; i < k;  ++i)
            {
                if (C[i] % 3 == 0)
                {
                    c++;
                    if (C[i] == 0)
                    {
                        z = true;
                    }
                    else
                    {
                        p *= C[i];
                    }
                }
            }

            double geom = Math.Pow(p, 1.0 / c);

            if (c != 0)
            {
                Console.WriteLine("\nКоличество элементов кратных 3 в векторе C: " + c);
            }
            else
            {
                Console.WriteLine("В векторе C нет элементов кратных трем");
            }

            if (p < 1) {
                Console.WriteLine("Среднее геометрическое элементов вектора неопределено");
            }
            else
            {
                Console.WriteLine("Среднее геометрическое = " + geom);
            }
        }

        //метод для проверки находится ли такой же элемент вектора A в векторе B
        static bool InArray(int[] ar, int val)
        {
            for (int i = 0; i < ar.Length; i++)
            {
                if (ar[i] == val) return true;
            }
            return false;
        }
    }
}
