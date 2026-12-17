using System;
using System.Globalization;
using System.Text;

namespace LanguageCourses
{
    internal class Program
    {
        const int Capacity = 100;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            int[] ids = new int[Capacity];
            string[] contractNumbers = new string[Capacity];
            string[] lastNames = new string[Capacity];
            string[] languages = new string[Capacity];
            int[] levelCodes = new int[Capacity];
            string[] groups = new string[Capacity];
            DateTime[] startDates = new DateTime[Capacity];
            int[] paidMonths = new int[Capacity];
            double[] currentScores = new double[Capacity];

            int count = 0;
            int nextId = 1;
            bool running = true;

            while (running)
            {
                ShowMenu();
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        ShowAllListeners(ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores, count);
                        Pause();
                        break;
                    case "2":
                        AddListener(ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores, ref count, ref nextId, Capacity);
                        Pause();
                        break;
                    case "3":
                        SeedSampleListeners(ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores, ref count, ref nextId, Capacity);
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

        static void ShowMenu()
        {
            Console.Clear();
            Console.WriteLine("=== Курси іноземних мов ===");
            Console.WriteLine("1 — показати всі записи");
            Console.WriteLine("2 — додати запис");
            Console.WriteLine("3 — заповнити тестовими записами");
            Console.WriteLine("0 — вихід з програми");
            Console.Write("Ваш вибір: ");
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу для повернення в меню...");
            Console.ReadKey(true);
            Console.Clear();
        }

        static string ReadNonEmptyText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input))
                {
                    return input.Trim();
                }
                Console.WriteLine("Помилка: поле не може бути порожнім.");
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input) && int.TryParse(input.Trim(), out int value)
                    && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Помилка: введіть ціле число від {min} до {max}.");
            }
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
                Console.WriteLine($"Помилка: введіть число від {min} до {max}.");
            }
        }

        static DateTime ReadDate(string prompt)
        {
            string[] formats = { "dd.MM.yyyy", "d.M.yyyy", "yyyy-MM-dd" };
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(input) && DateTime.TryParseExact(
                    input.Trim(),
                    formats,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime date))
                {
                    return date;
                }
                Console.WriteLine("Помилка: введіть дату у форматі дд.мм.рррр (наприклад, 01.09.2026).");
            }
        }

        static void AppendRecord(
            int[] ids,
            string[] contractNumbers,
            string[] lastNames,
            string[] languages,
            int[] levelCodes,
            string[] groups,
            DateTime[] startDates,
            int[] paidMonths,
            double[] currentScores,
            ref int count,
            ref int nextId,
            int capacity,
            string contract,
            string lastName,
            string language,
            int levelCode,
            string group,
            DateTime startDate,
            int months,
            double score)
        {
            if (count >= capacity)
            {
                return;
            }

            ids[count] = nextId;
            contractNumbers[count] = contract;
            lastNames[count] = lastName;
            languages[count] = language;
            levelCodes[count] = levelCode;
            groups[count] = group;
            startDates[count] = startDate;
            paidMonths[count] = months;
            currentScores[count] = score;

            count++;
            nextId++;
        }

        static void AddListener(
            int[] ids,
            string[] contractNumbers,
            string[] lastNames,
            string[] languages,
            int[] levelCodes,
            string[] groups,
            DateTime[] startDates,
            int[] paidMonths,
            double[] currentScores,
            ref int count,
            ref int nextId,
            int capacity)
        {
            if (count >= capacity)
            {
                Console.WriteLine("Сховище заповнене. Додати новий запис неможливо.");
                return;
            }

            string contract = ReadNonEmptyText("Номер договору: ");
            string lastName = ReadNonEmptyText("Прізвище слухача: ");
            string language = ReadNonEmptyText("Мова навчання: ");
            int levelCode = ReadInt("Код рівня (1–6): ", 1, 6);
            string group = ReadNonEmptyText("Назва навчальної групи: ");
            DateTime startDate = ReadDate("Дата початку навчання (дд.мм.рррр): ");
            int months = ReadInt("Оплачено місяців (1–24): ", 1, 24);
            double score = ReadDouble("Поточний бал (0–100): ", 0.0, 100.0);

            AppendRecord(ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores, ref count, ref nextId, capacity, contract, lastName, language, levelCode, group, startDate, months, score);
            Console.WriteLine($"Додано запис №{ids[count - 1]} (договір {contract}).");
        }

        static void SeedSampleListeners(
            int[] ids,
            string[] contractNumbers,
            string[] lastNames,
            string[] languages,
            int[] levelCodes,
            string[] groups,
            DateTime[] startDates,
            int[] paidMonths,
            double[] currentScores,
            ref int count,
            ref int nextId,
            int capacity)
        {
            string[] sampleContracts = { "Д-101", "Д-102", "Д-103", "Д-104", "Д-105", "Д-106" };
            string[] sampleLastNames = { "Коваленко", "Бондар", "Ткаченко", "Шевчук", "Мельник", "Кравченко" };
            string[] sampleLanguages = { "Англійська", "Німецька", "Англійська", "Польська", "Німецька", "Англійська" };
            int[] sampleLevels = { 2, 1, 3, 2, 2, 4 };
            string[] sampleGroups = { "EN-B1-1", "DE-A1-1", "EN-B2-1", "PL-A2-1", "DE-A2-1", "EN-B1-1" };
            DateTime[] sampleDates =
            {
                new DateTime(2026, 9, 1),
                new DateTime(2026, 9, 3),
                new DateTime(2026, 9, 5),
                new DateTime(2026, 9, 7),
                new DateTime(2026, 9, 10),
                new DateTime(2026, 9, 1)
            };
            int[] sampleMonths = { 3, 2, 4, 2, 3, 3 };
            double[] sampleScores = { 84.5, 76.0, 91.0, 82.0, 79.5, 88.5 };

            int added = 0;
            for (int i = 0; i < sampleContracts.Length; i++)
            {
                if (count >= capacity)
                {
                    Console.WriteLine($"Досягнуто ліміт сховища ({capacity}). Додано записів: {added}.");
                    return;
                }

                AppendRecord(
                    ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores,
                    ref count, ref nextId, capacity,
                    sampleContracts[i], sampleLastNames[i], sampleLanguages[i], sampleLevels[i],
                    sampleGroups[i], sampleDates[i], sampleMonths[i], sampleScores[i]);
                added++;
            }

            Console.WriteLine($"Додано готових записів: {added}. Усього в сховищі: {count}.");
        }

        static double CalculateGroupAverageScore(string[] groups, double[] currentScores, int count, string targetGroup)
        {
            if (count <= 0)
            {
                return 0.0;
            }

            double sum = 0.0;
            int matched = 0;

            for (int i = 0; i < count; i++)
            {
                if (groups[i] == targetGroup)
                {
                    sum += currentScores[i];
                    matched++;
                }
            }

            return matched > 0 ? sum / matched : 0.0;
        }

        static void PrintGroupAverages(string[] groups, double[] currentScores, int count)
        {
            if (count <= 0)
            {
                return;
            }

            Console.WriteLine("Середній бал по кожній групі:");

            string[] printedGroups = new string[count];
            int printedCount = 0;

            for (int i = 0; i < count; i++)
            {
                bool alreadyPrinted = false;
                for (int j = 0; j < printedCount; j++)
                {
                    if (printedGroups[j] == groups[i])
                    {
                        alreadyPrinted = true;
                        break;
                    }
                }

                if (!alreadyPrinted)
                {
                    printedGroups[printedCount] = groups[i];
                    printedCount++;
                    double avg = CalculateGroupAverageScore(groups, currentScores, count, groups[i]);
                    Console.WriteLine($"  {groups[i],-12}: {avg:F2}");
                }
            }
        }

        static void ShowAllListeners(
            int[] ids,
            string[] contractNumbers,
            string[] lastNames,
            string[] languages,
            int[] levelCodes,
            string[] groups,
            DateTime[] startDates,
            int[] paidMonths,
            double[] currentScores,
            int count)
        {
            if (count <= 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            Console.WriteLine($"{"№",3} {"Договір",-10} {"Прізвище",-14} {"Мова",-12} {"Рівень",6} {"Група",-12} {"Початок",10} {"Міс.",4} {"Бал",7}");
            Console.WriteLine(new string('-', 86));

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine(
                    $"{ids[i],3} " +
                    $"{contractNumbers[i],-10} " +
                    $"{lastNames[i],-14} " +
                    $"{languages[i],-12} " +
                    $"{levelCodes[i],6} " +
                    $"{groups[i],-12} " +
                    $"{startDates[i].ToString("dd.MM.yyyy"),10} " +
                    $"{paidMonths[i],4} " +
                    $"{currentScores[i],7:F2}");
            }

            Console.WriteLine($"\nЗаписів: {count}.");
            PrintGroupAverages(groups, currentScores, count);
        }
    }
}