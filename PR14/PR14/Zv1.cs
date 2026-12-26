using System;
using System.Collections.Generic;
using System.Text;

namespace PR14
{
    public class Zv1
    {
        public static void Run()
        {
            Console.WriteLine("Задача со звездочкой");
            double[] v0 = { 10.0, 9.5, 9.25, 9.0, 8.5 };
            double[] a = { 1.0, 1.2, 1.4, 1.6, 1.8 };
            double[] times = { 2.25, 4.0 };

            foreach (double t  in times)
            {
                Console.WriteLine($"\nРезультаты через {t} часа: ");
                double[] dist = alldist(v0, a, t);

                for (int i = 0; i < dist.Length; i++)
                {
                    Console.WriteLine($"Спортсмен {i+1} пробежал {dist[i]:F2} км");
                }

                minmax(dist, out double max, out string maxMes, out double min, out string minMes);
                Console.WriteLine($"Максимальное расстояние: {max:F2} км ({maxMes})");
                Console.WriteLine($"Минимальное расстояние: {min:F2} км ({minMes})");
            }

            Console.ReadLine();
        }
        static double distance(double v0, double a, double t)
        {
            return v0 * t + (a * Math.Pow(t, 2)) / 2.0;
        }
        static double[] alldist(double[] v0, double[] a, double t)
        {
            double[] dist = new double[v0.Length];
            for (int i = 0; i < v0.Length; i++)
            {
                dist[i] = distance(v0[i], a[i], t);
            }
            return dist;
        }
        static void minmax(double[] dist, out double max, out string maxMes, out double min, out string minMes)
        {
            max = 0;
            min = double.MaxValue;
            maxMes = "";
            minMes = "";

            for (int i = 0; i < dist.Length; i++)
            {
                for (int j = i + 1; j < dist.Length; j++)
                {
                    double rasst = Math.Abs(dist[i] - dist[j]);

                    if (rasst > max)
                    {
                        max = rasst;
                        maxMes = $"Между спортсменами {i+1} и {j+1}";
                    }

                    if (rasst < min)
                    {
                        min = rasst;
                        minMes = $"Между спортсменами {i + 1} и {j + 1}";
                    }
                }
            }
        }
    }
}
