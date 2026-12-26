using System;

namespace PR13
{
    public class Program
    {
        public static void Main()
        {
            while (true)
            {
                Console.WriteLine("Практическая работа №13");
                Console.WriteLine("Перечень заданий:");
                Console.WriteLine("1 - Задание на 5, вариант №3");
                Console.WriteLine("2 - Дополнительное задание");
                Console.Write("Ваш выбор: ");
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
                        Console.WriteLine("Ошибка! Такого варианта нет");
                        break;
                }
            }
        }
    }
}