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

            double[] values = new double[100];
            int count = 0;
            bool running = true;

            while (running)
            {
                ShowMenu();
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
                        ShowAttendanceMatrix();
                        Pause();
                        break;
                    case "4":
                        HandleAddValue(values, ref count);
                        Pause();
                        break;
                    case "5":
                        HandleRemoveValue(values, ref count);
                        Pause();
                        break;
                    case "6":
                        ShowStatistics(values, count);
                        Pause();
                        break;
                    case "7":
                        DemonstrateValueVsReference();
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
            Console.WriteLine("1 — довідка про предметну область");
            Console.WriteLine("2 — табулювання вартості навчання зі знижкою");
            Console.WriteLine("3 — таблиця відвідуваності за групами та днями");
            Console.WriteLine("4 — додати значення");
            Console.WriteLine("5 — видалити за номером");
            Console.WriteLine("6 — показати статистику");
            Console.WriteLine("7 — дослід: значимий тип без ref vs масив");
            Console.WriteLine("0 — вихід з програми");
            Console.Write("Ваш вибір: ");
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
                Console.WriteLine($"Помилка: введіть ціле число в межах від {min} до {max}.");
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
                Console.WriteLine($"Помилка: введіть число в межах від {min} до {max}.");
            }
        }

        static void AddValue(double[] values, ref int count, double newValue, int capacity)
        {
            if (count >= capacity)
            {
                Console.WriteLine("Помилка: масив заповнений, нових значень додати не можна.");
                return;
            }

            values[count] = newValue;
            count++;
        }

        static void HandleAddValue(double[] values, ref int count)
        {
            int previousCount = count;
            double newValue = ReadDouble("Введіть числове значення (0-100): ", 0.0, 100.0);
            AddValue(values, ref count, newValue, values.Length);

            if (count != previousCount)
            {
                Console.WriteLine($"Додано значення {newValue:F2}. Поточний count у Main: {count}.");
            }
        }

        static void PrintScoresTable(double[] values, int count)
        {
            if (count <= 0)
            {
                Console.WriteLine("Масив порожній, немає елементів для виведення.");
                return;
            }

            Console.WriteLine($"{"№",6} | {"Значення",12}");
            Console.WriteLine(new string('-', 23));

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{i + 1,6} | {values[i],12:F2}");
            }
        }

        static bool FindMaxScore(double[] values, int count, out double maxValue, out int maxIndex)
        {
            if (count <= 0)
            {
                maxValue = 0.0;
                maxIndex = -1;
                return false;
            }

            maxValue = values[0];
            maxIndex = 0;

            for (int i = 1; i < count; i++)
            {
                if (values[i] > maxValue)
                {
                    maxValue = values[i];
                    maxIndex = i;
                }
            }

            return true;
        }

        static void CalculateStatistics(double[] values, int count, out double sum, out double average)
        {
            sum = 0.0;
            for (int i = 0; i < count; i++)
            {
                sum += values[i];
            }
            average = count > 0 ? sum / count : 0.0;
        }

        static void ShowStatistics(double[] values, int count)
        {
            if (count <= 0)
            {
                Console.WriteLine("Набір даних порожній: статистика не розраховується (кількість елементів = 0).");
                return;
            }

            PrintScoresTable(values, count);
            CalculateStatistics(values, count, out double sum, out double average);
            bool hasMax = FindMaxScore(values, count, out double maxValue, out int maxIndex);

            Console.WriteLine($"\nКількість елементів: {count}");
            Console.WriteLine($"Сума: {sum:F2}");
            Console.WriteLine($"Середнє значення: {average:F2}");
            if (hasMax)
            {
                Console.WriteLine($"Найбільше значення: {maxValue:F2} (позиція № {maxIndex + 1}, індекс {maxIndex})");
            }
        }

        static void RemoveAt(double[] values, ref int count, int index)
        {
            if (index < 0 || index >= count)
            {
                Console.WriteLine("Помилка: некоректний номер елемента. Змін не внесено.");
                return;
            }

            for (int i = index; i < count - 1; i++)
            {
                values[i] = values[i + 1];
            }

            values[count - 1] = 0.0;
            count--;
        }

        static void HandleRemoveValue(double[] values, ref int count)
        {
            if (count <= 0)
            {
                Console.WriteLine("Масив порожній, видаляти нічого.");
                return;
            }

            PrintScoresTable(values, count);
            Console.Write("Введіть номер елемента для видалення (1-" + count + "): ");
            string raw = Console.ReadLine();
            int index = int.TryParse(raw != null ? raw.Trim() : string.Empty, out int userNumber)
                ? userNumber - 1
                : -1;

            int beforeCount = count;
            RemoveAt(values, ref count, index);

            if (count < beforeCount)
            {
                Console.WriteLine($"Елемент видалено. Залишилось елементів: {count}.");
                PrintScoresTable(values, count);
            }
        }

        static void TryMutateValue(int number)
        {
            number = number + 50;
        }

        static void MutateArrayElement(int[] sampleArray, int index, int newValue)
        {
            if (index >= 0 && index < sampleArray.Length)
            {
                sampleArray[index] = newValue;
            }
        }

        static void DemonstrateValueVsReference()
        {
            int number = 10;
            int[] sampleArray = { 10, 20, 30 };

            Console.WriteLine($"До виклику: number = {number}, sampleArray[0] = {sampleArray[0]}");
            TryMutateValue(number);
            MutateArrayElement(sampleArray, 0, 99);
            Console.WriteLine($"Після виклику: number = {number}, sampleArray[0] = {sampleArray[0]}");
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

        static void TabulateTuition(double startMonths, double endMonths, double step, double basePricePerMonth)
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

            TabulateTuition(fromMonths, toMonths, step, basePricePerMonth);
        }

        static void PrintAttendanceHeader(int cols)
        {
            Console.Write($"{"Група",12}");
            for (int col = 1; col <= cols; col++)
            {
                Console.Write($"{$"День {col}",10}");
            }
            Console.WriteLine($"{"Разом",12}");
            Console.WriteLine(new string('-', 12 + cols * 10 + 12));
        }

        static int PrintAttendanceRow(int row, int cols, int[] colTotals)
        {
            int rowTotal = 0;
            Console.Write($"{$"Група #{row}",12}");

            for (int col = 1; col <= cols; col++)
            {
                int presentCount = (row * 3 + col * 2) % 12 + 4;
                rowTotal += presentCount;
                colTotals[col - 1] += presentCount;
                Console.Write($"{presentCount,10}");
            }

            Console.WriteLine($"{rowTotal,12}");
            return rowTotal;
        }

        static void PrintAttendanceSummary(int[] colTotals, int grandTotal)
        {
            Console.WriteLine(new string('-', 12 + colTotals.Length * 10 + 12));
            Console.Write($"{"Усього",12}");
            for (int col = 0; col < colTotals.Length; col++)
            {
                Console.Write($"{colTotals[col],10}");
            }
            Console.WriteLine($"{grandTotal,12}");
        }

        static void ShowAttendanceMatrix()
        {
            int rows = ReadInt("Введіть кількість груп (рядків, 1-15): ", 1, 15);
            int cols = ReadInt("Введіть кількість днів (стовпців, 1-7): ", 1, 7);

            Console.WriteLine("\nКількість присутніх слухачів за групами та днями:\n");

            int[] colTotals = new int[cols];
            int grandTotal = 0;

            PrintAttendanceHeader(cols);

            for (int row = 1; row <= rows; row++)
            {
                grandTotal += PrintAttendanceRow(row, cols, colTotals);
            }

            PrintAttendanceSummary(colTotals, grandTotal);
        }
    }
}