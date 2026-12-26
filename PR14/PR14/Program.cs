using System;

namespace PR14
{
    public class Program
    {
        public static void Main()
        {
            while (true)
            {
                Console.WriteLine("Практическая работа №14");
                Console.WriteLine("Выберите решение");
                Console.WriteLine("1 - Задание №1");
                Console.WriteLine("2 - Задание №2");
                Console.WriteLine("3 - Задание с одной звездочкой");
                Console.WriteLine("4 - Задание с двумя звездочками");
                Console.WriteLine("5 - Задание с двумя звездачками с цветами");
                Console.Write("Ваш выбор: ");
                int s = int.Parse(Console.ReadLine());

                switch (s)
                {
                    case 1:
                        Z1.Run();
                        break;
                    case 2:
                        Z2.Run();
                        break;
                    case 3:
                        Zv1.Run();
                        break;
                    case 4:
                        Zv2.Run();
                        break;
                    case 5:
                        Zv2sCvet.Run();
                        break;
                    default:
                        Console.WriteLine("Ошибка выбора");
                        break;
                }
            }
        }
    }
}
