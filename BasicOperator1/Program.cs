using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BasicOperator1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] massiv = new int[10];
            int sum = 0;
            int arifm = 0;
            int chet = 0;
            Random random = new Random();
            for (int i = 0; i < massiv.Length; i++)
            {
                massiv[i] = random.Next(1, 20);
                if (massiv[i] % 2 == 0)
                {
                    chet++;
                }
            }
            for (int i = 0; i < massiv.Length; i++)
            {
                sum = sum + massiv[i];
            }
            arifm = sum / 10;
            Console.WriteLine("Массив: ");
            for (int i = 0; i < massiv.Length; i++)
            {
                Console.Write(massiv[i] + " ");
            }
            Console.WriteLine($"Сумма элементов массива: {sum}");
            Console.WriteLine($"Среднее арифметическое: {arifm}");
            Console.WriteLine($"Количество четных чисел: {chet}");

        }
    }
}
