using System;
using System.Text;

class Program
{
    const int MaxOrders = 100;
    static int[] orderIds = new int[MaxOrders];
    static string[] deviceNames = new string[MaxOrders];
    static int[] categoryIds = new int[MaxOrders];
    static int[] orderMonths = new int[MaxOrders];
    static double[] workHours = new double[MaxOrders];
    static double[] hourlyRates = new double[MaxOrders];
    static double[] partsCosts = new double[MaxOrders];
    static bool[] isCompleted = new bool[MaxOrders];
    static int orderCount = 0;
    static int nextOrderId = 1;

    const int CatCapacity = 20;
    static int[] catIds = new int[CatCapacity];
    static string[] catNames = new string[CatCapacity];
    static bool[] catActive = new bool[CatCapacity];
    static int catCount = 0;
    static int nextCatId = 1;

    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        SeedCategories();

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("1. Додати замовлення");
            Console.WriteLine("2. Переглянути всі замовлення");
            Console.WriteLine("3. Пошук замовлення за ID");
            Console.WriteLine("4. Змінити замовлення за ID");
            Console.WriteLine("5. Видалити замовлення за ID");
            Console.WriteLine("6. Зведена таблиця");
            Console.WriteLine("7. Довідник категорій");
            Console.WriteLine("0. Вихід");
            Console.Write("Оберіть пункт: ");

            string choice = Console.ReadLine()?.Trim() ?? "";
            Console.WriteLine();

