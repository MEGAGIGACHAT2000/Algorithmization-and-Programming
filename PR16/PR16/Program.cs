using System;

namespace PR16
{
    public class Program
    {
        public static void Main()
        {
            while (true)
            {
                Console.WriteLine("Практическая работа №16");
                Console.WriteLine("Варианты выбора:");
                Console.WriteLine("1 - решение задания №1");
                Console.WriteLine("2 - решение задания №2");
                Console.Write("Ваш выбор: ");
                int p = int.Parse(Console.ReadLine());

                switch (p)
                {
                    case 1:
                        Z1.Run();
                        break;
                    case 2:
                        Z2.Run();
                        break;
                    default:
                        Console.WriteLine("Ошибка! Такого варианта нет");
                        break;
                }

                Console.ReadLine();
                Console.ReadKey();
            }
        }
    }
}