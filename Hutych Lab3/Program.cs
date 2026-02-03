using System;
using System.Text;

namespace SportStoreApp
{
    // ================= СТРУКТУРА ТОВАРУ =================
    struct Product
    {
        public string Name;
        public double Price;
        public int Quantity;
        public string Category;

        public Product(string name, double price, int quantity, string category)
        {
            Name = name;
            Price = price;
            Quantity = quantity;
            Category = category;
        }
    }

    class Program
    {
        static Product[] products = new Product[5];
        static int productCount = 0;

        static void Main()
        {
            // ===== ВИПРАВЛЕННЯ КОДУВАННЯ =====
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            LoginSystem();
            MainMenu();
        }

        // ================= СИСТЕМА ВХОДУ =================
        static void LoginSystem()
        {
            string correctLogin = "admin";
            string correctPassword = "1234";
            int attempts = 0;

            do
            {
                Console.Write("Логін: ");
                string login = Console.ReadLine();

                Console.Write("Пароль: ");
                string password = Console.ReadLine();

                if (login == correctLogin && password == correctPassword)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine("Вхід успішний!\n");
                    Console.ResetColor();
                    return;
                }

                attempts++;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Невірний логін або пароль!\n");
                Console.ResetColor();

            } while (attempts < 3);

            Console.WriteLine("Перевищено кількість спроб. Програму завершено.");
            Environment.Exit(0);
        }

        // ================= ГОЛОВНЕ МЕНЮ =================
        static void MainMenu()
        {
            bool exit = false;

            while (!exit)
            {
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("\n=== СПОРТИВНИЙ МАГАЗИН ===");
                Console.ResetColor();

                Console.WriteLine("1. Додати товари");
                Console.WriteLine("2. Переглянути товари");
                Console.WriteLine("3. Статистика");
                Console.WriteLine("0. Вихід");
                Console.Write("Ваш вибір: ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Помилка! Введіть число.");
                    continue;
                }

                switch (choice)
                {
                    case 1:
                        AddProducts();
                        break;
                    case 2:
                        ShowProducts();
                        break;
                    case 3:
                        ShowStatistics();
                        break;
                    case 0:
                        exit = true;
                        break;
                    default:
                        Console.WriteLine("Невірний пункт меню!");
                        break;
                }
            }
        }

        // ================= ДОДАВАННЯ ТОВАРІВ =================
        static void AddProducts()
        {
            for (int i = 0; i < products.Length; i++)
            {
                Console.WriteLine($"\nТовар {i + 1}");

                Console.Write("Назва: ");
                string name = Console.ReadLine();

                Console.Write("Ціна: ");
                if (!double.TryParse(Console.ReadLine(), out double price) || price <= 0)
                {
                    Console.WriteLine("Некоректна ціна! Пропуск товару.");
                    continue; // використання continue
                }

                Console.Write("Кількість: ");
                if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity <= 0)
                {
                    Console.WriteLine("Некоректна кількість! Пропуск товару.");
                    continue;
                }

                Console.Write("Категорія: ");
                string category = Console.ReadLine();

                products[productCount++] = new Product(name, price, quantity, category);
            }
        }

        // ================= ПЕРЕГЛЯД ТОВАРІВ =================
        static void ShowProducts()
        {
            Console.WriteLine("\n--- Список товарів ---");

            if (productCount == 0)
            {
                Console.WriteLine("Товари відсутні.");
                return;
            }

            for (int i = 0; i < productCount; i++)
            {
                Console.WriteLine($"{i + 1}. {products[i].Name} | {products[i].Price} грн | {products[i].Quantity} шт | {products[i].Category}");
            }
        }

        // ================= СТАТИСТИКА =================
        static void ShowStatistics()
        {
            if (productCount == 0)
            {
                Console.WriteLine("Немає даних для статистики.");
                return;
            }

            double totalSum = 0;
            double minPrice = double.MaxValue;
            double maxPrice = double.MinValue;
            int expensiveCount = 0;

            for (int i = 0; i < productCount; i++)
            {
                totalSum += products[i].Price * products[i].Quantity;

                if (products[i].Price > 500)
                    expensiveCount++;

                if (products[i].Price < minPrice)
                    minPrice = products[i].Price;

                if (products[i].Price > maxPrice)
                    maxPrice = products[i].Price;
            }

            double averagePrice = totalSum / productCount;

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("\n--- Статистика ---");
            Console.ResetColor();

            Console.WriteLine($"Загальна сума товарів: {totalSum:F2} грн");
            Console.WriteLine($"Середня ціна товару: {averagePrice:F2} грн");
            Console.WriteLine($"Товарів дорожче 500 грн: {expensiveCount}");
            Console.WriteLine($"Мінімальна ціна: {minPrice} грн");
            Console.WriteLine($"Максимальна ціна: {maxPrice} грн");
        }
    }
}