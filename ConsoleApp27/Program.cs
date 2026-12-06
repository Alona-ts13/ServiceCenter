using System;
using System.Text;

namespace Lab14App
{
    internal static class Program
    {
        private const int UserCapacity = 50;
        private const int ItemCapacity = 100;

        private static int[] userIds = new int[UserCapacity];
        private static string[] logins = new string[UserCapacity];
        private static int[] passwordHashes = new int[UserCapacity];
        private static string[] fullNames = new string[UserCapacity];
        private static string[] roles = new string[UserCapacity];
        private static bool[] userActive = new bool[UserCapacity];
        private static int userCount = 0;
        private static int nextUserId = 1;

        private static int[] itemIds = new int[ItemCapacity];
        private static string[] itemTitles = new string[ItemCapacity];
        private static string[] itemCategories = new string[ItemCapacity];
        private static int[] itemQuantities = new int[ItemCapacity];
        private static double[] itemPrices = new double[ItemCapacity];
        private static string[] itemDates = new string[ItemCapacity];
        private static int itemCount = 0;
        private static int nextItemId = 1;

        private static int currentUserIndex = -1;

        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            EnsureDefaultAdmin();
            SeedItems();

            while (true)
            {
                if (currentUserIndex < 0)
                {
                    if (!AuthMenu())
                    {
                        break;
                    }
                }
                else
                {
                    AppMenu();
                }
            }
        }

        private static void EnsureDefaultAdmin()
        {
            if (userCount > 0)
            {
                return;
            }

            userIds[userCount] = nextUserId++;
            logins[userCount] = "admin";
            passwordHashes[userCount] = PasswordHash("admin123");
            fullNames[userCount] = "Адміністратор Системи";
            roles[userCount] = "адміністратор";
            userActive[userCount] = true;
            userCount++;
        }

        private static void SeedItems()
        {
            itemIds[itemCount] = nextItemId++;
            itemTitles[itemCount] = "Зошит у клітинку";
            itemCategories[itemCount] = "Канцтовари";
            itemQuantities[itemCount] = 15;
            itemPrices[itemCount] = 45.0;
            itemDates[itemCount] = DateTime.Now.ToString("yyyy-MM-dd");
            itemCount++;

            itemIds[itemCount] = nextItemId++;
            itemTitles[itemCount] = "Олівець простий";
            itemCategories[itemCount] = "Канцтовари";
            itemQuantities[itemCount] = 30;
            itemPrices[itemCount] = 18.5;
            itemDates[itemCount] = DateTime.Now.ToString("yyyy-MM-dd");
            itemCount++;

            itemIds[itemCount] = nextItemId++;
            itemTitles[itemCount] = "Миша бездротова";
            itemCategories[itemCount] = "Техніка";
            itemQuantities[itemCount] = 8;
            itemPrices[itemCount] = 650.0;
            itemDates[itemCount] = DateTime.Now.ToString("yyyy-MM-dd");
            itemCount++;
        }

        private static bool AuthMenu()
        {
            while (currentUserIndex < 0)
            {
                Console.WriteLine();
                Console.WriteLine("=== ВХІД У ПРОГРАМУ ===");
                Console.WriteLine("1. Увійти");
                Console.WriteLine("2. Зареєструватися");
                Console.WriteLine("0. Вихід");

                string choice = ReadText("Оберіть дію: ", 1, 5);
                if (choice == "1")
                {
                    currentUserIndex = Login();
                }
                else if (choice == "2")
                {
                    Register();
                }
                else if (choice == "0")
                {
                    return false;
                }
                else
                {
                    Console.WriteLine("Невідомий пункт.");
                }
            }

            return true;
        }

        private static bool Register()
        {
            if (userCount == UserCapacity)
            {
                Console.WriteLine("Більше користувачів додати не можна.");
                return false;
            }

            string login = ReadText("Логін: ", 3, 20);
            for (int i = 0; i < userCount; i++)
            {
                if (logins[i].ToLower() == login.ToLower())
                {
                    Console.WriteLine("Такий логін уже зайнятий.");
                    return false;
                }
            }

            string password = ReadPassword("Пароль: ");
            if (password.Length < 4)
            {
                Console.WriteLine("Пароль закороткий.");
                return false;
            }

            string fullName = ReadText("Прізвище та ім'я: ", 2, 40);

            userIds[userCount] = nextUserId;
            logins[userCount] = login;
            passwordHashes[userCount] = PasswordHash(password);
            fullNames[userCount] = fullName;
            roles[userCount] = "користувач";
            userActive[userCount] = true;
            userCount++;
            nextUserId++;

            Console.WriteLine($"Користувача {login} створено.");
            return true;
        }

