using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Modification4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] numbers = new int[10];
            Random random = new Random();
            int zeronumber = 0;
            Console.WriteLine("Исходный массив: ");
            for (int i = 0; i < numbers.Length; i++)
            {
                numbers[i] = random.Next(0, 10);
                if (numbers[i] != 0)
                {
                    zeronumber++;
                }
                Console.Write($"{numbers[i]}");
            }
            int[] numbersnozero = new int[zeronumber];
            zeronumber = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] != 0)
                {
                    numbersnozero[zeronumber] = numbers[i];
                    zeronumber++;

                }
            }
            Console.WriteLine();
            Console.WriteLine("Массив без нулей: ");
            for (int i = 0; i < numbersnozero.Length; i++)
            {
                Console.Write($"{numbersnozero[i]} ");
            }

        }
    }
}