            if (choice == "1")
            {
                AddOrder();
            }
            else if (choice == "2")
            {
                ShowAllOrders();
            }
            else if (choice == "3")
            {
                SearchOrderById();
            }
            else if (choice == "4")
            {
                UpdateOrderById();
            }
            else if (choice == "5")
            {
                DeleteOrderById();
            }
            else if (choice == "6")
            {
                ShowSummaryMenu();
            }
            else if (choice == "7")
            {
                ManageCategories();
            }
            else if (choice == "0")
            {
                break;
            }
            else
            {
                Console.WriteLine("Невірний пункт меню.");
            }
        }
    }

    static void SeedCategories()
    {
        TryAddCategoryInternal("Діагностика");
        TryAddCategoryInternal("Ремонт екрана");
        TryAddCategoryInternal("Заміна батареї");
        TryAddCategoryInternal("Чищення та термопаста");
    }

    static bool TryAddCategoryInternal(string name)
    {
        if (catCount == CatCapacity)
        {
            return false;
        }

        string trimmed = name.Trim();
        if (trimmed.Length == 0)
        {
            return false;
        }

        for (int i = 0; i < catCount; i++)
        {
            if (catNames[i].ToLower() == trimmed.ToLower())
            {
                return false;
            }
        }

        catIds[catCount] = nextCatId;
        catNames[catCount] = trimmed;
        catActive[catCount] = true;
        catCount++;
        nextCatId++;
        return true;
    }

    static void ManageCategories()
    {
        while (true)
        {
            Console.WriteLine("--- Довідник категорій ---");
            Console.WriteLine("1. Переглянути всі позиції");
            Console.WriteLine("2. Додати позицію");
            Console.WriteLine("3. Вимкнути позицію");
            Console.WriteLine("0. Назад");
            Console.Write("Оберіть дію: ");

            string cmd = Console.ReadLine()?.Trim() ?? "";
            Console.WriteLine();

            if (cmd == "1")
            {
                ShowCategories();
            }
            else if (cmd == "2")
            {
                AddCategory();
            }
            else if (cmd == "3")
            {
                DeactivateCategory();
            }
            else if (cmd == "0")
            {
                break;
            }
            else
            {
                Console.WriteLine("Невірна дія.");
            }
        }
    }

    static void ShowCategories()
    {
        if (catCount == 0)
        {
            Console.WriteLine("Довідник порожній.");
            return;
        }

        Console.WriteLine($"{"Код",-5} {"Назва",-26} {"Стан",-12}");
        for (int i = 0; i < catCount; i++)
        {
            string state = catActive[i] ? "Активна" : "Вимкнена";
            Console.WriteLine($"{catIds[i],-5} {Truncate(catNames[i], 26),-26} {state,-12}");
        }
    }

    static void AddCategory()
    {
        if (catCount == CatCapacity)
        {
            Console.WriteLine("Довідник заповнений.");
            return;
        }

        string name = ReadNonEmptyText("Назва категорії: ");
        for (int i = 0; i < catCount; i++)
        {
            if (catNames[i].ToLower() == name.ToLower())
            {
                Console.WriteLine("Категорія з такою назвою вже існує.");
                return;
            }
        }

        catIds[catCount] = nextCatId;
        catNames[catCount] = name;
        catActive[catCount] = true;
        catCount++;
        nextCatId++;
        Console.WriteLine("Категорію додано.");
    }

    static void DeactivateCategory()
    {
        if (catCount == 0)
        {
            Console.WriteLine("Довідник порожній.");
            return;
        }

        ShowCategories();
        int id = ReadInt("Введіть код категорії для вимкнення: ");
        int idx = CategoryIndex(id);

        if (idx < 0)
        {
            Console.WriteLine("Категорію з таким кодом не знайдено.");
            return;
        }

        if (!catActive[idx])
        {
            Console.WriteLine("Ця категорія вже вимкнена.");
            return;
        }

        catActive[idx] = false;
        Console.WriteLine("Категорію вимкнено. У наявних записах назва збережеться.");
    }

    static int CategoryIndex(int id)
    {
        for (int i = 0; i < catCount; i++)
        {
            if (catIds[i] == id)
            {
                return i;
            }
        }
        return -1;
    }

    static string CategoryName(int id)
    {
        for (int i = 0; i < catCount; i++)
        {
            if (catIds[i] == id)
            {
                return catNames[i];
            }
        }
        return "(невідома)";
    }

    static int SelectActiveCategoryId()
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
            Console.WriteLine("Немає активних категорій у довіднику.");
            return -1;
        }

        Console.WriteLine("Активні категорії:");
        for (int i = 0; i < catCount; i++)
        {
            if (catActive[i])
            {
                Console.WriteLine($"  {catIds[i]}. {catNames[i]}");
            }
        }

        while (true)
        {
            int id = ReadInt("Оберіть код категорії: ");
            int idx = CategoryIndex(id);
            if (idx >= 0 && catActive[idx])
            {
                return id;
            }
            Console.WriteLine("Невірний або вимкнений код категорії. Спробуйте ще раз.");
        }
    }

    static int FindOrderIndexById(int id)
    {
        for (int i = 0; i < orderCount; i++)
        {
            if (orderIds[i] == id)
            {
                return i;
            }
        }
        return -1;
    }

    static double CalculateOrderCost(int index)
    {
        return workHours[index] * hourlyRates[index] + partsCosts[index];
    }

    static void AddOrder()
    {
        if (orderCount == MaxOrders)
        {
            Console.WriteLine("Сховище замовлень заповнене.");
            return;
        }

        int catId = SelectActiveCategoryId();
        if (catId < 0)
        {
            return;
        }

        string device = ReadNonEmptyText("Модель пристрою: ");
        int month = ReadMonth("Місяць (1..12): ");
        double hours = ReadNonNegativeDouble("Витрачені години: ");
        double rate = ReadNonNegativeDouble("Погодинна ставка: ");
        double parts = ReadNonNegativeDouble("Вартість запчастин: ");
        bool completed = ReadBool("Виконано (так/ні): ");

        orderIds[orderCount] = nextOrderId;
        deviceNames[orderCount] = device;
        categoryIds[orderCount] = catId;
        orderMonths[orderCount] = month;
        workHours[orderCount] = hours;
        hourlyRates[orderCount] = rate;
        partsCosts[orderCount] = parts;
        isCompleted[orderCount] = completed;

        orderCount++;
        nextOrderId++;
        Console.WriteLine("Замовлення додано.");
    }

    static void ShowAllOrders()
    {
        if (orderCount == 0)
        {
            Console.WriteLine("Записів немає.");
            return;
        }

        Console.WriteLine($"{"ID",-4} {"Пристрій",-20} {"Категорія",-22} {"Міс",-3} {"Сума",10} {"Статус",-10}");
        for (int i = 0; i < orderCount; i++)
        {
            PrintOrderRow(i);
        }
    }

    static void PrintOrderRow(int i)
    {
        string catTitle = CategoryName(categoryIds[i]);
        double total = CalculateOrderCost(i);
        string status = isCompleted[i] ? "Готово" : "В роботі";
        Console.WriteLine($"{orderIds[i],-4} {Truncate(deviceNames[i], 20),-20} {Truncate(catTitle, 22),-22} {orderMonths[i],3} {total,10:F2} {status,-10}");
    }

    static void SearchOrderById()
    {
        if (orderCount == 0)
        {
            Console.WriteLine("Записів немає.");
            return;
        }

        int id = ReadInt("Введіть ID замовлення для пошуку: ");
        int idx = FindOrderIndexById(id);

        if (idx < 0)
        {
            Console.WriteLine("Замовлення з таким ID не знайдено.");
            return;
        }

        Console.WriteLine($"{"ID",-4} {"Пристрій",-20} {"Категорія",-22} {"Міс",-3} {"Сума",10} {"Статус",-10}");
        PrintOrderRow(idx);
    }

    static void UpdateOrderById()
    {
        if (orderCount == 0)
        {
            Console.WriteLine("Записів немає.");
            return;
        }

        int id = ReadInt("Введіть ID замовлення для зміни: ");
        int idx = FindOrderIndexById(id);

        if (idx < 0)
        {
            Console.WriteLine("Замовлення з таким ID не знайдено.");
            return;
        }

        Console.WriteLine("Поточні дані:");
        PrintOrderRow(idx);
        Console.WriteLine();

        int newCatId = SelectActiveCategoryId();
        if (newCatId < 0)
        {
            return;
        }

        deviceNames[idx] = ReadNonEmptyText("Нова модель пристрою: ");
        categoryIds[idx] = newCatId;
        orderMonths[idx] = ReadMonth("Новий місяць (1..12): ");
        workHours[idx] = ReadNonNegativeDouble("Нові витрачені години: ");
        hourlyRates[idx] = ReadNonNegativeDouble("Нова погодинна ставка: ");
        partsCosts[idx] = ReadNonNegativeDouble("Нова вартість запчастин: ");
        isCompleted[idx] = ReadBool("Виконано (так/ні): ");

        Console.WriteLine("Запис оновлено.");
    }

    static void DeleteOrderById()
    {
        if (orderCount == 0)
        {
            Console.WriteLine("Записів немає.");
            return;
        }

        int id = ReadInt("Введіть ID замовлення для видалення: ");
        int idx = FindOrderIndexById(id);

        if (idx < 0)
        {
            Console.WriteLine("Замовлення з таким ID не знайдено.");
            return;
        }

        for (int i = idx; i < orderCount - 1; i++)
        {
            orderIds[i] = orderIds[i + 1];
            deviceNames[i] = deviceNames[i + 1];
            categoryIds[i] = categoryIds[i + 1];
            orderMonths[i] = orderMonths[i + 1];
            workHours[i] = workHours[i + 1];
            hourlyRates[i] = hourlyRates[i + 1];
            partsCosts[i] = partsCosts[i + 1];
            isCompleted[i] = isCompleted[i + 1];
        }

        orderCount--;
        Console.WriteLine("Замовлення видалено.");
    }

    static void ShowSummaryMenu()
    {
        if (catCount == 0)
        {
            Console.WriteLine("Довідник категорій порожній.");
            return;
        }

        Console.WriteLine("Оберіть режим зведеної таблиці:");
        Console.WriteLine("1 — Кількість замовлень");
        Console.WriteLine("2 — Сума вартості замовлень");
        Console.Write("Режим: ");
        string mode = Console.ReadLine()?.Trim() ?? "";
        Console.WriteLine();

        bool sumByAmount = mode == "2";
        double[,] grid = BuildGrid(sumByAmount);
        PrintGrid(grid, sumByAmount);
    }

    static double[,] BuildGrid(bool sumByAmount)
    {
        double[,] grid = new double[catCount, 12];

        for (int k = 0; k < orderCount; k++)
        {
            int row = CategoryIndex(categoryIds[k]);
            int col = orderMonths[k] - 1;

            if (row >= 0 && col >= 0 && col < 12)
            {
                if (sumByAmount)
                {
                    grid[row, col] += CalculateOrderCost(k);
                }
                else
                {
                    grid[row, col] += 1;
                }
            }
        }

        return grid;
    }

    static void PrintGrid(double[,] grid, bool sumByAmount)
    {
        int rows = grid.GetLength(0);
        int cols = grid.GetLength(1);

        Console.WriteLine(sumByAmount
            ? "Зведена таблиця: сума вартості замовлень за категоріями та місяцями"
            : "Зведена таблиця: кількість замовлень за категоріями та місяцями");
        Console.WriteLine();

        Console.Write($"{"Категорія",-22}");
        for (int j = 1; j <= cols; j++)
        {
            Console.Write($"{j + "м",7}");
        }
        Console.WriteLine($"{"Разом",10}");

        double[] colTotals = new double[cols];
        double rowTotalsSum = 0;

        for (int i = 0; i < rows; i++)
        {
            double rowTotal = 0;
            Console.Write($"{Truncate(catNames[i], 22),-22}");

            for (int j = 0; j < cols; j++)
            {
                double cell = grid[i, j];
                rowTotal += cell;
                colTotals[j] += cell;

                if (sumByAmount)
                {
                    Console.Write($"{cell,7:F0}");
                }
                else
                {
                    Console.Write($"{(int)cell,7}");
                }
            }

            rowTotalsSum += rowTotal;
            if (sumByAmount)
            {
                Console.WriteLine($"{rowTotal,10:F2}");
            }
            else
            {
                Console.WriteLine($"{(int)rowTotal,10}");
            }
        }

        double colTotalsSum = 0;
        Console.Write($"{"Разом",-22}");
        for (int j = 0; j < cols; j++)
        {
            colTotalsSum += colTotals[j];
            if (sumByAmount)
            {
                Console.Write($"{colTotals[j],7:F0}");
            }
            else
            {
                Console.Write($"{(int)colTotals[j],7}");
            }
        }

        if (sumByAmount)
        {
            Console.WriteLine($"{rowTotalsSum,10:F2}");
            Console.WriteLine();
            Console.WriteLine($"Перевірка: сума підсумків рядків = {rowTotalsSum:F2}, сума підсумків стовпців = {colTotalsSum:F2}");
        }
        else
        {
            Console.WriteLine($"{(int)rowTotalsSum,10}");
            Console.WriteLine();
            Console.WriteLine($"Перевірка: сума підсумків рядків = {(int)rowTotalsSum}, сума підсумків стовпців = {(int)colTotalsSum}");
        }
    }

    static string Truncate(string text, int maxLen)
    {
        if (text.Length <= maxLen)
        {
            return text;
        }
        return text.Substring(0, maxLen - 1) + "…";
    }

    static string ReadNonEmptyText(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string s = Console.ReadLine()?.Trim() ?? "";
            if (s.Length > 0)
            {
                return s;
            }
            Console.WriteLine("Поле не може бути порожнім.");
        }
    }

    static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int val))
            {
                return val;
            }
            Console.WriteLine("Введіть ціле число.");
        }
    }

    static int ReadMonth(string prompt)
    {
        while (true)
        {
            int m = ReadInt(prompt);
            if (m >= 1 && m <= 12)
            {
                return m;
            }
            Console.WriteLine("Місяць має бути від 1 до 12.");
        }
    }

    static double ReadNonNegativeDouble(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string raw = (Console.ReadLine() ?? "").Replace(',', '.').Trim();
            if (double.TryParse(raw, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double val) && val >= 0)
            {
                return val;
            }
            Console.WriteLine("Введіть невід'ємне число.");
        }
    }

    static bool ReadBool(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string s = (Console.ReadLine() ?? "").Trim().ToLower();
            if (s == "так" || s == "true" || s == "1" || s == "т")
            {
                return true;
            }
            if (s == "ні" || s == "false" || s == "0" || s == "н")
            {
                return false;
            }
            Console.WriteLine("Введіть «так» або «ні».");
        }
    }
}


