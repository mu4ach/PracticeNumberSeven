using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComplexProcessing9
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===Массив системы учета студентов:");
            Console.WriteLine("Фамилия Имя Отчество");
            Console.WriteLine("Математика | Физика | Русский язык | Литература | ОАИП");
            string[] students =
            {
                "Бариев Ислам Искандерович-3-3-5-3-4",
                "Лукманов Айназ Маратович-2-2-2-2-2",
                "Киселева Агния Владиславовна-5-5-5-5-5",
                "Зиннатуллина Дина Артышевна-4-5-4-5-4",
                "Мантель Джессика Александровна-5-4-5-4-5",
            };
            string[] subjects = { "Математика", "Физика", "Русский язык", "Литература", "ОАИП" };
            int numStudents = students.Length;
            int numSubjects = subjects.Length;
            foreach (string student in students)
            {
                Console.WriteLine($"{student.Split('-')[0]}");
                Console.Write($"{student.Split('-')[1]} {student.Split('-')[2]} {student.Split('-')[3]}" +
                    $" {student.Split('-')[4]} {student.Split('-')[5]}");
                Console.WriteLine("");
            }
            Console.WriteLine("Задайте средний балл в формате [0,00]: ");
            double averageselect = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Студенты со средним баллом выше заданного: ");
            foreach (string student in students)
            {
                double totalScore = 0;
                for (int i = 1; i <= numStudents; i++)
                {
                    totalScore = totalScore + Convert.ToDouble(student.Split('-')[i]);
                }
                totalScore = totalScore / (students.Length);
                if (totalScore > averageselect)
                {
                    Console.WriteLine($"{student.Split('-')[0]}: {totalScore:F2}");
                }
            }
            double[] subjectTotals = new double[numSubjects];

            foreach (string student in students)
            {
                for (int i = 0; i < numSubjects; i++)
                {
                    subjectTotals[i] += Convert.ToDouble(student.Split('-')[i + 1]);
                }
            }
            double maxAvg = 0;
            string bestSubject = "";
            for (int i = 0; i < numSubjects; i++)
            {
                double currentAvg = subjectTotals[i] / numStudents;
                if (currentAvg > maxAvg)
                {
                    maxAvg = currentAvg;
                    bestSubject = subjects[i];
                }
            }
            Console.WriteLine("");
            Console.WriteLine($"Предмет с наивысшим средним баллом: {bestSubject} ({maxAvg:F2})");
            double[] studentsTotalAverages = new double[numStudents];
            string[] studentNames = new string[numStudents];
            for (int j = 0; j < numStudents; j++)
            {
                studentNames[j] = students[j].Split('-')[0];
                double totalScore = 0;
                for (int i = 1; i <= numSubjects; i++)
                {
                    totalScore += Convert.ToDouble(students[j].Split('-')[i]);
                }
                studentsTotalAverages[j] = totalScore / numSubjects;
            }

            for (int i = 0; i < numStudents - 1; i++)
            {
                for (int j = 0; j < numStudents - 1 - i; j++)
                {
                    if (studentsTotalAverages[j] < studentsTotalAverages[j + 1])
                    {
                        double tempAvg = studentsTotalAverages[j];
                        studentsTotalAverages[j] = studentsTotalAverages[j + 1];
                        studentsTotalAverages[j + 1] = tempAvg;

                        string tempName = studentNames[j];
                        studentNames[j] = studentNames[j + 1];
                        studentNames[j + 1] = tempName;
                    }
                }
            }

            for (int i = 0; i < numStudents; i++)
            {
                Console.WriteLine($"{i + 1}. {studentNames[i]}: Средний балл = {studentsTotalAverages[i]:F2}");
            }
            Console.WriteLine("");
            for (int i = 0; i < numStudents; i++)
            {
                if (studentsTotalAverages[i] <= 2.49)
                {
                    Console.WriteLine($"{studentNames[i]} - двоечник(-ца). Средний балл = {studentsTotalAverages[i]:F2}");
                }
                else if (studentsTotalAverages[i] >= 4.6)
                {
                    Console.WriteLine($"{studentNames[i]} - отличник(-ца). Средний балл = {studentsTotalAverages[i]:F2}");
                }
            }
        }
    }
}
