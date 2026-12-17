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
                        SearchMenu(ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores, count);
                        Pause();
                        break;
                    case "4":
                        EditListener(ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores, count);
                        Pause();
                        break;
                    case "5":
                        DeleteListener(ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores, ref count);
                        Pause();
                        break;
                    case "6":
                        ShowSummary(ids, groups, currentScores, count);
                        Pause();
                        break;
                    case "8":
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
            Console.WriteLine("3 — знайти за умовою");
            Console.WriteLine("4 — змінити запис");
            Console.WriteLine("5 — видалити запис");
            Console.WriteLine("6 — підсумки");
            Console.WriteLine("8 — заповнити тестовими записами");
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

        static string ReadOptionalText(string prompt, string currentValue)
        {
            Console.Write($"{prompt} [{currentValue}]: ");
            string input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                return currentValue;
            }
            return input.Trim();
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

        static int ReadOptionalInt(string prompt, int min, int max, int currentValue)
        {
            while (true)
            {
                Console.Write($"{prompt} [{currentValue}]: ");
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    return currentValue;
                }
                if (int.TryParse(input.Trim(), out int value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Помилка: введіть ціле число від {min} до {max} або натисніть Enter.");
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

        static double ReadOptionalDouble(string prompt, double min, double max, double currentValue)
        {
            while (true)
            {
                Console.Write($"{prompt} [{currentValue:F2}]: ");
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    return currentValue;
                }
                string normalized = input.Trim().Replace(',', '.');
                if (double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double value)
                    && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Помилка: введіть число від {min} до {max} або натисніть Enter.");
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

        static DateTime ReadOptionalDate(string prompt, DateTime currentValue)
        {
            string[] formats = { "dd.MM.yyyy", "d.M.yyyy", "yyyy-MM-dd" };
            while (true)
            {
                Console.Write($"{prompt} [{currentValue:dd.MM.yyyy}]: ");
                string input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    return currentValue;
                }
                if (DateTime.TryParseExact(
                    input.Trim(),
                    formats,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.None,
                    out DateTime date))
                {
                    return date;
                }
                Console.WriteLine("Помилка: введіть дату у форматі дд.мм.рррр або натисніть Enter.");
            }
        }

        static int FindIndexById(int[] ids, int count, int targetId)
        {
            for (int i = 0; i < count; i++)
            {
                if (ids[i] == targetId)
                {
                    return i;
                }
            }
            return -1;
        }

        static void PrintTableHeader()
        {
            Console.WriteLine($"{"№",3} {"Договір",-10} {"Прізвище",-14} {"Мова",-12} {"Рівень",6} {"Група",-12} {"Початок",10} {"Міс.",4} {"Бал",7}");
            Console.WriteLine(new string('-', 86));
        }

        static void PrintListenerRow(
            int index,
            int[] ids,
            string[] contractNumbers,
            string[] lastNames,
            string[] languages,
            int[] levelCodes,
            string[] groups,
            DateTime[] startDates,
            int[] paidMonths,
            double[] currentScores)
        {
            Console.WriteLine(
                $"{ids[index],3} " +
                $"{contractNumbers[index],-10} " +
                $"{lastNames[index],-14} " +
                $"{languages[index],-12} " +
                $"{levelCodes[index],6} " +
                $"{groups[index],-12} " +
                $"{startDates[index].ToString("dd.MM.yyyy"),10} " +
                $"{paidMonths[index],4} " +
                $"{currentScores[index],7:F2}");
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

        static void SearchByTextSubstring(
            int[] ids,
            string[] contractNumbers,
            string[] lastNames,
            string[] languages,
            int[] levelCodes,
            string[] groups,
            DateTime[] startDates,
            int[] paidMonths,
            double[] currentScores,
            int count,
            string query)
        {
            int matches = 0;
            bool headerPrinted = false;

            for (int i = 0; i < count; i++)
            {
                if (lastNames[i].Contains(query) || languages[i].Contains(query) || groups[i].Contains(query))
                {
                    if (!headerPrinted)
                    {
                        PrintTableHeader();
                        headerPrinted = true;
                    }
                    PrintListenerRow(i, ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores);
                    matches++;
                }
            }

            if (matches == 0)
            {
                Console.WriteLine($"За запитом \"{query}\" записів не знайдено.");
            }
            else
            {
                Console.WriteLine($"\nЗнайдено записів: {matches}.");
            }
        }

        static void SearchByScoreRange(
            int[] ids,
            string[] contractNumbers,
            string[] lastNames,
            string[] languages,
            int[] levelCodes,
            string[] groups,
            DateTime[] startDates,
            int[] paidMonths,
            double[] currentScores,
            int count,
            double minScore,
            double maxScore)
        {
            int matches = 0;
            bool headerPrinted = false;

            for (int i = 0; i < count; i++)
            {
                if (currentScores[i] >= minScore && currentScores[i] <= maxScore)
                {
                    if (!headerPrinted)
                    {
                        PrintTableHeader();
                        headerPrinted = true;
                    }
                    PrintListenerRow(i, ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores);
                    matches++;
                }
            }

            if (matches == 0)
            {
                Console.WriteLine($"Записів з балом у діапазоні [{minScore:F2}; {maxScore:F2}] не знайдено.");
            }
            else
            {
                Console.WriteLine($"\nЗнайдено записів у діапазоні: {matches}.");
            }
        }

        static void SearchMenu(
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
                Console.WriteLine("Сховище порожнє. Пошук неможливий.");
                return;
            }

            Console.WriteLine("Оберіть тип пошуку:");
            Console.WriteLine("1 — за частиною тексту (прізвище, мова або група)");
            Console.WriteLine("2 — за діапазоном поточного балу");
            Console.Write("Ваш вибір: ");
            string mode = Console.ReadLine();

            if (mode == "1")
            {
                string query = ReadNonEmptyText("Введіть фрагмент тексту для пошуку: ");
                SearchByTextSubstring(ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores, count, query);
            }
            else if (mode == "2")
            {
                double fromScore = ReadDouble("Нижня межа балу (0–100): ", 0.0, 100.0);
                double toScore = ReadDouble("Верхня межа балу (0–100): ", 0.0, 100.0);
                if (fromScore > toScore)
                {
                    Console.WriteLine("Помилка: нижня межа не може бути більшою за верхню.");
                    return;
                }
                SearchByScoreRange(ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores, count, fromScore, toScore);
            }
            else
            {
                Console.WriteLine("Некоректний вибір режиму пошуку.");
            }
        }

        static void EditListener(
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
                Console.WriteLine("Сховище порожнє. Змінювати нічого.");
                return;
            }

            int targetId = ReadInt("Введіть номер запису для зміни: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, targetId);
            if (index == -1)
            {
                Console.WriteLine($"Запису з номером {targetId} не знайдено.");
                return;
            }

            Console.WriteLine($"Редагування запису №{ids[index]} (номер запису не змінюється):");
            contractNumbers[index] = ReadOptionalText("Номер договору", contractNumbers[index]);
            lastNames[index] = ReadOptionalText("Прізвище слухача", lastNames[index]);
            languages[index] = ReadOptionalText("Мова навчання", languages[index]);
            levelCodes[index] = ReadOptionalInt("Код рівня (1–6)", 1, 6, levelCodes[index]);
            groups[index] = ReadOptionalText("Назва навчальної групи", groups[index]);
            startDates[index] = ReadOptionalDate("Дата початку (дд.мм.рррр)", startDates[index]);
            paidMonths[index] = ReadOptionalInt("Оплачено місяців (1–24)", 1, 24, paidMonths[index]);
            currentScores[index] = ReadOptionalDouble("Поточний бал (0–100)", 0.0, 100.0, currentScores[index]);

            Console.WriteLine($"Запис №{ids[index]} оновлено.");
        }

        static void ShiftLeftRecords(
            int[] ids,
            string[] contractNumbers,
            string[] lastNames,
            string[] languages,
            int[] levelCodes,
            string[] groups,
            DateTime[] startDates,
            int[] paidMonths,
            double[] currentScores,
            int index,
            ref int count)
        {
            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1];
                contractNumbers[i] = contractNumbers[i + 1];
                lastNames[i] = lastNames[i + 1];
                languages[i] = languages[i + 1];
                levelCodes[i] = levelCodes[i + 1];
                groups[i] = groups[i + 1];
                startDates[i] = startDates[i + 1];
                paidMonths[i] = paidMonths[i + 1];
                currentScores[i] = currentScores[i + 1];
            }

            count--;
        }

        static void DeleteListener(
            int[] ids,
            string[] contractNumbers,
            string[] lastNames,
            string[] languages,
            int[] levelCodes,
            string[] groups,
            DateTime[] startDates,
            int[] paidMonths,
            double[] currentScores,
            ref int count)
        {
            if (count <= 0)
            {
                Console.WriteLine("Сховище порожнє. Видаляти нічого.");
                return;
            }

            int targetId = ReadInt("Введіть номер запису для видалення: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, targetId);
            if (index == -1)
            {
                Console.WriteLine($"Запису з номером {targetId} не знайдено.");
                return;
            }

            Console.Write($"Справді видалити запис №{ids[index]} ({lastNames[index]}, договір {contractNumbers[index]})? (так/ні): ");
            string confirm = Console.ReadLine();
            if (confirm == null || confirm.Trim().ToLower() != "так")
            {
                Console.WriteLine("Видалення скасовано.");
                return;
            }

            ShiftLeftRecords(ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores, index, ref count);
            Console.WriteLine($"Запис №{targetId} видалено. Залишилось записів: {count}.");
        }

        static void ComputeSinglePassSummary(
            int[] ids,
            string[] groups,
            double[] currentScores,
            int count,
            out int totalCount,
            out double maxScore,
            out int maxRecordId,
            out double minScore,
            out int minRecordId,
            out double averageScore,
            out double topicSummaryValue)
        {
            totalCount = count;
            maxScore = 0.0;
            maxRecordId = -1;
            minScore = 0.0;
            minRecordId = -1;
            averageScore = 0.0;
            topicSummaryValue = 0.0;

            if (count <= 0)
            {
                return;
            }

            double sum = currentScores[0];
            maxScore = currentScores[0];
            maxRecordId = ids[0];
            minScore = currentScores[0];
            minRecordId = ids[0];

            string firstGroup = groups[0];
            double firstGroupSum = currentScores[0];
            int firstGroupCount = 1;

            for (int i = 1; i < count; i++)
            {
                double score = currentScores[i];
                sum += score;

                if (score > maxScore)
                {
                    maxScore = score;
                    maxRecordId = ids[i];
                }

                if (score < minScore)
                {
                    minScore = score;
                    minRecordId = ids[i];
                }

                if (groups[i] == firstGroup)
                {
                    firstGroupSum += score;
                    firstGroupCount++;
                }
            }

            averageScore = sum / count;
            topicSummaryValue = firstGroupSum / firstGroupCount;
        }

        static void ShowSummary(int[] ids, string[] groups, double[] currentScores, int count)
        {
            if (count <= 0)
            {
                Console.WriteLine("Сховище порожнє: підсумки не розраховуються (записів немає).");
                return;
            }

            ComputeSinglePassSummary(
                ids, groups, currentScores, count,
                out int totalCount,
                out double maxScore, out int maxRecordId,
                out double minScore, out int minRecordId,
                out double averageScore, out double topicSummaryValue);

            Console.WriteLine("=== Підсумки за сховищем ===");
            Console.WriteLine($"Кількість записів: {totalCount}");
            Console.WriteLine($"Підсумкова величина (середній бал по групі \"{groups[0]}\"): {topicSummaryValue:F2}");
            Console.WriteLine($"Найбільший бал: {maxScore:F2} (запис №{maxRecordId})");
            Console.WriteLine($"Найменший бал: {minScore:F2} (запис №{minRecordId})");
            Console.WriteLine($"Середній бал за всіма записами: {averageScore:F2}");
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

            PrintTableHeader();
            for (int i = 0; i < count; i++)
            {
                PrintListenerRow(i, ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores);
            }
            Console.WriteLine($"\nЗаписів: {count}.");
        }
    }
}