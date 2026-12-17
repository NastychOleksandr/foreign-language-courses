using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace LanguageCourses
{
    internal class Program
    {
        const int Capacity = 100;
        const int CatCapacity = 20;
        const int UserCapacity = 30;
        const string CsvSeparator = ";";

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

            int[] catIds = new int[CatCapacity];
            string[] catNames = new string[CatCapacity];
            bool[] catActive = new bool[CatCapacity];
            int catCount = 0;
            int nextCatId = 1;

            int[] userIds = new int[UserCapacity];
            string[] logins = new string[UserCapacity];
            int[] passwordHashes = new int[UserCapacity];
            string[] fullNames = new string[UserCapacity];
            string[] roles = new string[UserCapacity];
            bool[] userActive = new bool[UserCapacity];
            int userCount = 0;
            int nextUserId = 1;

            bool hasUnsavedChanges = false;

            PrintDataPaths();
            LoadAllData(
                ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores,
                ref count, ref nextId, Capacity,
                catIds, catNames, catActive, ref catCount, ref nextCatId, CatCapacity,
                userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId, UserCapacity,
                ref hasUnsavedChanges);

            EnsureDefaultAdmin(
                userIds, logins, passwordHashes, fullNames, roles, userActive,
                ref userCount, ref nextUserId, UserCapacity, ref hasUnsavedChanges);

            bool appRunning = true;

            while (appRunning)
            {
                Console.Clear();
                string dirtyBanner = hasUnsavedChanges ? " [є незбережені зміни]" : "";
                Console.WriteLine($"=== Курси іноземних мов{dirtyBanner} ===");
                Console.WriteLine("1 — увійти");
                Console.WriteLine("2 — зареєструватися");
                Console.WriteLine("0 — вихід");
                Console.Write("Ваш вибір: ");
                string authChoice = Normalize(Console.ReadLine());
                Console.WriteLine();

                if (authChoice == "0")
                {
                    if (ConfirmExitIfUnsaved(
                        hasUnsavedChanges,
                        ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores, count,
                        catIds, catNames, catActive, catCount,
                        userIds, logins, passwordHashes, fullNames, roles, userActive, userCount,
                        ref hasUnsavedChanges))
                    {
                        appRunning = false;
                    }
                }
                else if (authChoice == "2")
                {
                    if (RegisterUser(userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId, UserCapacity))
                    {
                        hasUnsavedChanges = true;
                    }
                    Pause();
                }
                else if (authChoice == "1")
                {
                    int currentUserIndex = LoginUser(logins, passwordHashes, userActive, userCount);
                    if (currentUserIndex >= 0)
                    {
                        RunSession(
                                                    currentUserIndex,
                                                    logins,
                                                    passwordHashes,
                                                    fullNames,
                                                    roles,
                                                    ids,
                                                    contractNumbers,
                                                    lastNames,
                                                    languages,
                                                    levelCodes,
                                                    groups,
                                                    startDates,
                                                    paidMonths,
                                                    currentScores,
                                                    ref count,
                                                    ref nextId,
                                                    Capacity,
                                                    catIds,
                                                    catNames,
                                                    catActive,
                                                    ref catCount,
                                                    ref nextCatId,
                                                    CatCapacity,
                                                    userIds,
                                                    userActive,
                                                    ref userCount,
                                                    ref nextUserId,
                                                    UserCapacity,
                                                    ref hasUnsavedChanges);
                    }
                    else
                    {
                        Pause();
                    }
                }
                else
                {
                    Console.WriteLine("Немає такого пункту меню. Спробуйте ще раз.");
                    Pause();
                }
            }

            Console.WriteLine("Роботу завершено. До побачення!");
        }

        static string PathTo(string fileName)
        {
            return Path.Combine(AppContext.BaseDirectory, fileName);
        }

        static void PrintDataPaths()
        {
            Console.WriteLine("=== Файли даних застосунку ===");
            Console.WriteLine("Рівні      : " + PathTo("levels.txt"));
            Console.WriteLine("Слухачі    : " + PathTo("listeners.txt"));
            Console.WriteLine("Користувачі: " + PathTo("users.txt"));
            Console.WriteLine("CSV слухачі: " + PathTo("listeners.csv"));
            Console.WriteLine();
        }

        static string EscapeCsv(string value)
        {
            if (value == null)
            {
                return "";
            }

            bool needQuotes = value.Contains(CsvSeparator)
                || value.Contains("\"")
                || value.Contains("\n")
                || value.Contains("\r");

            if (!needQuotes)
            {
                return value;
            }

            string escaped = value.Replace("\"", "\"\"");
            return "\"" + escaped + "\"";
        }

        static string[] SplitCsvLine(string line, string separator)
        {
            char sep = separator.Length > 0 ? separator[0] : ';';
            int fieldCount = 1;
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char ch = line[i];
                if (ch == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (ch == sep && !inQuotes)
                {
                    fieldCount++;
                }
            }

            string[] fields = new string[fieldCount];
            int idx = 0;
            StringBuilder current = new StringBuilder();
            inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char ch = line[i];
                if (ch == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (ch == sep && !inQuotes)
                {
                    fields[idx] = current.ToString();
                    idx++;
                    current.Clear();
                }
                else
                {
                    current.Append(ch);
                }
            }

            if (idx < fields.Length)
            {
                fields[idx] = current.ToString();
            }

            return fields;
        }

        static int ResolveLevelCodeFromCsv(
            string rawLevel,
            int[] catIds,
            string[] catNames,
            bool[] catActive,
            ref int catCount,
            ref int nextCatId,
            int catCapacity)
        {
            string trimmed = Normalize(rawLevel);
            if (trimmed.Length == 0)
            {
                return -1;
            }

            if (int.TryParse(trimmed, out int numericCode))
            {
                if (LevelIndexById(catIds, catCount, numericCode) >= 0)
                {
                    return numericCode;
                }
            }

            for (int i = 0; i < catCount; i++)
            {
                if (string.Equals(catNames[i], trimmed, StringComparison.OrdinalIgnoreCase))
                {
                    return catIds[i];
                }
            }

            if (catCount < catCapacity)
            {
                int newId = nextCatId;
                if (AddLevelItem(catIds, catNames, catActive, ref catCount, ref nextCatId, catCapacity, trimmed))
                {
                    return newId;
                }
            }

            return -1;
        }

        static void ExportListenersToCsv(
            string currentRole,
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
            int[] catIds,
            string[] catNames,
            int catCount)
        {
            if (!HasRole(currentRole, "адміністратор"))
            {
                Console.WriteLine("Доступ заборонено: експортувати у CSV може лише адміністратор.");
                return;
            }

            string path = PathTo("listeners.csv");
            string[] lines = new string[count + 1];

            lines[0] = string.Join(
                CsvSeparator,
                EscapeCsv("Номер"),
                EscapeCsv("Договір"),
                EscapeCsv("Прізвище"),
                EscapeCsv("Мова"),
                EscapeCsv("Рівень"),
                EscapeCsv("Група"),
                EscapeCsv("ДатаПочатку"),
                EscapeCsv("ОплаченоМісяців"),
                EscapeCsv("ПоточнийБал"));

            for (int i = 0; i < count; i++)
            {
                string levelTitle = LevelName(catIds, catNames, catCount, levelCodes[i]);
                lines[i + 1] = string.Join(
                    CsvSeparator,
                    ids[i].ToString(CultureInfo.InvariantCulture),
                    EscapeCsv(Normalize(contractNumbers[i])),
                    EscapeCsv(Normalize(lastNames[i])),
                    EscapeCsv(Normalize(languages[i])),
                    EscapeCsv(levelTitle),
                    EscapeCsv(Normalize(groups[i])),
                    startDates[i].ToString("dd.MM.yyyy", CultureInfo.InvariantCulture),
                    paidMonths[i].ToString(CultureInfo.InvariantCulture),
                    currentScores[i].ToString("F2", CultureInfo.InvariantCulture));
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Експортовано записів у CSV: {count}.");
                Console.WriteLine($"Файл збережено: {path}");
            }
            catch (DirectoryNotFoundException ex)
            {
                Console.WriteLine($"Каталог для збереження CSV не знайдено: {ex.Message}");
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Немає прав на запис у файл CSV: {ex.Message}");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Не вдалося записати CSV-файл: {ex.Message}");
                Console.WriteLine("Можливо, файл listeners.csv зараз відкритий в Excel або іншій програмі.");
            }
        }

        static bool ImportListenersFromCsv(
            string currentRole,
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
            int[] catIds,
            string[] catNames,
            bool[] catActive,
            ref int catCount,
            ref int nextCatId,
            int catCapacity)
        {
            if (!HasRole(currentRole, "адміністратор"))
            {
                Console.WriteLine("Доступ заборонено: імпортувати CSV може лише адміністратор.");
                return false;
            }

            Console.WriteLine("Оберіть поведінку імпорту:");
            Console.WriteLine("1 — додати прочитані записи до наявних у сховищі");
            Console.WriteLine("2 — замінити наявні записи у сховищі прочитаними з CSV");
            Console.Write("Ваш вибір: ");
            string modeChoice = Normalize(Console.ReadLine());
            Console.WriteLine();

            if (modeChoice != "1" && modeChoice != "2")
            {
                Console.WriteLine("Імпорт скасовано: обрано некоректний режим.");
                return false;
            }

            bool replaceMode = modeChoice == "2";
            string path = PathTo("listeners.csv");
            string[] lines;

            try
            {
                lines = File.ReadAllLines(path, Encoding.UTF8);
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine($"Файл CSV не знайдено: {path}");
                return false;
            }
            catch (DirectoryNotFoundException ex)
            {
                Console.WriteLine($"Каталог файлу CSV не знайдено: {ex.Message}");
                return false;
            }
            catch (UnauthorizedAccessException ex)
            {
                Console.WriteLine($"Немає прав на читання файлу CSV: {ex.Message}");
                return false;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Не вдалося прочитати CSV-файл: {ex.Message}");
                Console.WriteLine("Можливо, файл зараз відкритий в Excel або іншій програмі.");
                return false;
            }

            int[] tempIds = new int[capacity];
            string[] tempContracts = new string[capacity];
            string[] tempLastNames = new string[capacity];
            string[] tempLanguages = new string[capacity];
            int[] tempLevelCodes = new int[capacity];
            string[] tempGroups = new string[capacity];
            DateTime[] tempStartDates = new DateTime[capacity];
            int[] tempPaidMonths = new int[capacity];
            double[] tempScores = new double[capacity];

            int tempCatIdsCount = catCount;
            int[] workCatIds = new int[catCapacity];
            string[] workCatNames = new string[catCapacity];
            bool[] workCatActive = new bool[catCapacity];
            for (int c = 0; c < catCount; c++)
            {
                workCatIds[c] = catIds[c];
                workCatNames[c] = catNames[c];
                workCatActive[c] = catActive[c];
            }
            int workNextCatId = nextCatId;

            int startIndex = replaceMode ? 0 : count;
            int currentTargetCount = startIndex;
            int workNextId = replaceMode ? 1 : nextId;

            int readLines = 0;
            int acceptedCount = 0;
            int rejectedCount = 0;
            int overflowCount = 0;
            string[] rejectLog = new string[lines.Length > 0 ? lines.Length : 1];

            bool checkedFirstNonEmpty = false;

            for (int i = 0; i < lines.Length; i++)
            {
                int lineNumber = i + 1;
                string rawLine = lines[i];

                if (string.IsNullOrWhiteSpace(rawLine))
                {
                    continue;
                }

                readLines++;
                string[] parts = SplitCsvLine(rawLine, CsvSeparator);

                if (!checkedFirstNonEmpty)
                {
                    checkedFirstNonEmpty = true;
                    string firstField = parts.Length > 0 ? Normalize(parts[0]) : "";
                    if (!int.TryParse(firstField, out _))
                    {
                        Console.WriteLine($"Рядок {lineNumber} розпізнано як заголовок — пропущено.");
                        continue;
                    }
                }

                if (parts.Length != 9)
                {
                    rejectLog[rejectedCount] = $"рядок {lineNumber}: полів {parts.Length} замість 9";
                    rejectedCount++;
                    continue;
                }

                if (!int.TryParse(Normalize(parts[0]), out int parsedId) || parsedId <= 0)
                {
                    rejectLog[rejectedCount] = $"рядок {lineNumber}: «{Normalize(parts[0])}» не є коректним номером";
                    rejectedCount++;
                    continue;
                }

                string contract = Normalize(parts[1]);
                string lastName = Normalize(parts[2]);
                string language = Normalize(parts[3]);
                string group = Normalize(parts[5]);

                if (contract.Length == 0 || lastName.Length == 0 || language.Length == 0 || group.Length == 0)
                {
                    rejectLog[rejectedCount] = $"рядок {lineNumber}: порожнє обов'язкове текстове поле";
                    rejectedCount++;
                    continue;
                }

                int resolvedLevel = ResolveLevelCodeFromCsv(
                    parts[4],
                    workCatIds,
                    workCatNames,
                    workCatActive,
                    ref tempCatIdsCount,
                    ref workNextCatId,
                    catCapacity);

                if (resolvedLevel < 0)
                {
                    rejectLog[rejectedCount] = $"рядок {lineNumber}: невідомий або некоректний рівень «{Normalize(parts[4])}»";
                    rejectedCount++;
                    continue;
                }

                string[] dateFormats = { "dd.MM.yyyy", "d.M.yyyy", "yyyy-MM-dd" };
                if (!DateTime.TryParseExact(Normalize(parts[6]), dateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate))
                {
                    rejectLog[rejectedCount] = $"рядок {lineNumber}: дата «{Normalize(parts[6])}» некоректна або не існує";
                    rejectedCount++;
                    continue;
                }

                if (!int.TryParse(Normalize(parts[7]), out int parsedMonths) || parsedMonths < 1 || parsedMonths > 24)
                {
                    rejectLog[rejectedCount] = $"рядок {lineNumber}: кількість місяців «{Normalize(parts[7])}» поза діапазоном 1..24";
                    rejectedCount++;
                    continue;
                }

                string scoreText = Normalize(parts[8]).Replace(',', '.');
                if (!double.TryParse(scoreText, NumberStyles.Float, CultureInfo.InvariantCulture, out double parsedScore) || parsedScore < 0.0 || parsedScore > 100.0)
                {
                    rejectLog[rejectedCount] = $"рядок {lineNumber}: бал «{Normalize(parts[8])}» поза діапазоном 0..100";
                    rejectedCount++;
                    continue;
                }

                if (currentTargetCount >= capacity)
                {
                    overflowCount++;
                    rejectLog[rejectedCount] = $"рядок {lineNumber}: перевищено місткість сховища ({capacity}), запис лишився поза межами";
                    rejectedCount++;
                    continue;
                }

                int assignedId = replaceMode ? parsedId : workNextId;
                if (!replaceMode)
                {
                    for (int k = 0; k < count; k++)
                    {
                        if (ids[k] == assignedId)
                        {
                            assignedId = workNextId;
                            break;
                        }
                    }
                }

                tempIds[currentTargetCount] = assignedId;
                tempContracts[currentTargetCount] = contract;
                tempLastNames[currentTargetCount] = lastName;
                tempLanguages[currentTargetCount] = language;
                tempLevelCodes[currentTargetCount] = resolvedLevel;
                tempGroups[currentTargetCount] = group;
                tempStartDates[currentTargetCount] = parsedDate;
                tempPaidMonths[currentTargetCount] = parsedMonths;
                tempScores[currentTargetCount] = parsedScore;

                if (assignedId >= workNextId)
                {
                    workNextId = assignedId + 1;
                }

                currentTargetCount++;
                acceptedCount++;
            }

            if (acceptedCount > 0 || replaceMode)
            {
                if (!replaceMode)
                {
                    for (int k = 0; k < count; k++)
                    {
                        tempIds[k] = ids[k];
                        tempContracts[k] = contractNumbers[k];
                        tempLastNames[k] = lastNames[k];
                        tempLanguages[k] = languages[k];
                        tempLevelCodes[k] = levelCodes[k];
                        tempGroups[k] = groups[k];
                        tempStartDates[k] = startDates[k];
                        tempPaidMonths[k] = paidMonths[k];
                        tempScores[k] = currentScores[k];
                    }
                }

                for (int k = 0; k < currentTargetCount; k++)
                {
                    ids[k] = tempIds[k];
                    contractNumbers[k] = tempContracts[k];
                    lastNames[k] = tempLastNames[k];
                    languages[k] = tempLanguages[k];
                    levelCodes[k] = tempLevelCodes[k];
                    groups[k] = tempGroups[k];
                    startDates[k] = tempStartDates[k];
                    paidMonths[k] = tempPaidMonths[k];
                    currentScores[k] = tempScores[k];
                }

                for (int c = 0; c < tempCatIdsCount; c++)
                {
                    catIds[c] = workCatIds[c];
                    catNames[c] = workCatNames[c];
                    catActive[c] = workCatActive[c];
                }

                catCount = tempCatIdsCount;
                nextCatId = workNextCatId;
                count = currentTargetCount;
                nextId = workNextId;
            }

            Console.WriteLine("=== Звіт про імпорт CSV ===");
            Console.WriteLine($"Режим: {(replaceMode ? "заміна сховища" : "додавання до наявних")}");
            Console.WriteLine($"Прочитано рядків: {readLines}");
            Console.WriteLine($"Прийнято: {acceptedCount}");
            Console.WriteLine($"Відкинуто: {rejectedCount}");
            if (overflowCount > 0)
            {
                Console.WriteLine($"Увага: сховище вміщує максимум {capacity} записів. Завантажено скільки влазило; рядків поза межами місткості: {overflowCount}.");
            }
            for (int r = 0; r < rejectedCount; r++)
            {
                Console.WriteLine("  " + rejectLog[r]);
            }

            return acceptedCount > 0 || replaceMode;
        }

        static void CsvMenu(
            string currentRole,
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
            int[] catIds,
            string[] catNames,
            bool[] catActive,
            ref int catCount,
            ref int nextCatId,
            int catCapacity,
            ref bool hasUnsavedChanges)
        {
            if (!HasRole(currentRole, "адміністратор"))
            {
                Console.WriteLine("Доступ заборонено: робота з CSV доступна лише адміністратору.");
                return;
            }

            Console.WriteLine("=== Обмін даними у форматі CSV ===");
            Console.WriteLine("1 — експортувати записи у listeners.csv");
            Console.WriteLine("2 — імпортувати записи з listeners.csv");
            Console.Write("Ваш вибір: ");
            string choice = Normalize(Console.ReadLine());
            Console.WriteLine();

            if (choice == "1")
            {
                ExportListenersToCsv(
                    currentRole,
                    ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores, count,
                    catIds, catNames, catCount);
            }
            else if (choice == "2")
            {
                if (ImportListenersFromCsv(
                    currentRole,
                    ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores,
                    ref count, ref nextId, capacity,
                    catIds, catNames, catActive, ref catCount, ref nextCatId, catCapacity))
                {
                    hasUnsavedChanges = true;
                }
            }
            else
            {
                Console.WriteLine("Некоректний вибір.");
            }
        }

        static bool SaveLevelsToFile(int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            string path = PathTo("levels.txt");
            string[] lines = new string[catCount];

            for (int i = 0; i < catCount; i++)
            {
                lines[i] = catIds[i] + ";" + Normalize(catNames[i]) + ";" + catActive[i];
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено позицій довідника: {catCount}.");
                return true;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Не вдалося зберегти levels.txt: {ex.Message}");
                return false;
            }
        }

        static void LoadLevelsFromFile(int[] catIds, string[] catNames, bool[] catActive, ref int catCount, ref int nextCatId, int catCapacity)
        {
            string path = PathTo("levels.txt");
            catCount = 0;
            nextCatId = 1;

            if (!File.Exists(path))
            {
                Console.WriteLine("Файл levels.txt не знайдено, починаємо з порожнього довідника.");
                return;
            }

            try
            {
                using (StreamReader reader = new StreamReader(path, Encoding.UTF8))
                {
                    string? line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (line.Trim().Length == 0)
                        {
                            continue;
                        }

                        if (catCount >= catCapacity)
                        {
                            Console.WriteLine("Досягнуто місткості довідника рівнів, частину рядків пропущено.");
                            break;
                        }

                        string[] parts = line.Split(';');
                        if (parts.Length != 3)
                        {
                            continue;
                        }

                        if (!int.TryParse(parts[0], out int id) || id <= 0)
                        {
                            continue;
                        }

                        string name = Normalize(parts[1]);
                        if (name.Length == 0)
                        {
                            continue;
                        }

                        if (!bool.TryParse(parts[2], out bool active))
                        {
                            continue;
                        }

                        catIds[catCount] = id;
                        catNames[catCount] = name;
                        catActive[catCount] = active;

                        if (id >= nextCatId)
                        {
                            nextCatId = id + 1;
                        }

                        catCount++;
                    }
                }

                Console.WriteLine($"Завантажено позицій довідника: {catCount}.");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Не вдалося прочитати levels.txt: {ex.Message}");
            }
        }

        static bool SaveListenersToFile(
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
            string path = PathTo("listeners.txt");
            string[] lines = new string[count];

            for (int i = 0; i < count; i++)
            {
                lines[i] = ids[i] + ";"
                    + Normalize(contractNumbers[i]) + ";"
                    + Normalize(lastNames[i]) + ";"
                    + Normalize(languages[i]) + ";"
                    + levelCodes[i] + ";"
                    + Normalize(groups[i]) + ";"
                    + startDates[i].ToString("dd.MM.yyyy", CultureInfo.InvariantCulture) + ";"
                    + paidMonths[i] + ";"
                    + currentScores[i].ToString("F2", CultureInfo.InvariantCulture);
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено записів слухачів: {count}.");
                return true;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Не вдалося зберегти listeners.txt: {ex.Message}");
                return false;
            }
        }

        static void LoadListenersFromFile(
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
            int[] catIds,
            int catCount)
        {
            string path = PathTo("listeners.txt");
            count = 0;
            nextId = 1;

            if (!File.Exists(path))
            {
                Console.WriteLine("Файл listeners.txt не знайдено, починаємо з порожнього сховища слухачів.");
                return;
            }

            try
            {
                using (StreamReader reader = new StreamReader(path, Encoding.UTF8))
                {
                    string? line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (line.Trim().Length == 0)
                        {
                            continue;
                        }

                        if (count >= capacity)
                        {
                            Console.WriteLine("Досягнуто місткості сховища слухачів, частину рядків пропущено.");
                            break;
                        }

                        string[] parts = line.Split(';');
                        if (parts.Length != 9)
                        {
                            continue;
                        }

                        if (!int.TryParse(parts[0], out int id) || id <= 0)
                        {
                            continue;
                        }

                        string contract = Normalize(parts[1]);
                        string lastName = Normalize(parts[2]);
                        string language = Normalize(parts[3]);
                        string group = Normalize(parts[5]);

                        if (contract.Length == 0 || lastName.Length == 0 || language.Length == 0 || group.Length == 0)
                        {
                            continue;
                        }

                        if (!int.TryParse(parts[4], out int levelCode))
                        {
                            continue;
                        }

                        if (catCount > 0 && LevelIndexById(catIds, catCount, levelCode) < 0)
                        {
                            continue;
                        }

                        if (!DateTime.TryParseExact(parts[6], "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startDate))
                        {
                            continue;
                        }

                        if (!int.TryParse(parts[7], out int months) || months < 1 || months > 24)
                        {
                            continue;
                        }

                        if (!double.TryParse(parts[8], NumberStyles.Float, CultureInfo.InvariantCulture, out double score) || score < 0.0 || score > 100.0)
                        {
                            continue;
                        }

                        ids[count] = id;
                        contractNumbers[count] = contract;
                        lastNames[count] = lastName;
                        languages[count] = language;
                        levelCodes[count] = levelCode;
                        groups[count] = group;
                        startDates[count] = startDate;
                        paidMonths[count] = months;
                        currentScores[count] = score;

                        if (id >= nextId)
                        {
                            nextId = id + 1;
                        }

                        count++;
                    }
                }

                Console.WriteLine($"Завантажено записів слухачів: {count}.");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Не вдалося прочитати listeners.txt: {ex.Message}");
            }
        }

        static bool SaveUsersToFile(
            int[] userIds,
            string[] logins,
            int[] passwordHashes,
            string[] fullNames,
            string[] roles,
            bool[] userActive,
            int userCount)
        {
            string path = PathTo("users.txt");
            string[] lines = new string[userCount];

            for (int i = 0; i < userCount; i++)
            {
                lines[i] = userIds[i] + ";"
                    + Normalize(logins[i]) + ";"
                    + passwordHashes[i] + ";"
                    + Normalize(fullNames[i]) + ";"
                    + Normalize(roles[i]) + ";"
                    + userActive[i];
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено користувачів: {userCount}.");
                return true;
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Не вдалося зберегти users.txt: {ex.Message}");
                return false;
            }
        }

        static void LoadUsersFromFile(
            int[] userIds,
            string[] logins,
            int[] passwordHashes,
            string[] fullNames,
            string[] roles,
            bool[] userActive,
            ref int userCount,
            ref int nextUserId,
            int userCapacity)
        {
            string path = PathTo("users.txt");
            userCount = 0;
            nextUserId = 1;

            if (!File.Exists(path))
            {
                Console.WriteLine("Файл users.txt не знайдено, починаємо з порожнього списку користувачів.");
                return;
            }

            try
            {
                using (StreamReader reader = new StreamReader(path, Encoding.UTF8))
                {
                    string? line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (line.Trim().Length == 0)
                        {
                            continue;
                        }

                        if (userCount >= userCapacity)
                        {
                            Console.WriteLine("Досягнуто місткості списку користувачів, частину рядків пропущено.");
                            break;
                        }

                        string[] parts = line.Split(';');
                        if (parts.Length != 6)
                        {
                            continue;
                        }

                        if (!int.TryParse(parts[0], out int id) || id <= 0)
                        {
                            continue;
                        }

                        string login = Normalize(parts[1]);
                        if (login.Length == 0)
                        {
                            continue;
                        }

                        if (!int.TryParse(parts[2], out int hash))
                        {
                            continue;
                        }

                        string fullName = Normalize(parts[3]);
                        string role = Normalize(parts[4]);

                        if (fullName.Length == 0 || (role != "адміністратор" && role != "користувач"))
                        {
                            continue;
                        }

                        if (!bool.TryParse(parts[5], out bool active))
                        {
                            continue;
                        }

                        userIds[userCount] = id;
                        logins[userCount] = login;
                        passwordHashes[userCount] = hash;
                        fullNames[userCount] = fullName;
                        roles[userCount] = role;
                        userActive[userCount] = active;

                        if (id >= nextUserId)
                        {
                            nextUserId = id + 1;
                        }

                        userCount++;
                    }
                }

                Console.WriteLine($"Завантажено користувачів: {userCount}.");
            }
            catch (IOException ex)
            {
                Console.WriteLine($"Не вдалося прочитати users.txt: {ex.Message}");
            }
        }

        static void SaveAllData(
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
            int[] catIds,
            string[] catNames,
            bool[] catActive,
            int catCount,
            int[] userIds,
            string[] logins,
            int[] passwordHashes,
            string[] fullNames,
            string[] roles,
            bool[] userActive,
            int userCount,
            ref bool hasUnsavedChanges)
        {
            bool okLevels = SaveLevelsToFile(catIds, catNames, catActive, catCount);
            bool okListeners = SaveListenersToFile(ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores, count);
            bool okUsers = SaveUsersToFile(userIds, logins, passwordHashes, fullNames, roles, userActive, userCount);

            if (okLevels && okListeners && okUsers)
            {
                hasUnsavedChanges = false;
                Console.WriteLine("Усі дані збережено.");
            }
            else
            {
                Console.WriteLine("Збереження виконано не повністю.");
            }
        }

        static void LoadAllData(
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
            int[] catIds,
            string[] catNames,
            bool[] catActive,
            ref int catCount,
            ref int nextCatId,
            int catCapacity,
            int[] userIds,
            string[] logins,
            int[] passwordHashes,
            string[] fullNames,
            string[] roles,
            bool[] userActive,
            ref int userCount,
            ref int nextUserId,
            int userCapacity,
            ref bool hasUnsavedChanges)
        {
            LoadLevelsFromFile(catIds, catNames, catActive, ref catCount, ref nextCatId, catCapacity);
            LoadListenersFromFile(ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores, ref count, ref nextId, capacity, catIds, catCount);
            LoadUsersFromFile(userIds, logins, passwordHashes, fullNames, roles, userActive, ref userCount, ref nextUserId, userCapacity);
            hasUnsavedChanges = false;
        }

        static bool ConfirmExitIfUnsaved(
            bool hasUnsavedChanges,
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
            int[] catIds,
            string[] catNames,
            bool[] catActive,
            int catCount,
            int[] userIds,
            string[] logins,
            int[] passwordHashes,
            string[] fullNames,
            string[] roles,
            bool[] userActive,
            int userCount,
            ref bool dirtyFlag)
        {
            if (!hasUnsavedChanges)
            {
                return true;
            }

            Console.Write("Є незбережені зміни. Зберегти перед виходом? (так/ні): ");
            string answer = Normalize(Console.ReadLine()).ToLower();
            if (answer == "так" || answer == "т")
            {
                SaveAllData(
                    ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores, count,
                    catIds, catNames, catActive, catCount,
                    userIds, logins, passwordHashes, fullNames, roles, userActive, userCount,
                    ref dirtyFlag);
                return !dirtyFlag;
            }
            if (answer == "ні" || answer == "н")
            {
                return true;
            }

            Console.WriteLine("Вихід скасовано.");
            Pause();
            return false;
        }

        static void EnsureDefaultAdmin(
            int[] userIds,
            string[] logins,
            int[] passwordHashes,
            string[] fullNames,
            string[] roles,
            bool[] userActive,
            ref int userCount,
            ref int nextUserId,
            int userCapacity,
            ref bool hasUnsavedChanges)
        {
            for (int i = 0; i < userCount; i++)
            {
                if (string.Equals(logins[i], "admin", StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }
            }

            if (userCount >= userCapacity)
            {
                return;
            }

            userIds[userCount] = nextUserId;
            logins[userCount] = "admin";
            passwordHashes[userCount] = PasswordHash("admin123");
            fullNames[userCount] = "Адміністратор Системи";
            roles[userCount] = "адміністратор";
            userActive[userCount] = true;

            userCount++;
            nextUserId++;
            hasUnsavedChanges = true;
        }

        static bool RegisterUser(
            int[] userIds,
            string[] logins,
            int[] passwordHashes,
            string[] fullNames,
            string[] roles,
            bool[] userActive,
            ref int userCount,
            ref int nextUserId,
            int userCapacity)
        {
            if (userCount >= userCapacity)
            {
                Console.WriteLine("Досягнуто максимальної кількості користувачів.");
                return false;
            }

            string login = ReadTextInRange("Логін (3–20 символів): ", 3, 20);
            for (int i = 0; i < userCount; i++)
            {
                if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Такий логін уже зайнятий.");
                    return false;
                }
            }

            string password = ReadPassword("Пароль (мін. 4 символи): ");
            if (password.Length < 4)
            {
                Console.WriteLine("Пароль закороткий. Має бути не менше 4 символів.");
                return false;
            }

            string fullName = ReadNameText("Прізвище та ім'я: ");

            userIds[userCount] = nextUserId;
            logins[userCount] = login;
            passwordHashes[userCount] = PasswordHash(password);
            fullNames[userCount] = fullName;
            roles[userCount] = "користувач";
            userActive[userCount] = true;

            userCount++;
            nextUserId++;

            Console.WriteLine($"Користувача «{login}» зареєстровано з роллю «користувач».");
            return true;
        }

        static int LoginUser(string[] logins, int[] passwordHashes, bool[] userActive, int userCount)
        {
            string login = ReadNonEmptyText("Логін: ");
            string password = ReadPassword("Пароль: ");
            int enteredHash = PasswordHash(password);

            for (int i = 0; i < userCount; i++)
            {
                if (userActive[i] &&
                    string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase) &&
                    passwordHashes[i] == enteredHash)
                {
                    return i;
                }
            }

            Console.WriteLine("Неправильний логін або пароль.");
            return -1;
        }

        static bool ChangePassword(int userIndex, int[] passwordHashes)
        {
            if (userIndex < 0 || userIndex >= passwordHashes.Length)
            {
                Console.WriteLine("Некоректний обліковий запис.");
                return false;
            }

            string currentPassword = ReadPassword("Поточний пароль: ");
            if (PasswordHash(currentPassword) != passwordHashes[userIndex])
            {
                Console.WriteLine("Поточний пароль введено неправильно.");
                return false;
            }

            string newPassword1 = ReadPassword("Новий пароль (мін. 4 символи): ");
            if (newPassword1.Length < 4)
            {
                Console.WriteLine("Новий пароль закороткий. Має бути не менше 4 символів.");
                return false;
            }

            string newPassword2 = ReadPassword("Повторіть новий пароль: ");
            if (newPassword1 != newPassword2)
            {
                Console.WriteLine("Нові паролі не збігаються.");
                return false;
            }

            passwordHashes[userIndex] = PasswordHash(newPassword1);
            Console.WriteLine("Пароль успішно змінено.");
            return true;
        }

        static bool HasRole(string currentRole, string requiredRole)
        {
            if (string.IsNullOrEmpty(currentRole) || string.IsNullOrEmpty(requiredRole))
            {
                return false;
            }

            return string.Equals(currentRole.Trim(), requiredRole.Trim(), StringComparison.OrdinalIgnoreCase);
        }

        static int PasswordHash(string password)
        {
            if (password == null)
            {
                password = "";
            }

            int hash = 7;
            for (int i = 0; i < password.Length; i++)
            {
                hash = hash * 31 + (int)password[i];
            }
            return hash;
        }

        static string ReadPassword(string prompt)
        {
            Console.Write(prompt);
            string password = "";

            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    return password;
                }

                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0)
                    {
                        password = password.Substring(0, password.Length - 1);
                        Console.Write("\b \b");
                    }
                    continue;
                }

                password += key.KeyChar;
                Console.Write("*");
            }
        }

        static void RunEncodingLab()
        {
            Console.Write("Введіть рядок для дослідження: ");
            string text = Console.ReadLine() ?? "";
            InspectEncoding(text);
        }

        static void InspectEncoding(string text)
        {
            if (text == null)
            {
                text = "";
            }

            Console.WriteLine($"\n{Fit("Символ", 10)} | {Fit("Код", 10)} | {Fit("Байт UTF-8", 12)}");
            Console.WriteLine(new string('-', 38));

            for (int i = 0; i < text.Length; i++)
            {
                if (char.IsHighSurrogate(text[i]) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
                {
                    int codePoint = char.ConvertToUtf32(text[i], text[i + 1]);
                    string pair = text.Substring(i, 2);
                    int utf8Bytes = Encoding.UTF8.GetByteCount(pair);
                    Console.WriteLine($"{Fit(pair, 10)} | {codePoint,10} | {utf8Bytes,12}");
                    i++;
                }
                else
                {
                    char ch = text[i];
                    int code = (int)ch;
                    int utf8Bytes = Encoding.UTF8.GetByteCount(ch.ToString());
                    Console.WriteLine($"{Fit(ch.ToString(), 10)} | {code,10} | {utf8Bytes,12}");
                }
            }

            int charCount = text.Length;
            int byteCount = Encoding.UTF8.GetByteCount(text);
            Console.WriteLine(new string('-', 38));
            Console.WriteLine($"Символів (Length): {charCount}, байтів у UTF-8: {byteCount}");
        }

        static void ShowRoleMenu(string role, string userInfo, bool hasUnsavedChanges)
        {
            Console.Clear();
            string mark = hasUnsavedChanges ? " [є незбережені зміни]" : "";
            Console.WriteLine($"=== Курси іноземних мов | {userInfo} | Роль: {role}{mark} ===");
            Console.WriteLine("1 — показати всі записи");
            Console.WriteLine("2 — знайти за умовою");
            Console.WriteLine("3 — зведена таблиця");

            if (HasRole(role, "адміністратор"))
            {
                Console.WriteLine("4 — додати запис");
                Console.WriteLine("5 — змінити запис");
                Console.WriteLine("6 — видалити запис");
                Console.WriteLine("7 — зберегти у файл");
                Console.WriteLine("8 — завантажити з файлу");
                Console.WriteLine("9 — експорт та імпорт CSV");
                Console.WriteLine("10 — довідник рівнів");
                Console.WriteLine("11 — заповнити тестовими записами");
                Console.WriteLine("12 — дослідження кодування символів");
                Console.WriteLine("13 — змінити пароль");
            }
            else
            {
                Console.WriteLine("4 — дослідження кодування символів");
                Console.WriteLine("5 — змінити пароль");
            }

            Console.WriteLine("0 — вихід з облікового запису");
            Console.Write("Ваш вибір: ");
        }

        static void RunSession(
            int currentUserIndex,
            string[] logins,
            int[] passwordHashes,
            string[] fullNames,
            string[] roles,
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
            int[] catIds,
            string[] catNames,
            bool[] catActive,
            ref int catCount,
            ref int nextCatId,
            int catCapacity,
            int[] userIds,
            string[] userFullNames,
            string[] userRoles,
            bool[] userActive,
            ref int userCount,
            ref int nextUserId,
            int userCapacity,
            ref bool hasUnsavedChanges)
        {
            string role = roles[currentUserIndex];
            bool isAdmin = HasRole(role, "адміністратор");
            bool running = true;

            while (running)
            {
                ShowRoleMenu(role, $"{fullNames[currentUserIndex]} [{logins[currentUserIndex]}]", hasUnsavedChanges);
                string choice = Normalize(Console.ReadLine());
                Console.WriteLine();

                if (choice == "0")
                {
                    running = false;
                }
                else if (choice == "1")
                {
                    ShowAllListeners(ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores, count, catIds, catNames, catCount);
                    Pause();
                }
                else if (choice == "2")
                {
                    SearchMenu(ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores, count, catIds, catNames, catCount);
                    Pause();
                }
                else if (choice == "3")
                {
                    SummaryGridMenu(levelCodes, startDates, currentScores, count, catIds, catNames, catCount);
                    Pause();
                }
                else if (isAdmin && choice == "4")
                {
                    if (AddListener(role, ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores, ref count, ref nextId, capacity, catIds, catNames, catActive, catCount))
                    {
                        hasUnsavedChanges = true;
                    }
                    Pause();
                }
                else if (isAdmin && choice == "5")
                {
                    if (EditListener(role, ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores, count, catIds, catNames, catActive, catCount))
                    {
                        hasUnsavedChanges = true;
                    }
                    Pause();
                }
                else if (isAdmin && choice == "6")
                {
                    if (DeleteListener(role, ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores, ref count))
                    {
                        hasUnsavedChanges = true;
                    }
                    Pause();
                }
                else if (isAdmin && choice == "7")
                {
                    SaveAllData(
                        ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores, count,
                        catIds, catNames, catActive, catCount,
                        userIds, logins, passwordHashes, userFullNames, userRoles, userActive, userCount,
                        ref hasUnsavedChanges);
                    Pause();
                }
                else if (isAdmin && choice == "8")
                {
                    LoadAllData(
                        ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores,
                        ref count, ref nextId, capacity,
                        catIds, catNames, catActive, ref catCount, ref nextCatId, catCapacity,
                        userIds, logins, passwordHashes, userFullNames, userRoles, userActive, ref userCount, ref nextUserId, userCapacity,
                        ref hasUnsavedChanges);
                    Pause();
                }
                else if (isAdmin && choice == "9")
                {
                    CsvMenu(
                        role,
                        ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores,
                        ref count, ref nextId, capacity,
                        catIds, catNames, catActive, ref catCount, ref nextCatId, catCapacity,
                        ref hasUnsavedChanges);
                    Pause();
                }
                else if (isAdmin && choice == "10")
                {
                    if (LevelsMenu(role, catIds, catNames, catActive, ref catCount, ref nextCatId, catCapacity))
                    {
                        hasUnsavedChanges = true;
                    }
                    Pause();
                }
                else if (isAdmin && choice == "11")
                {
                    static int FindLevelIdByName(int[] catIds, string[] catNames, int catCount, string name)
                    {
                        for (int i = 0; i < catCount; i++)
                        {
                            if (string.Equals(catNames[i], name, StringComparison.OrdinalIgnoreCase))
                            {
                                return catIds[i];
                            }
                        }
                        return catCount > 0 ? catIds[0] : 1;
                    }
                    Pause();
                }
                else if ((isAdmin && choice == "12") || (!isAdmin && choice == "4"))
                {
                    RunEncodingLab();
                    Pause();
                }
                else if ((isAdmin && choice == "13") || (!isAdmin && choice == "5"))
                {
                    if (ChangePassword(currentUserIndex, passwordHashes))
                    {
                        hasUnsavedChanges = true;
                    }
                    Pause();
                }
                else
                {
                    Console.WriteLine("Немає такого пункту меню. Спробуйте ще раз.");
                    Pause();
                }
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу для повернення в меню...");
            Console.ReadKey(true);
            Console.Clear();
        }

        static string Normalize(string input)
        {
            if (input == null)
            {
                return "";
            }

            string result = input.Trim();
            while (result.Contains("  "))
            {
                result = result.Replace("  ", " ");
            }
            return result;
        }

        static bool LooksLikeName(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return false;
            }

            int letterCount = 0;
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (char.IsLetter(c))
                {
                    letterCount++;
                }
                else if (c != ' ' && c != '-' && c != '\'')
                {
                    return false;
                }
            }

            return letterCount >= 2;
        }

        static string Fit(string value, int width)
        {
            if (value == null)
            {
                value = "";
            }

            if (value.Length <= width)
            {
                return value.PadRight(width);
            }

            if (width <= 1)
            {
                return "…";
            }

            return value.Substring(0, width - 1) + "…";
        }

        static string ReadNonEmptyText(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Normalize(Console.ReadLine());
                if (input.Length > 0)
                {
                    return input;
                }
                Console.WriteLine("Помилка: поле не може бути порожнім.");
            }
        }

        static string ReadTextInRange(string prompt, int minLength, int maxLength)
        {
            while (true)
            {
                string input = ReadNonEmptyText(prompt);
                if (input.Length >= minLength && input.Length <= maxLength)
                {
                    return input;
                }
                Console.WriteLine($"Помилка: довжина рядка має бути від {minLength} до {maxLength} символів.");
            }
        }

        static string ReadNameText(string prompt)
        {
            while (true)
            {
                string input = ReadNonEmptyText(prompt);
                if (LooksLikeName(input))
                {
                    return input;
                }
                Console.WriteLine("Помилка: введіть щонайменше дві літери (дозволені літери, пробіл, дефіс та апостроф).");
            }
        }

        static string ReadOptionalText(string prompt, string currentValue)
        {
            Console.Write($"{prompt} [{currentValue}]: ");
            string input = Normalize(Console.ReadLine());
            if (input.Length == 0)
            {
                return currentValue;
            }
            return input;
        }

        static string ReadOptionalNameText(string prompt, string currentValue)
        {
            while (true)
            {
                Console.Write($"{prompt} [{currentValue}]: ");
                string input = Normalize(Console.ReadLine());
                if (input.Length == 0)
                {
                    return currentValue;
                }
                if (LooksLikeName(input))
                {
                    return input;
                }
                Console.WriteLine("Помилка: введіть щонайменше дві літери (дозволені літери, пробіл, дефіс та апостроф) або натисніть Enter.");
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Normalize(Console.ReadLine());
                if (input.Length > 0 && int.TryParse(input, out int value)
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
                string input = Normalize(Console.ReadLine());
                if (input.Length == 0)
                {
                    return currentValue;
                }
                if (int.TryParse(input, out int value) && value >= min && value <= max)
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
                string input = Normalize(Console.ReadLine());
                if (input.Length > 0)
                {
                    string normalized = input.Replace(',', '.');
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
                string input = Normalize(Console.ReadLine());
                if (input.Length == 0)
                {
                    return currentValue;
                }
                string normalized = input.Replace(',', '.');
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
                string input = Normalize(Console.ReadLine());
                if (input.Length > 0 && DateTime.TryParseExact(
                    input,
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
                string input = Normalize(Console.ReadLine());
                if (input.Length == 0)
                {
                    return currentValue;
                }
                if (DateTime.TryParseExact(
                    input,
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

        static int LevelIndexById(int[] catIds, int catCount, int code)
        {
            for (int i = 0; i < catCount; i++)
            {
                if (catIds[i] == code)
                {
                    return i;
                }
            }
            return -1;
        }

        static string LevelName(int[] catIds, string[] catNames, int catCount, int code)
        {
            int idx = LevelIndexById(catIds, catCount, code);
            if (idx >= 0)
            {
                return catNames[idx];
            }
            return "(невідомий)";
        }

        static bool AddLevelItem(int[] catIds, string[] catNames, bool[] catActive, ref int catCount, ref int nextCatId, int catCapacity, string name)
        {
            string normalizedName = Normalize(name);
            if (catCount >= catCapacity || normalizedName.Length == 0)
            {
                return false;
            }

            for (int i = 0; i < catCount; i++)
            {
                if (string.Equals(catNames[i], normalizedName, StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }

            catIds[catCount] = nextCatId;
            catNames[catCount] = normalizedName;
            catActive[catCount] = true;
            catCount++;
            nextCatId++;
            return true;
        }

        static bool HandleAddLevel(string currentRole, int[] catIds, string[] catNames, bool[] catActive, ref int catCount, ref int nextCatId, int catCapacity)
        {
            if (!HasRole(currentRole, "адміністратор"))
            {
                Console.WriteLine("Доступ заборонено: потрібна роль «адміністратор».");
                return false;
            }

            if (catCount >= catCapacity)
            {
                Console.WriteLine("Довідник заповнений.");
                return false;
            }

            string name = ReadNonEmptyText("Назва рівня курсу: ");
            for (int i = 0; i < catCount; i++)
            {
                if (string.Equals(catNames[i], name, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Така назва рівня вже існує у довіднику.");
                    return false;
                }
            }

            if (AddLevelItem(catIds, catNames, catActive, ref catCount, ref nextCatId, catCapacity, name))
            {
                Console.WriteLine($"Додано рівень №{catIds[catCount - 1]}: {name}.");
                return true;
            }
            return false;
        }

        static void ShowAllLevels(int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            if (catCount <= 0)
            {
                Console.WriteLine("Довідник рівнів порожній.");
                return;
            }

            Console.WriteLine($"{"Код",4} {Fit("Назва рівня", 22)} {"Стан",10}");
            Console.WriteLine(new string('-', 38));

            for (int i = 0; i < catCount; i++)
            {
                string state = catActive[i] ? "активний" : "вимкнений";
                Console.WriteLine($"{catIds[i],4} {Fit(catNames[i], 22)} {state,10}");
            }

            Console.WriteLine($"\nПозицій у довіднику: {catCount}.");
        }

        static bool DisableLevelItem(string currentRole, int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            if (!HasRole(currentRole, "адміністратор"))
            {
                Console.WriteLine("Доступ заборонено: потрібна роль «адміністратор».");
                return false;
            }

            if (catCount <= 0)
            {
                Console.WriteLine("Довідник порожній.");
                return false;
            }

            ShowAllLevels(catIds, catNames, catActive, catCount);
            int code = ReadInt("Введіть код рівня для вимкнення: ", 1, int.MaxValue);
            int idx = LevelIndexById(catIds, catCount, code);
            if (idx == -1)
            {
                Console.WriteLine($"Рівня з кодом {code} не знайдено.");
                return false;
            }

            if (!catActive[idx])
            {
                Console.WriteLine($"Рівень \"{catNames[idx]}\" вже вимкнений.");
                return false;
            }

            catActive[idx] = false;
            Console.WriteLine($"Рівень \"{catNames[idx]}\" вимкнено (історичні записи збережено).");
            return true;
        }

        static int SelectActiveLevelCode(int[] catIds, string[] catNames, bool[] catActive, int catCount, int? currentCode)
        {
            int activeCount = 0;
            for (int i = 0; i < catCount; i++)
            {
                if (catActive[i])
                {
                    activeCount++;
                }
            }

            if (activeCount == 0)
            {
                Console.WriteLine("Немає активних рівнів у довіднику. Спочатку додайте активний рівень.");
                return -1;
            }

            Console.WriteLine("Доступні активні рівні курсу:");
            for (int i = 0; i < catCount; i++)
            {
                if (catActive[i])
                {
                    Console.WriteLine($"  {catIds[i]} — {catNames[i]}");
                }
            }

            if (currentCode.HasValue)
            {
                while (true)
                {
                    Console.Write($"Код рівня [{currentCode.Value}]: ");
                    string input = Normalize(Console.ReadLine());
                    if (input.Length == 0)
                    {
                        return currentCode.Value;
                    }
                    if (int.TryParse(input, out int chosen))
                    {
                        int idx = LevelIndexById(catIds, catCount, chosen);
                        if (idx >= 0 && catActive[idx])
                        {
                            return chosen;
                        }
                    }
                    Console.WriteLine("Помилка: оберіть код зі списку активних позицій або натисніть Enter.");
                }
            }

            while (true)
            {
                int chosen = ReadInt("Оберіть код активного рівня: ", 1, int.MaxValue);
                int idx = LevelIndexById(catIds, catCount, chosen);
                if (idx >= 0 && catActive[idx])
                {
                    return chosen;
                }
                Console.WriteLine("Помилка: обрано неактивний або неіснуючий код рівня.");
            }
        }

        static bool LevelsMenu(string currentRole, int[] catIds, string[] catNames, bool[] catActive, ref int catCount, ref int nextCatId, int catCapacity)
        {
            if (!HasRole(currentRole, "адміністратор"))
            {
                Console.WriteLine("Доступ заборонено: керування довідником доступне лише адміністратору.");
                return false;
            }

            Console.WriteLine("=== Довідник рівнів курсів ===");
            Console.WriteLine("1 — переглянути всі позиції");
            Console.WriteLine("2 — додати нову позицію");
            Console.WriteLine("3 — вимкнути позицію");
            Console.Write("Ваш вибір: ");
            string choice = Normalize(Console.ReadLine());
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    ShowAllLevels(catIds, catNames, catActive, catCount);
                    return false;
                case "2":
                    return HandleAddLevel(currentRole, catIds, catNames, catActive, ref catCount, ref nextCatId, catCapacity);
                case "3":
                    return DisableLevelItem(currentRole, catIds, catNames, catActive, catCount);
                default:
                    Console.WriteLine("Некоректний вибір у довіднику.");
                    return false;
            }
        }

        static double[,] BuildSummaryGrid(
            int[] levelCodes,
            DateTime[] startDates,
            double[] currentScores,
            int count,
            int[] catIds,
            int catCount,
            int mode)
        {
            double[,] grid = new double[catCount, 12];

            for (int k = 0; k < count; k++)
            {
                int row = LevelIndexById(catIds, catCount, levelCodes[k]);
                int col = startDates[k].Month - 1;
                if (row >= 0 && col >= 0 && col < 12)
                {
                    if (mode == 1)
                    {
                        grid[row, col] += 1.0;
                    }
                    else
                    {
                        grid[row, col] += currentScores[k];
                    }
                }
            }

            return grid;
        }

        static void ComputeMarginTotals(double[,] grid, out double[] rowTotals, out double[] colTotals, out double grandTotal, out double colGrandTotal)
        {
            int rows = grid.GetLength(0);
            int cols = grid.GetLength(1);

            rowTotals = new double[rows];
            colTotals = new double[cols];
            grandTotal = 0.0;
            colGrandTotal = 0.0;

            for (int i = 0; i < rows; i++)
            {
                double rSum = 0.0;
                for (int j = 0; j < cols; j++)
                {
                    double v = grid[i, j];
                    rSum += v;
                    colTotals[j] += v;
                }
                rowTotals[i] = rSum;
                grandTotal += rSum;
            }

            for (int j = 0; j < cols; j++)
            {
                colGrandTotal += colTotals[j];
            }
        }

        static void PrintSummaryGrid(double[,] grid, string[] catNames, int mode)
        {
            int rows = grid.GetLength(0);
            int cols = grid.GetLength(1);

            ComputeMarginTotals(grid, out double[] rowTotals, out double[] colTotals, out double grandTotal, out double colGrandTotal);

            string modeLabel = mode == 1 ? "кількість записів" : "сума поточних балів";
            Console.WriteLine($"=== Зведена таблиця по місяцях ({modeLabel}) ===");
            Console.Write($"{Fit("Рівень", 18)} ");
            for (int m = 1; m <= cols; m++)
            {
                Console.Write($"{m,6}");
            }
            Console.WriteLine($"{"Разом",8}");
            Console.WriteLine(new string('-', 18 + 1 + cols * 6 + 8));

            for (int i = 0; i < rows; i++)
            {
                Console.Write($"{Fit(catNames[i], 18)} ");
                for (int j = 0; j < cols; j++)
                {
                    if (mode == 1)
                    {
                        Console.Write($"{(int)grid[i, j],6}");
                    }
                    else
                    {
                        Console.Write($"{grid[i, j],6:F1}");
                    }
                }

                if (mode == 1)
                {
                    Console.WriteLine($"{(int)rowTotals[i],8}");
                }
                else
                {
                    Console.WriteLine($"{rowTotals[i],8:F1}");
                }
            }

            Console.WriteLine(new string('-', 18 + 1 + cols * 6 + 8));
            Console.Write($"{Fit("Разом", 18)} ");
            for (int j = 0; j < cols; j++)
            {
                if (mode == 1)
                {
                    Console.Write($"{(int)colTotals[j],6}");
                }
                else
                {
                    Console.Write($"{colTotals[j],6:F1}");
                }
            }

            if (mode == 1)
            {
                Console.WriteLine($"{(int)grandTotal,8}");
                Console.WriteLine($"\nПеревірка контрольних сум: сума підсумків рядків = {(int)grandTotal}, сума підсумків стовпців = {(int)colGrandTotal}.");
            }
            else
            {
                Console.WriteLine($"{grandTotal,8:F1}");
                Console.WriteLine($"\nПеревірка контрольних сум: сума підсумків рядків = {grandTotal:F2}, сума підсумків стовпців = {colGrandTotal:F2}.");
            }
        }

        static void SummaryGridMenu(int[] levelCodes, DateTime[] startDates, double[] currentScores, int count, int[] catIds, string[] catNames, int catCount)
        {
            if (catCount <= 0)
            {
                Console.WriteLine("Довідник рівнів порожній: немає рядків для побудови зведеної таблиці.");
                return;
            }

            if (count <= 0)
            {
                Console.WriteLine("Сховище записів порожнє: даних для зведеної таблиці немає.");
                return;
            }

            Console.WriteLine("Оберіть режим зведеної таблиці:");
            Console.WriteLine("1 — кількість записів");
            Console.WriteLine("2 — сума числового поля (поточний бал)");
            Console.Write("Ваш вибір: ");
            string input = Normalize(Console.ReadLine());
            Console.WriteLine();

            int mode = input == "2" ? 2 : 1;
            double[,] grid = BuildSummaryGrid(levelCodes, startDates, currentScores, count, catIds, catCount, mode);
            PrintSummaryGrid(grid, catNames, mode);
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
            Console.WriteLine($"{"№",3} {Fit("Договір", 8)} {Fit("Прізвище", 13)} {Fit("Мова", 11)} {Fit("Рівень", 18)} {Fit("Група", 10)} {"Початок",10} {"Міс.",4} {"Бал",6}");
            Console.WriteLine(new string('-', 90));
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
            double[] currentScores,
            int[] catIds,
            string[] catNames,
            int catCount)
        {
            string lvlTitle = LevelName(catIds, catNames, catCount, levelCodes[index]);
            Console.WriteLine(
                $"{ids[index],3} " +
                $"{Fit(contractNumbers[index], 8)} " +
                $"{Fit(lastNames[index], 13)} " +
                $"{Fit(languages[index], 11)} " +
                $"{Fit(lvlTitle, 18)} " +
                $"{Fit(groups[index], 10)} " +
                $"{startDates[index].ToString("dd.MM.yyyy"),10} " +
                $"{paidMonths[index],4} " +
                $"{currentScores[index],6:F2}");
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
            contractNumbers[count] = Normalize(contract);
            lastNames[count] = Normalize(lastName);
            languages[count] = Normalize(language);
            levelCodes[count] = levelCode;
            groups[count] = Normalize(group);
            startDates[count] = startDate;
            paidMonths[count] = months;
            currentScores[count] = score;

            count++;
            nextId++;
        }

        static bool AddListener(
            string currentRole,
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
            int[] catIds,
            string[] catNames,
            bool[] catActive,
            int catCount)
        {
            if (!HasRole(currentRole, "адміністратор"))
            {
                Console.WriteLine("Доступ заборонено: додавати записи може лише адміністратор.");
                return false;
            }

            if (count >= capacity)
            {
                Console.WriteLine("Сховище заповнене. Додати новий запис неможливо.");
                return false;
            }

            int selectedLevel = SelectActiveLevelCode(catIds, catNames, catActive, catCount, levelCodes[index]);
            if (selectedLevel < 0)
            {
                return false;
            }

            Console.WriteLine($"Редагування запису №{ids[index]} (номер запису не змінюється):");
            contractNumbers[index] = ReadOptionalText("Номер договору", contractNumbers[index]);
            lastNames[index] = ReadOptionalNameText("Прізвище слухача", lastNames[index]);
            languages[index] = ReadOptionalNameText("Мова навчання", languages[index]);
            levelCodes[index] = selectedLevel;
            groups[index] = ReadOptionalText("Назва навчальної групи", groups[index]);
            startDates[index] = ReadOptionalDate("Дата початку (дд.мм.рррр)", startDates[index]);
            paidMonths[index] = ReadOptionalInt("Оплачено місяців (1–24)", 1, 24, paidMonths[index]);
            currentScores[index] = ReadOptionalDouble("Поточний бал (0–100)", 0.0, 100.0, currentScores[index]);

            Console.WriteLine($"Запис №{ids[index]} оновлено.");
            return true;

            string contract = ReadNonEmptyText("Номер договору: ");
            string lastName = ReadNameText("Прізвище слухача: ");
            string language = ReadNameText("Мова навчання: ");
            string group = ReadNonEmptyText("Назва навчальної групи: ");
            DateTime startDate = ReadDate("Дата початку навчання (дд.мм.рррр): ");
            int months = ReadInt("Оплачено місяців (1–24): ", 1, 24);
            double score = ReadDouble("Поточний бал (0–100): ", 0.0, 100.0);

            AppendRecord(ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores, ref count, ref nextId, capacity, contract, lastName, language, selectedLevelCode, group, startDate, months, score);
            Console.WriteLine($"Додано запис №{ids[count - 1]} (договір {contract}).");
            return true;
        }

        int idA1 = FindLevelIdByName(catIds, catNames, catCount, "A1 Elementary");
        int idA2 = FindLevelIdByName(catIds, catNames, catCount, "A2 Pre-Intermediate");
        int idB1 = FindLevelIdByName(catIds, catNames, catCount, "B1 Intermediate");
        int idB2 = FindLevelIdByName(catIds, catNames, catCount, "B2 Upper-Intermediate");

        int[] sampleLevels = { idB1, idA1, idB2, idA2, idA2, idB1 };
        {
            if (!HasRole(currentRole, "адміністратор"))
            {
                Console.WriteLine("Доступ заборонено: заповнювати тестовими записами може лише адміністратор.");
                return false;
            }

            string[] defaultLevels = { "A1 Elementary", "A2 Pre-Intermediate", "B1 Intermediate", "B2 Upper-Intermediate" };
            for (int i = 0; i < defaultLevels.Length; i++)
            {
                AddLevelItem(catIds, catNames, catActive, ref catCount, ref nextCatId, catCapacity, defaultLevels[i]);
            }

            string[] sampleContracts = { "Д-101", "Д-102", "Д-103", "Д-104", "Д-105", "Д-106" };
            string[] sampleLastNames = { "Коваленко", "Бондар", "Ткаченко", "Шевчук", "Мельник", "Кравченко" };
            string[] sampleLanguages = { "Англійська", "Німецька", "Англійська", "Польська", "Німецька", "Англійська" };
            int[] sampleLevels = { 3, 1, 4, 2, 2, 3 };
            string[] sampleGroups = { "EN-B1-1", "DE-A1-1", "EN-B2-1", "PL-A2-1", "DE-A2-1", "EN-B1-1" };
            DateTime[] sampleDates =
            {
                new DateTime(2026, 9, 1),
                new DateTime(2026, 9, 3),
                new DateTime(2026, 10, 5),
                new DateTime(2026, 10, 7),
                new DateTime(2026, 11, 10),
                new DateTime(2026, 11, 1)
            };
            int[] sampleMonths = { 3, 2, 4, 2, 3, 3 };
            double[] sampleScores = { 84.5, 76.0, 91.0, 82.0, 79.5, 88.5 };

            int added = 0;
            for (int i = 0; i < sampleContracts.Length; i++)
            {
                if (count >= capacity)
                {
                    Console.WriteLine($"Досягнуто ліміт сховища ({capacity}). Додано записів: {added}.");
                    return added > 0;
                }

                AppendRecord(
                    ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores,
                    ref count, ref nextId, capacity,
                    sampleContracts[i], sampleLastNames[i], sampleLanguages[i], sampleLevels[i],
                    sampleGroups[i], sampleDates[i], sampleMonths[i], sampleScores[i]);
                added++;
            }

            Console.WriteLine($"Довідник готовий ({catCount} рівнів). Додано записів: {added}. Усього: {count}.");
            return added > 0;
        }

        static bool MatchesTextQuery(string source, string query, bool startsWithOnly)
        {
            if (source == null)
            {
                return false;
            }

            if (startsWithOnly)
            {
                return source.StartsWith(query, StringComparison.OrdinalIgnoreCase);
            }

            return source.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        static void SearchByAllTextFields(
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
            string query,
            bool startsWithOnly,
            int[] catIds,
            string[] catNames,
            int catCount)
        {
            int matches = 0;
            bool headerPrinted = false;

            for (int i = 0; i < count; i++)
            {
                string levelTitle = LevelName(catIds, catNames, catCount, levelCodes[i]);
                string matchedFields = "";

                if (MatchesTextQuery(contractNumbers[i], query, startsWithOnly))
                {
                    matchedFields += "Договір, ";
                }
                if (MatchesTextQuery(lastNames[i], query, startsWithOnly))
                {
                    matchedFields += "Прізвище, ";
                }
                if (MatchesTextQuery(languages[i], query, startsWithOnly))
                {
                    matchedFields += "Мова, ";
                }
                if (MatchesTextQuery(levelTitle, query, startsWithOnly))
                {
                    matchedFields += "Рівень, ";
                }
                if (MatchesTextQuery(groups[i], query, startsWithOnly))
                {
                    matchedFields += "Група, ";
                }

                if (matchedFields.Length > 0)
                {
                    matchedFields = matchedFields.Substring(0, matchedFields.Length - 2);
                    if (!headerPrinted)
                    {
                        PrintTableHeader();
                        headerPrinted = true;
                    }
                    PrintListenerRow(i, ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores, catIds, catNames, catCount);
                    Console.WriteLine($"    Збіг у полях: {matchedFields}");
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
            double maxScore,
            int[] catIds,
            string[] catNames,
            int catCount)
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
                    PrintListenerRow(i, ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores, catIds, catNames, catCount);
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
            int count,
            int[] catIds,
            string[] catNames,
            int catCount)
        {
            if (count <= 0)
            {
                Console.WriteLine("Сховище порожнє. Пошук неможливий.");
                return;
            }

            Console.WriteLine("Оберіть тип пошуку:");
            Console.WriteLine("1 — за текстом у всіх текстових полях (без урахування регістру)");
            Console.WriteLine("2 — за діапазоном поточного балу");
            Console.Write("Ваш вибір: ");
            string mode = Normalize(Console.ReadLine());

            if (mode == "1")
            {
                string query = ReadNonEmptyText("Введіть фрагмент тексту для пошуку: ");
                Console.WriteLine("Режим збігу:");
                Console.WriteLine("1 — будь-де в рядку");
                Console.WriteLine("2 — лише з початку значення");
                string matchMode = Normalize(Console.ReadLine());
                bool startsWithOnly = matchMode == "2";
                SearchByAllTextFields(ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores, count, query, startsWithOnly, catIds, catNames, catCount);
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
                SearchByScoreRange(ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores, count, fromScore, toScore, catIds, catNames, catCount);
            }
            else
            {
                Console.WriteLine("Некоректний вибір режиму пошуку.");
            }
        }

        static bool EditListener(
            string currentRole,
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
            int[] catIds,
            string[] catNames,
            bool[] catActive,
            int catCount)
        {
            if (!HasRole(currentRole, "адміністратор"))
            {
                Console.WriteLine("Доступ заборонено: змінювати записи може лише адміністратор.");
                return false;
            }

            if (count <= 0)
            {
                Console.WriteLine("Сховище порожнє. Змінювати нічого.");
                return false;
            }

            int targetId = ReadInt("Введіть номер запису для зміни: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, targetId);
            if (index == -1)
            {
                Console.WriteLine($"Запису з номером {targetId} не знайдено.");
                return false;
            }

            Console.WriteLine($"Редагування запису №{ids[index]} (номер запису не змінюється):");
            contractNumbers[index] = ReadOptionalText("Номер договору", contractNumbers[index]);
            lastNames[index] = ReadOptionalNameText("Прізвище слухача", lastNames[index]);
            languages[index] = ReadOptionalNameText("Мова навчання", languages[index]);
            levelCodes[index] = SelectActiveLevelCode(catIds, catNames, catActive, catCount, levelCodes[index]);
            groups[index] = ReadOptionalText("Назва навчальної групи", groups[index]);
            startDates[index] = ReadOptionalDate("Дата початку (дд.мм.рррр)", startDates[index]);
            paidMonths[index] = ReadOptionalInt("Оплачено місяців (1–24)", 1, 24, paidMonths[index]);
            currentScores[index] = ReadOptionalDouble("Поточний бал (0–100)", 0.0, 100.0, currentScores[index]);

            Console.WriteLine($"Запис №{ids[index]} оновлено.");
            return true;
        }

        static void ShiftLeftRecords(

            if (count <= 0 || index < 0 || index >= count)
            {
                return;
            }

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

        static bool DeleteListener(
            string currentRole,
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
            if (!HasRole(currentRole, "адміністратор"))
            {
                Console.WriteLine("Доступ заборонено: видаляти записи може лише адміністратор.");
                return false;
            }

            if (count <= 0)
            {
                Console.WriteLine("Сховище порожнє. Видаляти нічого.");
                return false;
            }

            int targetId = ReadInt("Введіть номер запису для видалення: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, targetId);
            if (index == -1)
            {
                Console.WriteLine($"Запису з номером {targetId} не знайдено.");
                return false;
            }

            Console.Write($"Справді видалити запис №{ids[index]} ({lastNames[index]}, договір {contractNumbers[index]})? (так/ні): ");
            string confirm = Normalize(Console.ReadLine()).ToLower();
            if (confirm != "так")
            {
                Console.WriteLine("Видалення скасовано.");
                return false;
            }

            ShiftLeftRecords(ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores, index, ref count);
            Console.WriteLine($"Запис №{targetId} видалено. Залишилось записів: {count}.");
            return true;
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
            int count,
            int[] catIds,
            string[] catNames,
            int catCount)
        {
            if (count <= 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            PrintTableHeader();
            for (int i = 0; i < count; i++)
            {
                PrintListenerRow(i, ids, contractNumbers, lastNames, languages, levelCodes, groups, startDates, paidMonths, currentScores, catIds, catNames, catCount);
            }
            Console.WriteLine($"\nЗаписів: {count}.");
        }
    }
}