using System;
using System.Text;

class Program
{
    const int MaxRecords = 50;

    static int[] ids = new int[MaxRecords];
    static string[] titles = new string[MaxRecords];
    static string[] authors = new string[MaxRecords];
    static int[] years = new int[MaxRecords];

    static int count = 0;
    static int nextId = 1;

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        SeedData();

        while (true)
        {
            Console.WriteLine("\n=== ДОВІДНИК КНИГ ===");
            Console.WriteLine("1. Показати всі записи");
            Console.WriteLine("2. Додати запис");
            Console.WriteLine("3. Редагувати запис");
            Console.WriteLine("4. Пошук за назвою (без регістру)");
            Console.WriteLine("5. Мультипошук за всіма текстовими полями (Рівень Б)");
            Console.WriteLine("0. Вихід");
            Console.Write("Ваш вибір: ");

            string choice = Normalize(Console.ReadLine());

            switch (choice)
            {
                case "1":
                    ShowAll();
                    break;
                case "2":
                    AddRecord();
                    break;
                case "3":
                    EditRecord();
                    break;
                case "4":
                    SearchByTitle();
                    break;
                case "5":
                    SearchMultiField();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Невідома команда.");
                    break;
            }
        }
    }

    static void SeedData()
    {
        AddInternal("Тигролови", "Іван Багряний", 1944);
        AddInternal("Тіні забутих предків", "Михайло Коцюбинський", 1911);
        AddInternal("Неймовірно довга назва історичного роману про козацьку добу та пригоди", "Пилип'юк-Коваль", 2021);
    }

    static void AddInternal(string title, string author, int year)
    {
        if (count >= MaxRecords) return;
        ids[count] = nextId++;
        titles[count] = Normalize(title);
        authors[count] = Normalize(author);
        years[count] = year;
        count++;
    }

    static string Normalize(string input)
    {
        if (input == null) return "";
        string result = input.Trim();

        while (result.Contains("  "))
        {
            result = result.Replace("  ", " ");
        }

        return result;
    }

    static string Fit(string value, int width)
    {
        if (value.Length <= width)
        {
            return value.PadRight(width);
        }

        return value.Substring(0, width - 1) + "…";
    }

    static bool IsValidNameOrTitle(string value)
    {
        if (value.Length < 2) return false;

        int letterCount = 0;

        for (int i = 0; i < value.Length; i++)
        {
            char c = value[i];

            if (char.IsLetter(c))
            {
                letterCount++;
            }
            else if (c != ' ' && c != '-' && c != '\'' && c != '’')
            {
                return false;
            }
        }

        return letterCount >= 2;
    }

    static string ReadValidatedText(string prompt, int minLength, int maxLength)
    {
        while (true)
        {
            Console.Write(prompt);
            string value = Normalize(Console.ReadLine());

            if (value.Length < minLength)
            {
                Console.WriteLine($"Помилка: потрібно щонайменше {minLength} символи.");
                continue;
            }

            if (value.Length > maxLength)
            {
                Console.WriteLine($"Помилка: не більше {maxLength} символів.");
                continue;
            }

            if (!IsValidNameOrTitle(value))
            {
                Console.WriteLine("Помилка: дозволені лише літери, пробіли, дефіси та апострофи (мінімум 2 літери).");
                continue;
            }

            return value;
        }
    }

    static int ReadInt(string prompt, int min, int max)
    {
        while (true)
        {
            Console.Write(prompt);
            string raw = Normalize(Console.ReadLine());
            if (int.TryParse(raw, out int num) && num >= min && num <= max)
            {
                return num;
            }
            Console.WriteLine($"Помилка: введіть ціле число від {min} до {max}.");
        }
    }

    static void ShowAll()
    {
        if (count == 0)
        {
            Console.WriteLine("Довідник порожній.");
            return;
        }

        Console.WriteLine("\n" + new string('-', 62));
        Console.WriteLine($"{"ID",4} | {Fit("Назва", 26)} | {Fit("Автор", 20)} | {"Рік",4}");
        Console.WriteLine(new string('-', 62));

        for (int i = 0; i < count; i++)
        {
            Console.WriteLine($"{ids[i],4} | {Fit(titles[i], 26)} | {Fit(authors[i], 20)} | {years[i],4}");
        }
        Console.WriteLine(new string('-', 62));
    }

    static void AddRecord()
    {
        if (count >= MaxRecords)
        {
            Console.WriteLine("Довідник заповнений.");
            return;
        }

        string title = ReadValidatedText("Введіть назву: ", 2, 100);
        string author = ReadValidatedText("Введіть автора: ", 2, 60);
        int year = ReadInt("Введіть рік видання: ", 1000, 2026);

        ids[count] = nextId++;
        titles[count] = title;
        authors[count] = author;
        years[count] = year;
        count++;

        Console.WriteLine("Запис успішно додано.");
    }

    static void EditRecord()
    {
        int id = ReadInt("Введіть ID запису для редагування: ", 1, 100000);
        int index = -1;

        for (int i = 0; i < count; i++)
        {
            if (ids[i] == id)
            {
                index = i;
                break;
            }
        }

        if (index == -1)
        {
            Console.WriteLine("Запис із таким ID не знайдено.");
            return;
        }

        Console.WriteLine($"Поточна назва: {titles[index]}");
        titles[index] = ReadValidatedText("Нова назва: ", 2, 100);

        Console.WriteLine($"Поточний автор: {authors[index]}");
        authors[index] = ReadValidatedText("Новий автор: ", 2, 60);

        years[index] = ReadInt("Новий рік видання: ", 1000, 2026);

        Console.WriteLine("Запис оновлено.");
    }

    static void SearchByTitle()
    {
        Console.Write("Частина назви: ");
        string query = Normalize(Console.ReadLine());

        if (query.Length == 0)
        {
            Console.WriteLine("Нічого шукати (порожній запит).");
            return;
        }

        int found = 0;
        Console.WriteLine();

        for (int i = 0; i < count; i++)
        {
            if (titles[i].IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
            {
                Console.WriteLine($"{ids[i],4} | {Fit(titles[i], 26)} | {Fit(authors[i], 20)} | {years[i],4}");
                found++;
            }
        }

        if (found == 0)
        {
            Console.WriteLine($"За запитом «{query}» нічого не знайдено.");
        }
        else
        {
            Console.WriteLine($"\nЗнайдено записів: {found}.");
        }
    }

    static void SearchMultiField()
    {
        Console.WriteLine("Оберіть режим пошуку:");
        Console.WriteLine("1. Будь-де в рядку (IndexOf)");
        Console.WriteLine("2. Тільки з початку значення (StartsWith)");
        Console.Write("Режим (1 або 2): ");
        string mode = Normalize(Console.ReadLine());

        bool onlyFromStart = (mode == "2");

        Console.Write("Введіть пошуковий запит: ");
        string query = Normalize(Console.ReadLine());

        if (query.Length == 0)
        {
            Console.WriteLine("Нічого шукати (порожній запит).");
            return;
        }

        int found = 0;
        Console.WriteLine();

        for (int i = 0; i < count; i++)
        {
            bool matchTitle = Matches(titles[i], query, onlyFromStart);
            bool matchAuthor = Matches(authors[i], query, onlyFromStart);

            if (matchTitle || matchAuthor)
            {
                string matchedFields = "";
                if (matchTitle && matchAuthor)
                    matchedFields = "Назва, Автор";
                else if (matchTitle)
                    matchedFields = "Назва";
                else
                    matchedFields = "Автор";

                Console.WriteLine($"{ids[i],4} | {Fit(titles[i], 24)} | {Fit(authors[i], 18)} | {years[i],4} | Збіг: [{matchedFields}]");
                found++;
            }
        }

        if (found == 0)
        {
            Console.WriteLine($"За запитом «{query}» збігів не знайдено.");
        }
        else
        {
            Console.WriteLine($"\nЗнайдено записів: {found}.");
        }
    }

    static bool Matches(string source, string query, bool onlyFromStart)
    {
        if (onlyFromStart)
        {
            return source.StartsWith(query, StringComparison.OrdinalIgnoreCase);
        }
        return source.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
    }
}





