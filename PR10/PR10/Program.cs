using System;

namespace PR10
{
    class Program
    {
        static void Main()
        {
            while (true)
            {
                Console.WriteLine("Практическая работы №10");
                Console.WriteLine("1 - Задание №1");
                Console.WriteLine("2 - Задание №2");
                Console.WriteLine("0 - Выход из программы");

                Console.Write("Ваш выбор: ");
                int v = int.Parse(Console.ReadLine());

                switch (v)
                {
                    case 0:
                        break;
                    case 1:
                        Z1.Run();
                        break;
                    case 2:
                        Z2.Run();
                        break;
                    default:
                        Console.WriteLine("Неверный ввод");
                        break;
                }
            }
        }
    }
}