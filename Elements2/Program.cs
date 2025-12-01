using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Elements2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===Массив строк:");
            string[] books =
            {
                    "№1-Мальчики-Чехов-1887-4,6-Рассказ",
                    "№2-Пари-Чехов-1889-4,9-Роман",
                    "№3-ДамаССобачкой-Чехов-1899-4,8-Рассказ",
                    "№4-Крыжовник-Чехов-1898-4,7-Рассказ",
                    "№5-Хамелеон-Чехов-1884-4,7-Рассказ",
                    "№6-Ванька-Чехов-1886-4,7-Рассказ",
                    "№7-ВишневыйСад-Чехов-1904-4,3-Комедия",
                    "№8-Пари-Чехов-1889-4,9-Роман"
            };
            foreach (string book in books)
            {
                Console.WriteLine(book);
            }
            int max = 0;
            string maxstring = "";
            for (int i = 0; i < books.Length; i++)
            {
                if (max < books[i].Length)
                {
                    max = books[i].Length;
                    maxstring = books[i];
                }
            }

            Console.WriteLine("");

            Console.WriteLine($"Длина самой длинной строки: {max}; Строка: {maxstring}");

            Console.WriteLine("");

            Console.WriteLine("Выберите желаемую подстроку:");
            string stringa = Console.ReadLine();
            var stringb = books.Where(x => x.Contains(stringa));
            foreach (string b in stringb)
            {
                Console.WriteLine(b);
            }

            Console.WriteLine("");
            Console.WriteLine("Введите подстроку для первого индекса вхождения:");
            string stringc = Console.ReadLine();
            var stringd = books.Where(y => y.Contains(stringc)).First();
            int index = 0;
            for (int i = 0; i < books.Length; i++)
            {
                if (books[i].Contains(stringc))
                {
                    index = i;
                    break;
                }
            }
            Console.WriteLine($"Индекс подстроки: {index}; Подстрока: {stringd}");
        }
    }
}
