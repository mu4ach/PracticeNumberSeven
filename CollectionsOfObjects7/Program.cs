using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CollectionsOfObjects7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string[] products =
            {
                "Ноутбук Lenovo IdeaPad-59990-Электроника",
                "Кофеварка Philips-4990-Бытовая техника",
                "Книга Чистый Код-1290-Книги",
                "Рюкзак городской-2490-Аксессуары",
                "Наушники Sony-8990-Электроника"
            };
            Console.WriteLine("===Массив продуктов===");
            foreach (string product in products)
            {
                Console.WriteLine($"{product.Split('-')[0]} {product.Split('-')[1]} {product.Split('-')[2]}");
            }
            Console.WriteLine();
            Console.WriteLine("Введите категорию по которой делать фильтрацию: ");
            string category = Console.ReadLine();
            foreach (string product in products)
            {
                if (product.Split('-')[2] == category)
                {
                    Console.WriteLine($"{product.Split('-')[0]} {product.Split('-')[1]} {product.Split('-')[2]}");
                }
            }
            Console.WriteLine();
            Console.WriteLine("Введите последовательно ценовой диапазон в формае [от] и [до]");
            int rangemin = Convert.ToInt32(Console.ReadLine());
            int rangemax = Convert.ToInt32(Console.ReadLine());
            foreach (string product in products)
            {
                if (Convert.ToInt32(product.Split('-')[1]) <= rangemax && Convert.ToInt32(product.Split('-')[1]) >= rangemin)
                {
                    Console.WriteLine($"{product.Split('-')[0]} {product.Split('-')[1]} {product.Split('-')[2]}");
                }
            }
            Console.WriteLine();
            Console.WriteLine("Сортировка по цене по возрастанию: ");
            var Sorting = products.OrderBy(x => Convert.ToInt32(x.Split('-')[1]));
            foreach (string product in Sorting)
            {
                Console.WriteLine($"{product.Split('-')[0]} {product.Split('-')[1]} {product.Split('-')[2]}");
            }
        }
    }
}