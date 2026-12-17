using System;
using System.Globalization;
using System.Text;

namespace LanguageCourses
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            bool running = true;

            while (running)
            {
                Console.Clear();
                Console.WriteLine("=== Курси іноземних мов ===");
                Console.WriteLine("1 — довідка про предметну область");
                Console.WriteLine("2 — табулювання вартості навчання зі знижкою");
                Console.WriteLine("3 — таблиця відвідуваності за групами та днями");
                Console.WriteLine("0 — вихід з програми");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAbout();
                        Pause();
                        break;
                    case "2":
                        ShowTuitionTable();
                        Pause();
                        break;
                    case "3":
                        Console.WriteLine("Поки не зроблено.");
                        Pause();
                        break;
                    case "0":
                        running = false;
                        break;
                    default:
                        Console.WriteLine("Немає такого пункту меню. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }

            Console.WriteLine("Роботу завершено. До побачення!");
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу для повернення в меню...");
            Console.ReadKey(true);
            Console.Clear();
        }

        static void ShowAbout()
        {
            Console.WriteLine("Тема проєкту: №15. Курси іноземних мов");
            Console.WriteLine("Сутності: Користувач, Слухач (головна), Рівень (довідник).");
            Console.WriteLine("\nПоля головної сутності «Слухач»:");
            Console.WriteLine("  1. номер договору   (string)   — унікальний номер договору");
            Console.WriteLine("  2. прізвище         (string)   — прізвище слухача");
            Console.WriteLine("  3. мова             (string)   — іноземна мова навчання");
            Console.WriteLine("  4. код рівня        (int)      — посилання на довідник рівнів");
            Console.WriteLine("  5. група            (string)   — назва навчальної групи");
            Console.WriteLine("  6. дата початку     (DateTime) — дата початку навчання");
            Console.WriteLine("  7. оплачено місяців (int)      — кількість оплачених місяців");
            Console.WriteLine("  8. поточний бал     (double)   — поточний бал успішності");
            Console.WriteLine("\nПідсумкова величина: середній бал по кожній групі.");
        }

        static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                {
                    string normalized = input.Trim().Replace(',', '.');
                    if (double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
                        && value >= min && value <= max)
                    {
                        return value;
                    }
                }
                Console.WriteLine($"Помилка: введіть число в межах від {min} до {max}.");
            }
        }

        static double CalculateTuitionCost(double months, double basePricePerMonth)
        {
            double discountPercent = months * 2.0;
            if (discountPercent > 30.0)
            {
                discountPercent = 30.0;
            }
            return months * basePricePerMonth * (1.0 - discountPercent / 100.0);
        }

        static void PrintTuitionTable(double startMonths, double endMonths, double step, double basePricePerMonth)
        {
            Console.WriteLine($"\nТабулювання вартості навчання (базова ціна: {basePricePerMonth:F2} грн/міс.)");
            Console.WriteLine("Знижка зростає на 2% за кожен місяць (максимум 30%).\n");

            Console.WriteLine($"{"Місяці",12} | {"Вартість (грн)",16}");
            Console.WriteLine(new string('-', 32));

            for (double months = startMonths; months <= endMonths + 1e-9; months += step)
            {
                double totalCost = CalculateTuitionCost(months, basePricePerMonth);
                Console.WriteLine($"{months,12:F2} | {totalCost,16:F2}");
            }
        }

        static void ShowTuitionTable()
        {
            double basePricePerMonth = ReadDouble("Введіть базову ціну за 1 місяць (грн, 100-50000): ", 100.0, 50000.0);
            double fromMonths = ReadDouble("Введіть початкову кількість місяців (0.5-24): ", 0.5, 24.0);
            double toMonths = ReadDouble("Введіть кінцеву кількість місяців (від початкової до 24): ", fromMonths, 24.0);
            double step = ReadDouble("Введіть крок (0.1-6): ", 0.1, 6.0);

            PrintTuitionTable(fromMonths, toMonths, step, basePricePerMonth);
        }
    }
}