using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StatisticaProcessing8
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("===Массив результатов тестирования:");
            string[] testing =
            {
                "Бариев Ислам Искандерович-60",
                "Лукманов Айназ Маратович-77",
                "Киселева Агния Владиславовна-100",
                "Зиннатуллина Дина Артышевна-80",
                "Мантель Джессика Александровна-90",
                "Бариев Ислам Искандерович-60",
                "Лукманов Айназ Маратович-77",
                "Киселева Агния Владиславовна-100",
                "Зиннатуллина Дина Артышевна-80",
                "Мантель Джессика Александровна-90"
            };
            foreach (string idc in testing)
            {
                Console.WriteLine($"{idc.Split('-')[0]} {idc.Split('-')[1]}");
            }
            Console.WriteLine();
            var line = testing.OrderBy(x => Convert.ToInt32(x.Split('-')[1]));
            double mediana = 0;
            int count = 1;
            if (testing.Length % 2 == 0)
            {
                foreach (string test in line)
                {
                    if (count == testing.Length / 2)
                    {
                        mediana = mediana + Convert.ToDouble(test.Split('-')[1]);
                    }
                    if (count == testing.Length / 2 + 1)
                    {
                        mediana = mediana + Convert.ToDouble(test.Split('-')[1]);
                    }
                    count++;
                }
                mediana = mediana / 2;
            }
            if (testing.Length % 2 == 1)
            {
                foreach (string test in line)
                {
                    if (count == testing.Length / 2)
                    {
                        mediana = mediana + Convert.ToDouble(test.Split('-')[1]);
                    }
                    count++;
                }
            }
            Console.WriteLine($"Медиана: {mediana}");
            double sum = 0;
            foreach (string test in line)
            {
                sum = sum + Convert.ToInt32(test.Split('-')[1]);
            }
            double average = sum / testing.Length;
            double SquaredDifferences = 0;
            foreach (string test in line)
            {
                double difference = Convert.ToInt32(test.Split('-')[1]) - average;
                SquaredDifferences += difference * difference;
            }
            double variance = SquaredDifferences / (testing.Length - 1);
            double std = Math.Sqrt(variance);
            Console.WriteLine($"Стандартное отклонение: {std:F2}");
            int tenprocent = testing.Length * 10 / 100;
            var top = testing.OrderByDescending(x => Convert.ToInt32(x.Split('-')[1])).Take(tenprocent);
            foreach (string test in top)
            {
                Console.WriteLine($"Топ 10 процентов: {test.Split('-')[0]} {test.Split('-')[1]}");
            }
            Console.WriteLine("=== Группировка результатов по интервалам:");
            int[] minBounds = { 0, 60, 75, 90 };
            int[] maxBounds = { 59, 74, 89, 100 };
            string[] labels = {
                "0–59 (Неудовлетворительно)",
                "60–74 (Удовлетворительно)",
                "75–89 (Хорошо)",
                "90–100 (Отлично)"
            };
            for (int i = 0; i < minBounds.Length; i++)
            {
                int min = minBounds[i];
                int max = maxBounds[i];
                string label = labels[i];
                int countInInterval = 0;
                string scoresInInterval = "";
                foreach (string record in testing)
                {
                    int score = Convert.ToInt32(record.Split('-')[1]);
                    if (score >= min && score <= max)
                    {
                        countInInterval++;
                        if (scoresInInterval == "")
                        {
                            scoresInInterval = Convert.ToString(score);
                        }
                        else
                        {
                            scoresInInterval += ", " + score;
                        }
                    }
                }
                Console.WriteLine($"{label}: {countInInterval} чел. ({scoresInInterval})");
            }
        }
    }
}
