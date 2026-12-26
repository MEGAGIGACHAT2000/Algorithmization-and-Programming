using System;
using System.Collections.Generic;
using System.Text;

namespace PR11
{
    public class Z2
    {
        public static void Run()
        {
            Console.WriteLine("Задание №2");

            Random r = new Random();
            int l = 15;
            int[] A = new int[l];

            for (int i = 0; i < l; i++)
            {
                A[i] = r.Next(0, 30);
            }

            Console.WriteLine("Исходный массив: " + string.Join(", ", A));
            Console.Write("Введите любое число: ");
            int x = int.Parse(Console.ReadLine());

            for (int i = 0; i < A.Length; i++)
            {
                int c = A[i];
                int g = 2;
                if (c < x)
                {
                    g = 0;
                }
                else if (c == x)
                { 
                    g = 1; 
                }

                int j = i - 1;
                while (j >= 0)
                {
                    int p = 2;
                    if (A[j] < x)
                    {
                        p = 0;
                    }
                    else if (A[j] == x)
                    {
                        p = 1;
                    }

                    if (p <= g)
                    {
                        break;
                    }
                    A[j - 1] = A[j];
                    j--;
                }

                A[j + 1] = c;
            }

            Console.WriteLine("Массив после перестановки относительно X = " + string.Join(", ", A));
            Console.Write("Введите начало промежутка a = ");
            int a = int.Parse(Console.ReadLine());
            Console.Write("Введите конец промежутка b = ");
            int b = int.Parse(Console.ReadLine());
            if (a > b)
            {
                int t = a;
                a = b;
                b = t;
            }
            int k = 0;
            for (int i = 0; i < A.Length; i++)
            {
                if (A[i] < a || A[i] > b)
                {
                    A[k++] = A[i];
                }
            }
            Array.Resize(ref A, k);

            Console.WriteLine("Массив после удаления элементов, вхожящих в промежуток = " + string.Join(", ", A));

            int z = 0;
            for (int i = 0; i < A.Length; i++)
            {
                if (i % 5 == 0)
                {
                    z++;
                }
            }
            int old = A.Length;
            Array.Resize(ref A, old + z);

            int s = old - 1;
            int d = A.Length - 1;
            while (s >= 0)
            {
                if (s % 5 == 0)
                {
                    A[d--] = 0;  
                }
                A[d--] = A[s];
                s--;
            }

            Console.WriteLine("Итоговый массив = " + string.Join(", ", A));
        }
    }
}
