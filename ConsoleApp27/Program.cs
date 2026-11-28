using System;
using System.Globalization;

namespace Lab11App
{
    internal class Program
    {
        private const int MaxCapacity = 100;

        private static int[] ids = new int[MaxCapacity];
        private static string[] clients = new string[MaxCapacity];
        private static string[] devices = new string[MaxCapacity];
        private static DateTime[] accepted = new DateTime[MaxCapacity];
        private static double[] costs = new double[MaxCapacity];
        private static int[] statusIds = new int[MaxCapacity];

        private static int count = 0;
        private static int nextId = 1;

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            SeedSampleData();

            while (true)
            {
                Console.WriteLine();
                Console.WriteLine("1. Додати заявку");
                Console.WriteLine("2. Вивести всі заявки");
                Console.WriteLine("3. Знайти заявку за частиною тексту");
                Console.WriteLine("4. Знайти заявку за діапазоном вартості");
                Console.WriteLine("5. Змінити заявку за номером");
                Console.WriteLine("6. Видалити заявку за номером");
                Console.WriteLine("7. Підсумки");
                Console.WriteLine("0. Вихід");

                int choice = ReadInt("Оберіть пункт меню: ", 0, 7);

                switch (choice)
                {
                    case 1:
                        AddRequest();
                        break;
                    case 2:
                        PrintAllRequests();
                        break;
                    case 3:
                        SearchByText();
                        break;
                    case 4:
                        SearchByCostRange();
                        break;
                    case 5:
                        UpdateRequest();
                        break;
                    case 6:
                        DeleteRequest(ref count);
                        break;
                    case 7:
                        ShowSummary();
                        break;
                    case 0:
                        return;
                }
            }
        }

        private static void SeedSampleData()
        {
            AddRecord("Іваненко Олег", "Ноутбук Lenovo", new DateTime(2026, 11, 10), 1850.0, 1);
            AddRecord("Коваленко Марія", "Смартфон Samsung", new DateTime(2026, 11, 12), 920.5, 2);
            AddRecord("Ткаченко Андрій", "Принтер Canon", new DateTime(2026, 11, 15), 1400.0, 1);
        }

        private static void AddRecord(string client, string device, DateTime acceptedDate, double cost, int statusId)
        {
            if (count >= MaxCapacity)
            {
                return;
            }

            ids[count] = nextId++;
            clients[count] = client;
            devices[count] = device;
            accepted[count] = acceptedDate;
            costs[count] = cost;
            statusIds[count] = statusId;
            count++;
        }

        private static void AddRequest()
        {
            if (count >= MaxCapacity)
            {
                Console.WriteLine("Сховище заповнене.");
                return;
            }

            string client = ReadNonEmptyString("Клієнт: ");
            string device = ReadNonEmptyString("Пристрій: ");
            DateTime date = ReadDate("Дата прийняття (рррр-мм-дд): ");
            double cost = ReadDouble("Вартість ремонту: ", 0, double.MaxValue);
            int statusId = ReadInt("Статус (1 - у роботі, 2 - виконано): ", 1, 2);

            AddRecord(client, device, date, cost, statusId);
            Console.WriteLine($"Заявку №{ids[count - 1]} додано.");
        }

