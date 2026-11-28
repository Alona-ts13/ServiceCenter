using System;
using System.Globalization;

namespace Lab10ParallelArrays
{
    internal class Program
    {
        const int Capacity = 100;

        static int[] ids = new int[Capacity];
        static string[] titles = new string[Capacity];
        static string[] categories = new string[Capacity];
        static int[] quantities = new int[Capacity];
        static double[] prices = new double[Capacity];
        static bool[] available = new bool[Capacity];

        static int count = 0;
        static int nextId = 1;

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            while (true)
            {
                Console.WriteLine("\n=== Меню ===");
                Console.WriteLine("1. Додати запис");
                Console.WriteLine("2. Показати всі записи");
                Console.WriteLine("3. Заповнити 6 тестовими записами");
                Console.WriteLine("0. Вихід");

                int choice = ReadInt("Оберіть пункт: ", 0, 3);

                if (choice == 1)
                {
                    AddRecord();
                }
                else if (choice == 2)
                {
                    PrintRecordsTable();
                }
                else if (choice == 3)
                {
                    SeedSampleRecords();
                }
                else if (choice == 0)
                {
                    break;
                }
            }
        }

        static void AddRecord()
        {
            if (count == Capacity)
            {
                Console.WriteLine("Сховище заповнене.");
                return;
            }

            string title = ReadNonEmptyText("Назва: ");
            string category = ReadNonEmptyText("Категорія: ");
            int quantity = ReadInt("Кількість (0-10000): ", 0, 10000);
            double price = ReadDouble("Ціна (0-1000000): ", 0, 1000000);
            bool isAvailable = ReadYesNo("Наявність (так/ні): ");

            ids[count] = nextId;
            titles[count] = title;
            categories[count] = category;
            quantities[count] = quantity;
            prices[count] = price;
            available[count] = isAvailable;

            count++;
            nextId++;

            Console.WriteLine($"Додано запис №{ids[count - 1]}.");
        }

        static void PrintRecordsTable()
        {
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            Console.WriteLine($"{"№",4} {"Назва",-24} {"Категорія",-16} {"К-сть",6} {"Ціна",10} {"Наявність",10}");

            for (int i = 0; i < count; i++)
            {
                string statusText = available[i] ? "так" : "ні";
                Console.WriteLine($"{ids[i],4} {titles[i],-24} {categories[i],-16} {quantities[i],6} {prices[i],10:F2} {statusText,10}");
            }

            double averagePrice = CalculateAveragePrice(prices, count);
            Console.WriteLine($"\nЗаписів: {count}.");
            Console.WriteLine($"Середня ціна: {averagePrice:F2}.");
        }

        static void SeedSampleRecords()
        {
            string[] sampleTitles =
            {
                "Ноутбук Pro 15",
                "Миша бездротова",
                "Монітор 27 дюймів",
                "Клавіатура механічна",
                "Вебкамера FullHD",
                "SSD накопичувач 1TB"
            };
            string[] sampleCategories =
            {
                "Ноутбуки",
                "Периферія",
                "Монітори",
                "Периферія",
                "Аксесуари",
                "Накопичувачі"
            };
            int[] sampleQuantities = { 5, 20, 8, 12, 15, 10 };
            double[] samplePrices = { 34500.0, 850.0, 9200.0, 2400.0, 1650.0, 3100.0 };
            bool[] sampleAvailable = { true, true, true, false, true, true };

            int added = 0;

            for (int i = 0; i < sampleTitles.Length; i++)
            {
                if (count == Capacity)
                {
                    Console.WriteLine("Сховище заповнене.");
                    break;
                }

                ids[count] = nextId;
                titles[count] = sampleTitles[i];
                categories[count] = sampleCategories[i];
                quantities[count] = sampleQuantities[i];
                prices[count] = samplePrices[i];
                available[count] = sampleAvailable[i];

                count++;
                nextId++;
                added++;
            }

            Console.WriteLine($"Додано тестових записів: {added}.");
        }

        static double CalculateAveragePrice(double[] itemPrices, int currentCount)
        {
            if (currentCount == 0)
            {
                return 0.0;
            }

            double sum = 0.0;
            for (int i = 0; i < currentCount; i++)
            {
                sum += itemPrices[i];
            }

            return sum / currentCount;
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

                Console.WriteLine("Поле не може бути порожнім.");
            }
        }

        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (int.TryParse(input, out int value) && value >= min && value <= max)
                {
                    return value;
                }

                Console.WriteLine($"Потрібне ціле число від {min} до {max}.");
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
                    if (double.TryParse(normalized, NumberStyles.Any, CultureInfo.InvariantCulture, out double value)
                        && value >= min && value <= max)
                    {
                        return value;
                    }
                }

                Console.WriteLine($"Потрібне число від {min} до {max}.");
            }
        }

        static bool ReadYesNo(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Console.ReadLine();
                if (input != null)
                {
                    string normalized = input.Trim().ToLower();
                    if (normalized == "так" || normalized == "т" || normalized == "yes" || normalized == "y")
                    {
                        return true;
                    }
                    if (normalized == "ні" || normalized == "н" || normalized == "no" || normalized == "n")
                    {
                        return false;
                    }
                }

                Console.WriteLine("Введіть «так» або «ні».");
            }
        }
    }
}





