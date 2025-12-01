using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace temperature6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] monthlyTemperatures = new int[28];
            Random Random = new Random();
            for (int i = 0; i < monthlyTemperatures.Length; i++)
            {
                monthlyTemperatures[i] = Random.Next(-30, 30);
            }
            Console.WriteLine("Температуры за месяц:");
            for (int i = 0; i < monthlyTemperatures.Length; i++)
            {
                Console.WriteLine($"День {i + 1}: {monthlyTemperatures[i]}°C");
            }
            Console.WriteLine();
            double minaverage = 100;
            double maxaverage = -100;
            int coldestweeknum = 0;
            int warmestweeknum = 0;
            double average = 0;
            for (int weeks = 0; weeks < 4; weeks++)
            {
                double sum = 0;
                for (int days = 0; days < 7; days++)
                {
                    sum = sum + monthlyTemperatures[weeks * 7 + days];
                }
                average = sum / 7;
                Console.WriteLine($"Неделя {weeks + 1}: Средняя температура = {average:F2} °C ");
                if (average < minaverage)
                {
                    minaverage = average;
                    coldestweeknum = weeks + 1;
                }
                if (average > maxaverage)
                {
                    maxaverage = average;
                    warmestweeknum = weeks + 1;
                }
            }
            Console.WriteLine($"Самая холодная неделя: Неделя {coldestweeknum} ({minaverage:F2} °C)");
            Console.WriteLine($"Самая теплая неделя: Неделя {warmestweeknum} ({maxaverage:F2} °C)");
            double sum1 = 0;
            for (int i = 0; i < monthlyTemperatures.Length; i++)
            {
                sum1 = sum1 + monthlyTemperatures[i];
            }
            Console.WriteLine();
            double averagemonthtemp = sum1 / 28;
            Console.WriteLine($"Средняя температура за месяц: {averagemonthtemp:F2}");
            Console.WriteLine("Дни, когда  температура выше средней: ");
            for (int i = 0; i < monthlyTemperatures.Length; i++)
            {
                if (monthlyTemperatures[i] > averagemonthtemp)
                {
                    Console.WriteLine($"День {i + 1}: {monthlyTemperatures[i]}°C");
                }
            }
            Console.WriteLine();
            int countFrost = 0; // до -15
            int countCold = 0;  // от -15 до 0
            int countWarm = 0;  // от 0 до 15
            int countHot = 0;   // от 15
            for (int i = 0; i < monthlyTemperatures.Length; i++)
            {
                if ((monthlyTemperatures[i] < -15))
                {
                    countFrost++;
                    Console.WriteLine($"День {i + 1} морозный");
                }
                else if ((monthlyTemperatures[i] >= -15 && monthlyTemperatures[i] < 0))
                {
                    countCold++;
                    Console.WriteLine($"День {i + 1} холодный");
                }
                else if ((monthlyTemperatures[i] >= 0 && monthlyTemperatures[i] < 15))
                {
                    countWarm++;
                    Console.WriteLine($"День {i + 1} теплый");
                }
                else
                {
                    countHot++;
                    Console.WriteLine($"День {i + 1} жаркий");
                }
            }
            Console.WriteLine($"Диапазон 'Мороз (ниже -15°C)': {countFrost} дней.");
            Console.WriteLine($"Диапазон 'Холодно (-15°C до 0°C)': {countCold} дней.");
            Console.WriteLine($"Диапазон 'Тепло (0°C до 15°C)': {countWarm} дней.");
            Console.WriteLine($"Диапазон 'Жарко (выше 15°C)': {countHot} дней.");
        }
    }
}
