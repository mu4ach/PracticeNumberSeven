using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EffectiveSearch5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===Массив сотрудников:");
            string[] employeers =
            {
                "Бариев Ислам Искандерович-Директор",
                "Лукманов Айназ Маратович-Секретарь",
                "Киселева Агния Владиславовна-Разработчик С#",
                "Зиннатуллина Дина Артышевна-Дизайнер",
                "Мантель Джессика Александровна-Разработчик С#",
                "Курмакаев Камиль Дамирович-Уборщик",
            };
            foreach (string employee in employeers)
            {
                Console.WriteLine($"{employee.Split('-')[0]} - {employee.Split('-')[1]}");
            }
            Console.WriteLine();
            Console.WriteLine("Введите желаемую должность: ");
            string introducedjobtitle = Console.ReadLine();
            var jobtitle = employeers.Where(x => x.Split('-')[1] == introducedjobtitle);
            Console.WriteLine($"Сотрудники с должность {introducedjobtitle}: ");
            foreach (string title in jobtitle)
            {
                Console.WriteLine(title.Split('-')[0]);
            }
            Console.WriteLine();
            Console.WriteLine("Введите букву: ");
            string letter = Console.ReadLine();
            Console.WriteLine($"Сотрудник с фамилией на букву [{letter}]");
            foreach (string line in employeers)
            {
                if (line.StartsWith(letter))
                {
                    Console.WriteLine(line.Split('-')[0]);
                }
            }
            Console.WriteLine();
            var Alphabet = employeers.OrderBy(x => x.Split('-')[0]);
            foreach (string line in Alphabet)
            {
                Console.WriteLine($"{line.Split('-')[0]} - {line.Split('-')[1]}");
            }
        }
    }
}
