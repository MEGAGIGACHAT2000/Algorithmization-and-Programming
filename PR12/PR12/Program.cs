using System;

namespace PR12
{
    public static class Program
    {
        static void Main()
        {
            while (true)
            {
                Console.WriteLine("Практическая работа №12");
                Console.WriteLine("Выберите задание");
                Console.WriteLine("1 - Задание №1");
                Console.WriteLine("2 - Задание №2");
                Console.WriteLine("3 - Задание №3");
                Console.WriteLine("0 - Выход из программы");
                Console.Write("Ваш выбор: ");
                int q = int.Parse(Console.ReadLine());

                switch (q)
                {
                    case 0:
                        break;
                    case 1:
                        Z1.Run();
                        break;
                    case 2:
                        Z2.Run();
                        break;
                    case 3:
                        Z3.Run();
                        break;
                    default:
                        Console.WriteLine("Ошибка! Такого вариант нет");
                        break;
                }
            }
        }
    }
}