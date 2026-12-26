using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace PR12
{
    public class Z2
    {
        public static void Run()
        {
            Console.WriteLine("Задание №2");

            Dictionary<int, string> BookPhone = new Dictionary<int, string>();
            BookPhone.Add(111, "Олег");
            BookPhone.Add(222, "Бенедикт");
            BookPhone.Add(333, "Варфаламей");
            BookPhone.Add(444, "Фома");
            BookPhone.Add(555, "Кристиано");
            BookPhone.Add(666, "Боба");

            Console.WriteLine("Телефонный справочник");
            foreach(var a  in BookPhone)
            {
                Console.WriteLine($"Абонент: {a.Key} - Номер телефона: {a.Value}");
            }

            Console.WriteLine("Введите номер телефона для поиска: ");
            int s = int.Parse(Console.ReadLine());

            if (BookPhone.TryGetValue(s, out string sName) )
            {
                Console.WriteLine("Найденный абонент: " + sName);
            }
            else
            {
                Console.WriteLine("Абонент не найден");
            }

            BookPhone.Remove(s);
            Console.WriteLine("Осталось записей в справочнике: " + BookPhone.Count);
        }
    }
}
