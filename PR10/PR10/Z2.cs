using System;
using System.Diagnostics;

namespace PR10
{
    static class Z2
    {
        public static void Run()
        {
            Console.WriteLine("Задание №2");
            Console.Write("Введите размер массива: ");
            int n = int.Parse(Console.ReadLine());

            Random r = new Random();
            int[] s = new int[n];
            for (int i = 0; i < n; i++)
            {
                s[i] = r.Next(-99, 100);
            }

            Console.WriteLine("Ваш массив: " + string.Join(", ", s));

            int[] a = (int[])s.Clone();
            Stopwatch sw = Stopwatch.StartNew();
            QuickSort(a, 0, a.Length - 1);
            sw.Stop();

            Console.WriteLine("Метод быстрой сортировки");
            Console.WriteLine("Время: " + sw.Elapsed.TotalMilliseconds + " мс");
            Console.WriteLine("Отсортированный массив: " + string.Join(", ", a));
            Console.WriteLine("Проверка: " + (Sorted(a) ? "ок" : "ошибка"));
            
            int[] b = (int[])s.Clone();
            Stopwatch stwa = Stopwatch.StartNew();
            SelectionSort(b);
            stwa.Stop();

            Console.WriteLine("Метод выбора");
            Console.WriteLine("Время: " + stwa.Elapsed.TotalMilliseconds + " мс");
            Console.WriteLine("Отсортированный массив: " + string.Join(", ", b));
            Console.WriteLine("Проверка: " + (Sorted(b) ? "ок" : "ошибка"));
        }

        //метод выстрой сортировки
        static void QuickSort(int[] a, int l, int r)
        {
            if (l >= r) return;

            int p = a[r];
            int i = l - 1;

            for (int j = l; j < r; j++)
            {
                if (a[j] < p)
                {
                    i++;
                    int t = a[i];
                    a[i] = a[j];
                    a[j] = t;
                }
            }

            int t1 = a[i + 1];
            a[i + 1] = a[r];
            a[r] = t1;

            QuickSort(a, l, i);
            QuickSort(a, i + 2, r);
        }

        //метод сортировки выбора
        static void SelectionSort(int[] a)
        {
            for (int i = 0; i < a.Length; i++)
            {
                int min = i;
                for (int j = i + 1; j < a.Length; j++)
                {
                    if (a[j] < a[min]) min = j;
                }
                int t = a[i];
                a[i] = a[min];
                a[min] = t;
            }
        }

        //метод проверки на праивльную сортировку
        static bool Sorted(int[] a)
        {
            for (int i = 1; i < a.Length; i++)
            {
                if (a[i -1] > a[i]) return false;
            }
            return true;
        }
    }
}