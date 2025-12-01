using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Numerical3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random random = new Random();
            Console.WriteLine("===Массив вещественных чисел:");
            double[] numbers = new double[15];
            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] = random.Next(-10000, 10000);
                numbers[i] = numbers[i] * 0.01;
                Console.Write($"|| {numbers[i]} ");
            }
            Console.WriteLine("");

            double max = numbers.Max();
            double min = numbers.Min();
            Console.WriteLine($"Максимальное число: {max}; Минимальное число: {min}");

            Console.WriteLine("");
            double dif = max - min;
            Console.WriteLine($"Разность максимального и минимального числа: {dif}");

            Console.WriteLine("");
            double average = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                average = average + numbers[i];
            }
            average = average / 15;
            Console.WriteLine($"Среднее арифметическое число: {average}");
            int ni = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] > average)
                {
                    ni++;
                }
            }
            double[] numbersaverage = new double[ni];
            ni = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] > average)
                {
                    numbersaverage[ni] = numbers[i];
                    ni++;
                }
            }

            Console.WriteLine("Числа, которые больше среднего арифметического числа: ");
            for (int i = 0; i < numbersaverage.Length; i++)
            {
                Console.Write($"{numbersaverage[i]} ");
            }
            Console.WriteLine();
        }
    }
}
