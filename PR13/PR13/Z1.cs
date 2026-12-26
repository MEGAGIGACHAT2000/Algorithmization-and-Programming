using System;
using System.Collections.Generic;
using System.Text;

namespace PR13
{
    public class Z1
    {
        public static void Run()
        {
            const int n = 6;
            const int m = 9;
            int[,] A = new int[n, m];
            Random r = new Random();

            Console.WriteLine("Вариант №3, задание на 5");
            Console.WriteLine("Исходная матрица: ");
            for (int a = 0; a < n; a++)
            {
                for (int b = 0; b < m; b++)
                {
                    A[a, b] = r.Next(-99, 100);
                }
            }
            for (int a  = 0; a < n; a++)
            {
                for (int b = 0; b < m; b++)
                {
                    Console.Write($"{ A[a, b] }\t");
                }
                Console.WriteLine();
            }

            //поиск минимального элемента матрицы и его строки
            int min = A[0, 0];
            int minRow = 0;
            for (int a  = 0; a < n; a++)
            {
                for (int b = 0; b < m; b++)
                {
                    if (A[a, b] <  min)
                    {
                        min = A[a, b];
                        minRow = a;
                    }
                }
            }

            //нахождение среднеарифместического строки с минимальным элементом
            double rSum = 0;
            for (int b = 0; b < m; b++)
            {
                rSum += A[minRow, b];
            }
            double av = rSum / n;

            //перестановка
            for (int i  = 0; i < n / 2; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    int t = A[i, j];
                    A[i, j] = A[n - 1 - i, j];
                    A[n - 1 - i, j] = t;
                }
            }

            Console.WriteLine("Матрица после перестановки: ");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    Console.Write($"{ A[i, j]}\t");
                }
                Console.WriteLine();
            }

            Console.WriteLine($"Минимальный элемент = {min}, № его строки до перестановки = {minRow}");
            Console.WriteLine($"Среднее арифместическое элементов строки с минимальным элементом: {av:F3}");
        }
    }
}
