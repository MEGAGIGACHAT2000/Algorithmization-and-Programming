using System;
using System.Collections.Generic;
using System.Text;

namespace PR11
{
    public class Z1
    {
        public static void Run()
        {
            Console.WriteLine("Задание №1");
            
            Random rnd = new Random();
            int a = rnd.Next(3, 10);
            int b = rnd.Next(3, 10);

            if (a == b)
            {
                b++;
            }
            
            Random r = new Random();
            int[] A = new int[a];
            for (int i = 0; i < a; i++)
            {
                A[i] = r.Next(-99, 100);
            }

            Console.WriteLine("Ваш первый массив: " + string.Join(", ", A));

            Random rn = new Random();
            int[] B = new int[b];
            for (int i = 0; i < b; i++)
            {
                B[i] = rn.Next(-99, 100);
            }

            Console.WriteLine("Ваш второй массив: " + string.Join(", ", B));

            Array.Sort(A);
            Console.WriteLine("" + string.Join(", ", A));
            Array.Sort(B);
            Console.WriteLine("" + string.Join(", ", B));

            int[] C = new int[a + b];
            int u = 0;
            int j = 0;
            int k = 0;

            while (u < a && j < b)
            {
                if (A[u] <= B[j])
                {
                    C[k] = A[u];
                    u++;
                }
                else
                {
                    C[k] = B[j];
                    j++;
                }
                k++;
            }

            while (u < a)
            {
                C[k] = A[u];
                u++;
                k++;
            }

            while (j < b)
            {
                C[k] = B[j];
                j++;
                k++;
            }
            Console.WriteLine("Результат слияния массивов: " + string.Join (", ", C));
        }
    }
}
