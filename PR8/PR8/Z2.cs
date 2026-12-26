using System;
using System.Collections.Generic;
using System.Text;

namespace PR8
{
    public class Z3
    {
        static void Main(string[] args)
        {

            Console.WriteLine("Задание 3, вариант 8");
            while (true)
            {
                Console.Write("Введите который час: ");
                int h = int.Parse(Console.ReadLine());

                Console.Write("Введите сколько минут: ");
                int m = int.Parse(Console.ReadLine());

                Console.Write("Введите сколько секунд: ");
                int s = int.Parse(Console.ReadLine());

                try
                {
                    if (h >= 0 && h <= 23 && m >= 0 && m <= 59 && s >= 0 && s <= 59)
                    {
                        Console.WriteLine($"Часы показывают: {h}:{m}:{s}");
                    }
                    else
                    {
                        throw new Exception($"Такого времени как {h}:{m}:{s} не существует");
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ошибка формата");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Не предвиденная ошибка {ex.Message}");
                }
                finally
                {
                    Console.WriteLine("Программа выполнена");
                    Console.ReadLine();
                }
            }

        }
    }
}
