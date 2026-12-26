using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prog7
{
    class Programm
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Попасть в мишень");
            Console.Write("Введите x: ");
            double x = Convert.ToDouble(Console.ReadLine());
            Console.Write("Введите y: ");
            double y = Convert.ToDouble(Console.ReadLine());

            if (Math.Pow(x, 2) + (Math.Pow((y -1), 2)) <= 1 && (y <= (1 - Math.Pow(x, 2))))
            {
                bool a = true;
            }
            else
            {
                bool a = false;
            }

            Console.WriteLine($"{a}");
            Console.ReadLine();
            Console.WriteLine("Для выхода нажмите любую клавишу");
            Console.ReadKey();
        }
    }
}