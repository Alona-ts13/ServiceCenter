using System;
using System.Globalization;
using System.IO;
using System.Text;

namespace Lab15App
{
    internal class Program
    {
        const int Capacity = 100;
        const int CatCapacity = 50;
        const int UserCapacity = 50;

        static int[] ids = new int[Capacity];
        static string[] clients = new string[Capacity];
        static string[] devices = new string[Capacity];
        static DateTime[] accepted = new DateTime[Capacity];
        static double[] costs = new double[Capacity];
        static int[] statusIds = new int[Capacity];
        static int count = 0;

        static int[] catIds = new int[CatCapacity];
        static string[] catNames = new string[CatCapacity];
        static int catCount = 0;

        static string[] logins = new string[UserCapacity];
        static string[] passwords = new string[UserCapacity];
        static string[] roles = new string[UserCapacity];
        static int userCount = 0;

        static bool hasUnsavedChanges = false;

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            PrintFilePaths();
            LoadAllData();
            hasUnsavedChanges = false;

            RunMenu();
        }

        static string PathTo(string name)
        {
            return Path.Combine(AppContext.BaseDirectory, name);
        }

        static void PrintFilePaths()
        {
            Console.WriteLine($"Файл записів: {PathTo("records.txt")}");
            Console.WriteLine($"Файл довідника: {PathTo("categories.txt")}");
            Console.WriteLine($"Файл користувачів: {PathTo("users.txt")}");
        }