        private static void PrintAllRequests()
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            PrintTableHeader();
            for (int i = 0; i < count; i++)
            {
                PrintTableRow(i);
            }
        }

        private static int FindIndexById(int[] idArray, int currentCount, int id)
        {
            for (int i = 0; i < currentCount; i++)
            {
                if (idArray[i] == id)
                {
                    return i;
                }
            }

            return -1;
        }

        private static void SearchByText()
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            string query = ReadNonEmptyString("Введіть частину назви пристрою або імені клієнта: ");
            int foundCount = 0;
            bool headerPrinted = false;

            for (int i = 0; i < count; i++)
            {
                if (devices[i].Contains(query) || clients[i].Contains(query))
                {
                    if (!headerPrinted)
                    {
                        PrintTableHeader();
                        headerPrinted = true;
                    }

                    PrintTableRow(i);
                    foundCount++;
                }
            }

            if (foundCount == 0)
            {
                Console.WriteLine("За вашим запитом нічого не знайдено.");
            }
            else
            {
                Console.WriteLine($"Знайдено записів: {foundCount}");
            }
        }

        private static void SearchByCostRange()
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            double from = ReadDouble("Нижня межа вартості: ", 0, double.MaxValue);
            double to = ReadDouble("Верхня межа вартості: ", 0, double.MaxValue);

            if (from > to)
            {
                Console.WriteLine("Помилка: нижня межа не може бути більшою за верхню.");
                return;
            }

            int foundCount = 0;
            bool headerPrinted = false;

            for (int i = 0; i < count; i++)
            {
                if (costs[i] >= from && costs[i] <= to)
                {
                    if (!headerPrinted)
                    {
                        PrintTableHeader();
                        headerPrinted = true;
                    }

                    PrintTableRow(i);
                    foundCount++;
                }
            }

            if (foundCount == 0)
            {
                Console.WriteLine("Записів у заданому діапазоні вартості не знайдено.");
            }
            else
            {
                Console.WriteLine($"Знайдено записів: {foundCount}");
            }
        }

        private static void UpdateRequest()
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            int id = ReadInt("Номер заявки для зміни: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);

            if (index == -1)
            {
                Console.WriteLine($"Заявки №{id} немає.");
                return;
            }

            Console.Write($"Клієнт [{clients[index]}]: ");
            string clientInput = Console.ReadLine() ?? string.Empty;
            if (clientInput.Trim().Length > 0)
            {
                clients[index] = clientInput.Trim();
            }

            Console.Write($"Пристрій [{devices[index]}]: ");
            string deviceInput = Console.ReadLine() ?? string.Empty;
            if (deviceInput.Trim().Length > 0)
            {
                devices[index] = deviceInput.Trim();
            }

            while (true)
            {
                Console.Write($"Дата прийняття [{accepted[index]:yyyy-MM-dd}]: ");
                string dateInput = (Console.ReadLine() ?? string.Empty).Trim();
                if (dateInput.Length == 0)
                {
                    break;
                }

                if (DateTime.TryParseExact(dateInput, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedDate))
                {
                    accepted[index] = parsedDate;
                    break;
                }

                Console.WriteLine("Некоректна дата. Формат: рррр-мм-дд.");
            }

            while (true)
            {
                Console.Write($"Вартість [{costs[index]:F2}]: ");
                string costInput = (Console.ReadLine() ?? string.Empty).Trim();
                if (costInput.Length == 0)
                {
                    break;
                }

                if (double.TryParse(costInput, NumberStyles.Any, CultureInfo.InvariantCulture, out double parsedCost) && parsedCost >= 0)
                {
                    costs[index] = parsedCost;
                    break;
                }

                Console.WriteLine("Некоректна вартість. Введіть невід'ємне число.");
            }

            while (true)
            {
                Console.Write($"Статус [{statusIds[index]}] (1 - у роботі, 2 - виконано): ");
                string statusInput = (Console.ReadLine() ?? string.Empty).Trim();
                if (statusInput.Length == 0)
                {
                    break;
                }

                if (int.TryParse(statusInput, out int parsedStatus) && (parsedStatus == 1 || parsedStatus == 2))
                {
                    statusIds[index] = parsedStatus;
                    break;
                }

                Console.WriteLine("Некоректний статус. Введіть 1 або 2.");
            }

            Console.WriteLine($"Заявку №{id} оновлено.");
        }

        private static void DeleteRequest(ref int currentCount)
        {
            if (currentCount == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            int id = ReadInt("Номер заявки: ", 1, int.MaxValue);
            int index = FindIndexById(ids, currentCount, id);

            if (index == -1)
            {
                Console.WriteLine($"Заявки №{id} немає.");
                return;
            }

            Console.Write($"Видалити заявку №{id} ({clients[index]})? (так/ні): ");
            string answer = (Console.ReadLine() ?? string.Empty).Trim().ToLower();
            if (answer != "так")
            {
                Console.WriteLine("Скасовано.");
                return;
            }

            for (int i = index; i < currentCount - 1; i++)
            {
                ids[i] = ids[i + 1];
                clients[i] = clients[i + 1];
                devices[i] = devices[i + 1];
                accepted[i] = accepted[i + 1];
                costs[i] = costs[i + 1];
                statusIds[i] = statusIds[i + 1];
            }

            currentCount--;
            Console.WriteLine($"Заявку №{id} видалено. Лишилося записів: {currentCount}.");
        }

        private static void CalculateSummary(
            double[] costArray,
            int[] statusArray,
            int[] idArray,
            int currentCount,
            int targetStatus,
            out int totalRecords,
            out double totalByStatus,
            out double maxCost,
            out int maxCostId,
            out double minCost,
            out int minCostId,
            out double averageCost)
        {
            totalRecords = currentCount;
            totalByStatus = 0;
            maxCost = costArray[0];
            maxCostId = idArray[0];
            minCost = costArray[0];
            minCostId = idArray[0];
            double totalSum = 0;

            for (int i = 0; i < currentCount; i++)
            {
                double currentCost = costArray[i];
                totalSum += currentCost;

                if (statusArray[i] == targetStatus)
                {
                    totalByStatus += currentCost;
                }

                if (currentCost > maxCost)
                {
                    maxCost = currentCost;
                    maxCostId = idArray[i];
                }

                if (currentCost < minCost)
                {
                    minCost = currentCost;
                    minCostId = idArray[i];
                }
            }

            averageCost = totalSum / currentCount;
        }

        private static void ShowSummary()
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє. Підсумки неможливо обчислити.");
                return;
            }

            int targetStatus = ReadInt("Статус для підсумкової вартості (1 - у роботі, 2 - виконано): ", 1, 2);

            CalculateSummary(
                costs,
                statusIds,
                ids,
                count,
                targetStatus,
                out int totalRecords,
                out double totalByStatus,
                out double maxCost,
                out int maxCostId,
                out double minCost,
                out int minCostId,
                out double averageCost);

            Console.WriteLine($"Кількість записів: {totalRecords}");
            Console.WriteLine($"Сума вартості зі статусом {targetStatus}: {totalByStatus:F2}");
            Console.WriteLine($"Найбільша вартість: {maxCost:F2} (заявка №{maxCostId})");
            Console.WriteLine($"Найменша вартість: {minCost:F2} (заявка №{minCostId})");
            Console.WriteLine($"Середня вартість: {averageCost:F2}");
        }

        private static void PrintTableHeader()
        {
            Console.WriteLine($"{"№",-5} | {"Клієнт",-20} | {"Пристрій",-20} | {"Дата",-10} | {"Вартість",10} | {"Статус",-10}");
            Console.WriteLine(new string('-', 80));
        }

        private static void PrintTableRow(int i)
        {
            string statusText = statusIds[i] == 1 ? "У роботі" : "Виконано";
            Console.WriteLine($"{ids[i],-5} | {clients[i],-20} | {devices[i],-20} | {accepted[i]:yyyy-MM-dd,-10} | {costs[i],10:F2} | {statusText,-10}");
        }

        private static string ReadNonEmptyString(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string value = (Console.ReadLine() ?? string.Empty).Trim();
                if (value.Length > 0)
                {
                    return value;
                }

                Console.WriteLine("Поле не може бути порожнім.");
            }
        }

        private static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? string.Empty).Trim();
                if (int.TryParse(input, out int value) && value >= min && value <= max)
                {
                    return value;
                }

                Console.WriteLine($"Введіть коректне ціле число в межах від {min} до {max}.");
            }
        }

        private static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? string.Empty).Trim();
                if (double.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out double value) && value >= min && value <= max)
                {
                    return value;
                }

                Console.WriteLine($"Введіть коректне число (не менше {min}).");
            }
        }

        private static DateTime ReadDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? string.Empty).Trim();
                if (DateTime.TryParseExact(input, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                {
                    return date;
                }

                Console.WriteLine("Введіть дату у форматі рррр-мм-дд.");
            }
        }
    }
}





