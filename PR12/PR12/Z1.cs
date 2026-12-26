using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace PR12
{
    public class Z1
    {
        public static void Run()
        {
            Console.WriteLine("Задание №1");

            List<int> n = new List<int>();

            Console.Write("Введите количество целых чисел в списке: ");
            int c = int.Parse(Console.ReadLine());

            for (int i = 0; i < c; i++)
            {
                Console.Write($"Введите число {i + 1}: ");
                int num = int.Parse(Console.ReadLine());
                n.Add(num);
            }

            Console.WriteLine("Содержимое списка: " + string.Join(", ", n));

            if (n.Count > 0)
            {
                Console.WriteLine("Сумма чисел в списке = " + n.Sum());
                Console.WriteLine("Среднее значение чисел в списке = " + n.Average());
                Console.WriteLine("Максимальный элемент списка = " + n.Max());
                Console.WriteLine("Минимальный элемент списка = " + n.Min());
            }

            n.RemoveAll(a => a % 2 == 0);
            Console.WriteLine("Список после удаления четных чисел = " + string.Join(", ", n));

            n.Sort();
            Console.WriteLine("Сортировка списка = " + string.Join(", ", n));

            n.Clear();
            bool z = n.Count == 0;
            Console.WriteLine("Список очистен " + z);
        }
    }
}
