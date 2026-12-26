using System;
using System.Collections.Generic;
using System.Text;

namespace PR13
{
    public class Z2
    {
        public static void Run()
        {
            Console.WriteLine("Дополнительное задание");
            Console.Write("Введите количество строк");
            int n = int.Parse(Console.ReadLine());
            Console.Write("Введите количество столбцов");
            int m = int.Parse(Console.ReadLine());
            Random rnd = new Random();
            int[,] X = new int[n, m];

            Console.WriteLine("");
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < m; j++)
                {
                    X[i, j] = rnd.Next(-99, 100);
                    Console.Write($"{X[i,j]}\t");
                }
                Console.WriteLine();
            }

            int[] minR = new int[n];
            int[] maxR = new int[n];
            for (int i = 0; i < n; i++)
            {
                minR[i] = X[i, 0];
                maxR[i] = X[i, 0];
                for (int j = 0; j < m; j++)
                {
                    if (X[i, j] < minR[i]) minR[i] = X[i, j];
                    if (X[i, j] > maxR[i]) maxR[i] = X[i, j];
                }
            }

            int[] minC = new int[m];
            int[] maxC = new int[m];
            for (int j = 0; j < m; j++)
            {
                minC[j] = X[0, j];
                maxC[j] = X[0, j];
                for (int i = 0;i < n; i++)
                {
                    if (X[i, j] < minC[j]) minC[j] = X[i, j];
                    if (X[i, j] > maxC[j]) maxC[j] = X[i, j];
                }
            }

            List<string> sabP = new List<string>();

            for (int i = 0; i < n; i++)
            {
                for (int j = 0;j < m; j++)
                {
                    bool minRmaxC = (X[i, j] == minR[i] && X[i, j] == maxC[j]);
                    bool maxRminC = (X[i, j] == maxR[i] && X[i, j] == minC[j]);

                    if (minRmaxC ||  maxRminC)
                    {
                        sabP.Add($"Значение: {X[i, j]} (строка: {i+1}, столбца: {j+1})");
                    }
                }
            }

            if (sabP.Count == 0)
            {
                Console.WriteLine("В данной матрице седловых точек нет");
            }
            else
            {
                Console.WriteLine($"Количество седловых точек: {sabP.Count}");
                foreach (string p in sabP)
                {
                    Console.WriteLine(p);
                }
            }
        }
    }
}
