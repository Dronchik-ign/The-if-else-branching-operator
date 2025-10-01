using System;
using System.Globalization;

namespace meow
{
    internal static class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            int a;
            while (true)
            {
                Console.WriteLine("Введіть значення a:");
                string? input = Console.ReadLine();
                if (int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out a) && a >= 0)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Значення введено некоректно. Введіть невід'ємне ціле число.");
                }
            }

            int x;
            while (true)
            {
                Console.WriteLine("Введіть значення x:");
                string? input = Console.ReadLine();
                if (int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out x) && x >= 0)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Значення введено некоректно. Введіть невід'ємне ціле число.");
                }
            }

            int t;
            while (true)
            {
                Console.WriteLine("Введіть значення t (не 0):");
                string? input = Console.ReadLine();
                if (int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out t) && t != 0)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Значення введено некоректно. t не може бути нулем.");
                }
            }

            int result1 = -a * x * t;
            Console.WriteLine("Результат: " + result1);

            Console.WriteLine("Завдання 2");
            float c;
            while (true)
            {
                Console.WriteLine("Введіть значення c (>= 0):");
                string? input = Console.ReadLine();
                if (float.TryParse(input, NumberStyles.Float | NumberStyles.AllowThousands, CultureInfo.InvariantCulture, out c) && c >= 0f)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Введене значення некоректне. Введіть невід'ємне число.");
                }
            }

            double b = a + x / 2;
            Console.WriteLine("Результат: " + b);

            Console.WriteLine("Завдання 3");

            double c1 = c * 2 + x / 2;
            Console.WriteLine("Результат: " + c1);
        }
    }
}