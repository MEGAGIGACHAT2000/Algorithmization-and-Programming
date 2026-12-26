using System;

namespace PR11
{
    static class Program
    {
        static void Main()
        {
            while (true)
            {
                Console.WriteLine("Практическая работа №11");
                Console.WriteLine("1 - Задание №1");
                Console.WriteLine("2 - Задание №2");
                int n = int.Parse(Console.ReadLine());

                switch (n)
                {
                    case 1:
                        Z1.Run();
                        break;
                    case 2:
                        Z2.Run();
                        break;
                    default:
                        Console.WriteLine("Введите либо 1, либо 2");
                        break;
                }

                Console.ReadLine();
                Console.ReadKey();
            }
        }
    }
}