        static void RunMenu()
        {
            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("1 - Додати запис");
                Console.WriteLine("2 - Показати записи");
                Console.WriteLine("3 - Додати категорію");
                Console.WriteLine("4 - Показати категорії");
                Console.WriteLine("5 - Додати користувача");
                Console.WriteLine("6 - Показати користувачів");
                Console.WriteLine("7 - Зберегти у файл");
                Console.WriteLine("8 - Завантажити з файлу");
                Console.WriteLine("0 - Вихід");
                Console.Write("Ваш вибір: ");

                string choice = Console.ReadLine()?.Trim() ?? "";

                switch (choice)
                {
                    case "1":
                        AddRecordDemo();
                        break;
                    case "2":
                        ShowRecords();
                        break;
                    case "3":
                        AddCategoryDemo();
                        break;
                    case "4":
                        ShowCategories();
                        break;
                    case "5":
                        AddUserDemo();
                        break;
                    case "6":
                        ShowUsers();
                        break;
                    case "7":
                        SaveAllData();
                        break;
                    case "8":
                        LoadAllData();
                        break;
                    case "0":
                        if (hasUnsavedChanges)
                        {
                            Console.Write("Є незбережені зміни. Зберегти перед виходом? (т/н): ");
                            string answer = (Console.ReadLine() ?? "").Trim().ToLowerInvariant();
                            if (answer == "т" || answer == "так" || answer == "y" || answer == "yes")
                            {
                                SaveAllData();
                            }
                        }
                        return;
                    default:
                        Console.WriteLine("Невірний пункт меню.");
                        break;
                }
            }
        }

        static void AddRecordDemo()
        {
            if (count == Capacity)
            {
                Console.WriteLine("Досягнуто максимум записів.");
                return;
            }

            Console.Write("ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Некоректний ID.");
                return;
            }

            Console.Write("Клієнт: ");
            string client = (Console.ReadLine() ?? "").Replace(";", "").Trim();

            Console.Write("Пристрій: ");
            string device = (Console.ReadLine() ?? "").Replace(";", "").Trim();

            Console.Write("Дата прийняття (дд.мм.рррр): ");
            if (!DateTime.TryParseExact(Console.ReadLine()?.Trim(), "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
            {
                Console.WriteLine("Некоректний формат дати.");
                return;
            }

            Console.Write("Вартість: ");
            string costRaw = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
            if (!double.TryParse(costRaw, NumberStyles.Float, CultureInfo.InvariantCulture, out double cost))
            {
                Console.WriteLine("Некоректна вартість.");
                return;
            }

            Console.Write("ID категорії/статусу: ");
            if (!int.TryParse(Console.ReadLine(), out int statusId) || !CategoryExists(statusId))
            {
                Console.WriteLine("Некоректний або відсутній ID категорії.");
                return;
            }

            ids[count] = id;
            clients[count] = client;
            devices[count] = device;
            accepted[count] = date;
            costs[count] = cost;
            statusIds[count] = statusId;
            count++;
            hasUnsavedChanges = true;
        }

        static bool CategoryExists(int catId)
        {
            for (int i = 0; i < catCount; i++)
            {
                if (catIds[i] == catId)
                {
                    return true;
                }
            }
            return false;
        }

        static void ShowRecords()
        {
            if (count == 0)
            {
                Console.WriteLine("Записів немає.");
                return;
            }

            for (int i = 0; i < count; i++)
            {
                Console.WriteLine($"{ids[i]} | {clients[i]} | {devices[i]} | {accepted[i]:dd.MM.yyyy} | {costs[i].ToString(CultureInfo.InvariantCulture)} | {statusIds[i]}");
            }
        }

        static void AddCategoryDemo()
        {
            if (catCount == CatCapacity)
            {
                Console.WriteLine("Досягнуто максимум категорій.");
                return;
            }

            Console.Write("ID категорії: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Некоректний ID.");
                return;
            }

            Console.Write("Назва категорії: ");
            string name = (Console.ReadLine() ?? "").Replace(";", "").Trim();

            catIds[catCount] = id;
            catNames[catCount] = name;
            catCount++;
            hasUnsavedChanges = true;
        }

        static void ShowCategories()
        {
            if (catCount == 0)
            {
                Console.WriteLine("Категорій немає.");
                return;
            }

            for (int i = 0; i < catCount; i++)
            {
                Console.WriteLine($"{catIds[i]} | {catNames[i]}");
            }
        }

        static void AddUserDemo()
        {
            if (userCount == UserCapacity)
            {
                Console.WriteLine("Досягнуто максимум користувачів.");
                return;
            }

            Console.Write("Логін: ");
            string login = (Console.ReadLine() ?? "").Replace(";", "").Trim();

            Console.Write("Пароль: ");
            string password = (Console.ReadLine() ?? "").Replace(";", "").Trim();

            Console.Write("Роль: ");
            string role = (Console.ReadLine() ?? "").Replace(";", "").Trim();

            logins[userCount] = login;
            passwords[userCount] = password;
            roles[userCount] = role;
            userCount++;
            hasUnsavedChanges = true;
        }

        static void ShowUsers()
        {
            if (userCount == 0)
            {
                Console.WriteLine("Користувачів немає.");
                return;
            }

            for (int i = 0; i < userCount; i++)
            {
                Console.WriteLine($"{logins[i]} | {roles[i]}");
            }
        }

        static void SaveAllData()
        {
            bool okRecords = SaveRecords();
            bool okCategories = SaveCategories();
            bool okUsers = SaveUsers();

            if (okRecords && okCategories && okUsers)
            {
                hasUnsavedChanges = false;
            }
        }

        static void LoadAllData()
        {
            LoadCategories();
            LoadUsers();
            LoadRecords();
            hasUnsavedChanges = false;
        }

        static bool SaveRecords()
        {
            string path = PathTo("records.txt");
            string[] lines = new string[count];

            for (int i = 0; i < count; i++)
            {
                lines[i] = ids[i] + ";"
                    + clients[i] + ";"
                    + devices[i] + ";"
                    + accepted[i].ToString("dd.MM.yyyy") + ";"
                    + costs[i].ToString(CultureInfo.InvariantCulture) + ";"
                    + statusIds[i];
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено записів: {count}.");
                return true;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти записи: {e.Message}");
                return false;
            }
        }

        static void LoadRecords()
        {
            string path = PathTo("records.txt");
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл записів не знайдено, починаємо з порожнього сховища.");
                count = 0;
                return;
            }

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            count = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0)
                {
                    continue;
                }

                if (count == Capacity)
                {
                    break;
                }

                string[] parts = lines[i].Split(';');
                if (parts.Length != 6)
                {
                    continue;
                }

                if (!int.TryParse(parts[0], out int id))
                {
                    continue;
                }

                if (!DateTime.TryParseExact(parts[3], "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                {
                    continue;
                }

                if (!double.TryParse(parts[4], NumberStyles.Float, CultureInfo.InvariantCulture, out double cost))
                {
                    continue;
                }

                if (!int.TryParse(parts[5], out int statusId))
                {
                    continue;
                }

                ids[count] = id;
                clients[count] = parts[1];
                devices[count] = parts[2];
                accepted[count] = date;
                costs[count] = cost;
                statusIds[count] = statusId;
                count++;
            }
        }

        static bool SaveCategories()
        {
            string path = PathTo("categories.txt");
            string[] lines = new string[catCount];

            for (int i = 0; i < catCount; i++)
            {
                lines[i] = catIds[i] + ";" + catNames[i];
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено категорій: {catCount}.");
                return true;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти категорії: {e.Message}");
                return false;
            }
        }

        static void LoadCategories()
        {
            string path = PathTo("categories.txt");
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл довідника не знайдено, починаємо з порожнього сховища.");
                catCount = 0;
                return;
            }

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            catCount = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0)
                {
                    continue;
                }

                if (catCount == CatCapacity)
                {
                    break;
                }

                string[] parts = lines[i].Split(';');
                if (parts.Length != 2)
                {
                    continue;
                }

                if (!int.TryParse(parts[0], out int id))
                {
                    continue;
                }

                catIds[catCount] = id;
                catNames[catCount] = parts[1];
                catCount++;
            }
        }

        static bool SaveUsers()
        {
            string path = PathTo("users.txt");
            string[] lines = new string[userCount];

            for (int i = 0; i < userCount; i++)
            {
                lines[i] = logins[i] + ";" + passwords[i] + ";" + roles[i];
            }

            try
            {
                File.WriteAllLines(path, lines, Encoding.UTF8);
                Console.WriteLine($"Збережено користувачів: {userCount}.");
                return true;
            }
            catch (IOException e)
            {
                Console.WriteLine($"Не вдалося зберегти користувачів: {e.Message}");
                return false;
            }
        }

        static void LoadUsers()
        {
            string path = PathTo("users.txt");
            if (!File.Exists(path))
            {
                Console.WriteLine("Файл користувачів не знайдено, починаємо з порожнього сховища.");
                userCount = 0;
                return;
            }

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            userCount = 0;

            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].Trim().Length == 0)
                {
                    continue;
                }

                if (userCount == UserCapacity)
                {
                    break;
                }

                string[] parts = lines[i].Split(';');
                if (parts.Length != 3)
                {
                    continue;
                }

                logins[userCount] = parts[0];
                passwords[userCount] = parts[1];
                roles[userCount] = parts[2];
                userCount++;
            }
        }
    }
}





