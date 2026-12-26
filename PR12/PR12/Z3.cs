using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;

namespace PR12
{
    public class Z3
    {
        public static void Run()
        {
            Console.WriteLine("Задание №3");

            Dictionary<string, List<double>> students = new Dictionary<string, List<double>>();
            students.Add("Борис", new List<double> { 5, 4, 4});
            students.Add("Олег", new List<double> { 3, 2, 5});
            students.Add("Кристина", new List<double> { 4, 3, 3});
            students.Add("Вероника", new List<double> { 5, 4, 3});
            students.Add("Фредерик", new List<double> { 5, 3, 5});

            Console.WriteLine("Журнал успеваемости студентов");
            foreach (var st in students)
            {
                Console.WriteLine($"{st.Key}: {string.Join(", ", st.Value)}");
            }

            string student = "Вероника";
            if (students.ContainsKey(student))
            {
                double av = students[student].Average();
                Console.WriteLine($"Средний балл студента {student}: {av:F2}");
            }

            string studAddGr = "Фредерик";
            double nGr = 3;

            if ( students.ContainsKey(studAddGr))
            {
                students[studAddGr].Add(nGr);
                Console.WriteLine($"Студенту {studAddGr} добавлена оценка: {nGr}");
            }
            else
            {
                students.Add(studAddGr, new List<double> { nGr });
            }

            string nStud = "Юлия";
            double nStudGr = 4;

            students.Add(nStud, new List<double> { nStudGr });
            Console.WriteLine($"Добавлен новый студент: {nStud} с оценками: {nStudGr}");

            Console.WriteLine("Вывод средних баллов для студентов:");
            string[] stud = { "Борис", "Олег", "Кристина" };

            foreach (string s in stud)
            {
                if (students.ContainsKey(s))
                {
                    double a = students[s].Average();
                    Console.WriteLine($"{s}: {a:F2}");
                }
            }
        }
    }
}