        private static int Login()
        {
            string login = ReadText("Логін: ", 1, 20);
            string password = ReadPassword("Пароль: ");
            int hash = PasswordHash(password);

            for (int i = 0; i < userCount; i++)
            {
                if (logins[i].ToLower() == login.ToLower() &&
                    passwordHashes[i] == hash &&
                    userActive[i])
                {
                    Console.WriteLine($"Вхід виконано. Роль: {roles[i]}.");
                    return i;
                }
            }

            Console.WriteLine("Неправильний логін або пароль.");
            return -1;
        }

        private static int PasswordHash(string password)
        {
            int hash = 7;
            for (int i = 0; i < password.Length; i++)
            {
                hash = hash * 31 + (int)password[i];
            }
            return hash;
        }

        private static string ReadPassword(string prompt)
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

                if (!char.IsControl(key.KeyChar))
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
            }
        }

        private static bool CheckAccess(bool adminOnly)
        {
            if (currentUserIndex < 0 || currentUserIndex >= userCount || !userActive[currentUserIndex])
            {
                Console.WriteLine("Дія недоступна: виконайте вхід.");
                return false;
            }

            if (adminOnly && roles[currentUserIndex] != "адміністратор")
            {
                Console.WriteLine("Відмовлено: дія доступна лише адміністратору.");
                return false;
            }

            return true;
        }

        private static void AppMenu()
        {
            if (!CheckAccess(false))
            {
                currentUserIndex = -1;
                return;
            }

            bool isAdmin = roles[currentUserIndex] == "адміністратор";
            Console.WriteLine();
            Console.WriteLine($"=== МЕНЮ ({fullNames[currentUserIndex]} | {roles[currentUserIndex]}) ===");
            Console.WriteLine("1. Перегляд");
            Console.WriteLine("2. Пошук");
            Console.WriteLine("3. Зведена таблиця");
            Console.WriteLine("4. Змінити пароль");

            if (isAdmin)
            {
                Console.WriteLine("5. Додавання");
                Console.WriteLine("6. Зміна");
                Console.WriteLine("7. Видалення");
                Console.WriteLine("8. Довідник користувачів");
                Console.WriteLine("9. Дослід кодів (ASCII / Unicode / UTF-8)");
            }

            Console.WriteLine("0. Вийти з акаунта");

            string choice = ReadText("Оберіть пункт: ", 1, 5);
            if (choice == "1")
            {
                ViewItems();
            }
            else if (choice == "2")
            {
                SearchItems();
            }
            else if (choice == "3")
            {
                SummaryTable();
            }
            else if (choice == "4")
            {
                ChangePassword();
            }
            else if (choice == "5")
            {
                AddItem();
            }
            else if (choice == "6")
            {
                EditItem();
            }
            else if (choice == "7")
            {
                DeleteItem();
            }
            else if (choice == "8")
            {
                UsersDirectory();
            }
            else if (choice == "9")
            {
                EncodingResearch();
            }
            else if (choice == "0")
            {
                currentUserIndex = -1;
            }
            else
            {
                Console.WriteLine("Невідомий пункт.");
            }
        }

        private static void ChangePassword()
        {
            if (!CheckAccess(false))
            {
                return;
            }

            string current = ReadPassword("Поточний пароль: ");
            if (PasswordHash(current) != passwordHashes[currentUserIndex])
            {
                Console.WriteLine("Неправильний поточний пароль.");
                return;
            }

            string next1 = ReadPassword("Новий пароль: ");
            if (next1.Length < 4)
            {
                Console.WriteLine("Пароль закороткий.");
                return;
            }

            string next2 = ReadPassword("Новий пароль ще раз: ");
            if (next1 != next2)
            {
                Console.WriteLine("Нові паролі не збігаються.");
                return;
            }

            passwordHashes[currentUserIndex] = PasswordHash(next1);
            Console.WriteLine("Пароль змінено.");
        }

        private static void EncodingResearch()
        {
            if (!CheckAccess(true))
            {
                return;
            }

            string text = ReadText("Введіть рядок: ", 1, 200);
            int totalBytes = Encoding.UTF8.GetByteCount(text);

            Console.WriteLine();
            Console.WriteLine($"{"Символ",-8} | {"Код",8} | {"Байтів UTF-8",12}");
            Console.WriteLine(new string('-', 36));

            for (int i = 0; i < text.Length; i++)
            {
                char ch = text[i];
                int code = (int)ch;
                int bytes = Encoding.UTF8.GetByteCount(ch.ToString());
                Console.WriteLine($"{ch,-8} | {code,8} | {bytes,12}");
            }

            Console.WriteLine(new string('-', 36));
            Console.WriteLine($"Символів (Length): {text.Length}");
            Console.WriteLine($"Байтів (UTF-8):    {totalBytes}");
        }

        private static void ViewItems()
        {
            if (!CheckAccess(false))
            {
                return;
            }

            if (itemCount == 0)
            {
                Console.WriteLine("Записів немає.");
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"{"ID",-4} | {"Назва",-22} | {"Категорія",-14} | {"К-сть",6} | {"Ціна",9} | {"Дата",10}");
            Console.WriteLine(new string('-', 80));

            for (int i = 0; i < itemCount; i++)
            {
                Console.WriteLine($"{itemIds[i],-4} | {Fit(itemTitles[i], 22),-22} | {Fit(itemCategories[i], 14),-14} | {itemQuantities[i],6} | {itemPrices[i],9:F2} | {itemDates[i],10}");
            }
        }

        private static void SearchItems()
        {
            if (!CheckAccess(false))
            {
                return;
            }

            string query = NormalizeSpaces(ReadText("Пошук: ", 1, 50)).ToLower();
            int found = 0;

            for (int i = 0; i < itemCount; i++)
            {
                if (itemTitles[i].ToLower().Contains(query) || itemCategories[i].ToLower().Contains(query))
                {
                    Console.WriteLine($"{itemIds[i]} | {itemTitles[i]} | {itemCategories[i]} | {itemQuantities[i]} | {itemPrices[i]:F2}");
                    found++;
                }
            }

            if (found == 0)
            {
                Console.WriteLine("Збігів не знайдено.");
            }
        }

        private static void SummaryTable()
        {
            if (!CheckAccess(false))
            {
                return;
            }

            string[] cats = new string[ItemCapacity];
            int[] counts = new int[ItemCapacity];
            int[] units = new int[ItemCapacity];
            double[] sums = new double[ItemCapacity];
            int catCount = 0;

            for (int i = 0; i < itemCount; i++)
            {
                int idx = -1;
                for (int j = 0; j < catCount; j++)
                {
                    if (cats[j].ToLower() == itemCategories[i].ToLower())
                    {
                        idx = j;
                        break;
                    }
                }

                if (idx < 0)
                {
                    idx = catCount++;
                    cats[idx] = itemCategories[i];
                }

                counts[idx]++;
                units[idx] += itemQuantities[i];
                sums[idx] += itemQuantities[i] * itemPrices[i];
            }

            Console.WriteLine();
            Console.WriteLine($"{"Категорія",-16} | {"Записів",7} | {"К-сть",7} | {"Сума",11}");
            Console.WriteLine(new string('-', 52));

            int totalUnits = 0;
            double totalSum = 0;
            for (int i = 0; i < catCount; i++)
            {
                Console.WriteLine($"{Fit(cats[i], 16),-16} | {counts[i],7} | {units[i],7} | {sums[i],11:F2}");
                totalUnits += units[i];
                totalSum += sums[i];
            }

            Console.WriteLine(new string('-', 52));
            Console.WriteLine($"{"Разом",-16} | {itemCount,7} | {totalUnits,7} | {totalSum,11:F2}");
        }

        private static void AddItem()
        {
            if (!CheckAccess(true))
            {
                return;
            }

            if (itemCount == ItemCapacity)
            {
                Console.WriteLine("Сховище заповнене.");
                return;
            }

            itemIds[itemCount] = nextItemId++;
            itemTitles[itemCount] = NormalizeSpaces(ReadText("Назва: ", 2, 50));
            itemCategories[itemCount] = NormalizeSpaces(ReadText("Категорія: ", 2, 25));
            itemQuantities[itemCount] = ReadInt("Кількість: ", 0, 100000);
            itemPrices[itemCount] = ReadDouble("Ціна: ", 0.0, 10000000.0);
            itemDates[itemCount] = DateTime.Now.ToString("yyyy-MM-dd");
            itemCount++;

            Console.WriteLine("Запис додано.");
        }

        private static void EditItem()
        {
            if (!CheckAccess(true))
            {
                return;
            }

            int id = ReadInt("ID запису: ", 1, 1000000);
            int idx = FindItemIndex(id);
            if (idx < 0)
            {
                Console.WriteLine("Запис не знайдено.");
                return;
            }

            itemTitles[idx] = NormalizeSpaces(ReadText("Нова назва: ", 2, 50));
            itemCategories[idx] = NormalizeSpaces(ReadText("Нова категорія: ", 2, 25));
            itemQuantities[idx] = ReadInt("Нова кількість: ", 0, 100000);
            itemPrices[idx] = ReadDouble("Нова ціна: ", 0.0, 10000000.0);
            Console.WriteLine("Запис змінено.");
        }

        private static void DeleteItem()
        {
            if (!CheckAccess(true))
            {
                return;
            }

            int id = ReadInt("ID запису: ", 1, 1000000);
            int idx = FindItemIndex(id);
            if (idx < 0)
            {
                Console.WriteLine("Запис не знайдено.");
                return;
            }

            for (int i = idx; i < itemCount - 1; i++)
            {
                itemIds[i] = itemIds[i + 1];
                itemTitles[i] = itemTitles[i + 1];
                itemCategories[i] = itemCategories[i + 1];
                itemQuantities[i] = itemQuantities[i + 1];
                itemPrices[i] = itemPrices[i + 1];
                itemDates[i] = itemDates[i + 1];
            }

            itemCount--;
            Console.WriteLine("Запис видалено.");
        }

        private static void UsersDirectory()
        {
            if (!CheckAccess(true))
            {
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"{"ID",-4} | {"Логін",-14} | {"ПІБ",-22} | {"Роль",-14} | {"Активний",-8}");
            Console.WriteLine(new string('-', 76));

            for (int i = 0; i < userCount; i++)
            {
                string activeLabel = userActive[i] ? "так" : "ні";
                Console.WriteLine($"{userIds[i],-4} | {Fit(logins[i], 14),-14} | {Fit(fullNames[i], 22),-22} | {Fit(roles[i], 14),-14} | {activeLabel,-8}");
            }
        }

        private static int FindItemIndex(int id)
        {
            for (int i = 0; i < itemCount; i++)
            {
                if (itemIds[i] == id)
                {
                    return i;
                }
            }
            return -1;
        }

        private static string NormalizeSpaces(string text)
        {
            string trimmed = text.Trim();
            string result = "";
            bool prevSpace = false;

            for (int i = 0; i < trimmed.Length; i++)
            {
                char c = trimmed[i];
                if (char.IsWhiteSpace(c))
                {
                    if (!prevSpace)
                    {
                        result += ' ';
                        prevSpace = true;
                    }
                }
                else
                {
                    result += c;
                    prevSpace = false;
                }
            }

            return result;
        }

        private static string Fit(string text, int width)
        {
            if (text.Length <= width)
            {
                return text;
            }
            if (width <= 3)
            {
                return text.Substring(0, width);
            }
            return text.Substring(0, width - 3) + "...";
        }

        private static string ReadText(string prompt, int minLen, int maxLen)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = NormalizeSpaces(Console.ReadLine() ?? "");
                if (value.Length >= minLen && value.Length <= maxLen)
                {
                    return value;
                }
                Console.WriteLine($"Введіть від {minLen} до {maxLen} символів.");
            }
        }

        private static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string raw = (Console.ReadLine() ?? "").Trim();
                if (int.TryParse(raw, out int value) && value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Введіть ціле число від {min} до {max}.");
            }
        }

        private static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string raw = (Console.ReadLine() ?? "").Trim().Replace(',', '.');
                if (double.TryParse(raw, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double value) &&
                    value >= min && value <= max)
                {
                    return value;
                }
                Console.WriteLine($"Введіть число від {min:F2} до {max:F2}.");
            }
        }
    }
}






