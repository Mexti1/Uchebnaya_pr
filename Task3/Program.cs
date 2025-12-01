using System;
using System.Collections.Generic;
using System.Linq;

namespace SportStore
{
    public class SportCustomer
    {
        public string FullName { get; set; }
        public int Age { get; set; }
        public string Product { get; set; }
        public string Size { get; set; }
        public decimal Price { get; set; }
        public string PaymentMethod { get; set; }

        public SportCustomer(string fullName, int age, string product, string size, decimal price, string paymentMethod)
        {
            FullName = fullName;
            Age = age;
            Product = product;
            Size = size;
            Price = price;
            PaymentMethod = paymentMethod;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"\nФИО: {FullName}");
            Console.WriteLine($"Возраст: {Age} лет");
            Console.WriteLine($"Товар: {Product}");
            Console.WriteLine($"Размер: {Size}");
            Console.WriteLine($"Цена: {Price:C}");
            Console.WriteLine($"Способ оплаты: {PaymentMethod}");
            Console.WriteLine(new string('-', 50));
        }
    }

    class Program
    {
        static List<SportCustomer> customers = new List<SportCustomer>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║        МАГАЗИН СПОРТИВНОЙ ОДЕЖДЫ \"СПОРТМАСТЕР\"     ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝\n");

            // Добавляем тестовые данные
            InitializeTestData();

            while (true)
            {
                ShowMenu();
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddCustomer();
                        break;
                    case "2":
                        ShowAllCustomers();
                        break;
                    case "3":
                        SearchByAge();
                        break;
                    case "4":
                        SearchByAgeRange();
                        break;
                    case "5":
                        SortByPrice();
                        break;
                    case "6":
                        SearchByProduct();
                        break;
                    case "7":
                        ShowStatistics();
                        break;
                    case "8":
                        ShowPaymentStatistics();
                        break;
                    case "0":
                        Console.WriteLine("\n🏃 Спасибо за покупки! До встречи!");
                        return;
                    default:
                        Console.WriteLine("\n❌ Неверный выбор! Попробуйте снова.");
                        break;
                }

                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
            }
        }

        static void InitializeTestData()
        {
            customers.Add(new SportCustomer("Алексеев Дмитрий Иванович", 25, "Кроссовки Nike", "42", 7500, "Карта"));
            customers.Add(new SportCustomer("Николаева Ольга Петровна", 30, "Футболка Adidas", "M", 2500, "Наличные"));
            customers.Add(new SportCustomer("Смирнов Андрей Викторович", 22, "Шорты спортивные", "L", 3200, "Карта"));
            customers.Add(new SportCustomer("Петрова Мария Сергеевна", 28, "Леггинсы", "S", 4500, "Карта"));
            customers.Add(new SportCustomer("Иванов Сергей Александрович", 35, "Кроссовки Puma", "44", 8500, "Наличные"));
            customers.Add(new SportCustomer("Федорова Анна Дмитриевна", 19, "Толстовка", "M", 5000, "Карта"));
        }

        static void ShowMenu()
        {
            Console.WriteLine("╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║        МАГАЗИН СПОРТИВНОЙ ОДЕЖДЫ \"СПОРТМАСТЕР\"     ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝");
            Console.WriteLine("\n📋 МЕНЮ:");
            Console.WriteLine("1. ➕ Добавить покупателя");
            Console.WriteLine("2. 📄 Показать всех покупателей");
            Console.WriteLine("3. 🔍 Поиск по возрасту");
            Console.WriteLine("4. 📊 Поиск по возрастному диапазону");
            Console.WriteLine("5. 💰 Сортировка по стоимости");
            Console.WriteLine("6. 👕 Поиск по товару");
            Console.WriteLine("7. 📈 Статистика продаж");
            Console.WriteLine("8. 💳 Статистика по оплате");
            Console.WriteLine("0. 🚪 Выход");
            Console.Write("\nВыберите действие: ");
        }

        static void AddCustomer()
        {
            Console.WriteLine("═══ ОФОРМЛЕНИЕ ПОКУПКИ ═══\n");

            Console.Write("ФИО покупателя: ");
            string name = Console.ReadLine();

            Console.Write("Возраст: ");
            int age;
            while (!int.TryParse(Console.ReadLine(), out age) || age < 0 || age > 120)
            {
                Console.Write("Неверное значение! Введите возраст: ");
            }

            Console.Write("Товар (кроссовки, футболка, шорты, леггинсы и т.д.): ");
            string product = Console.ReadLine();

            Console.Write("Размер: ");
            string size = Console.ReadLine();

            Console.Write("Цена: ");
            decimal price;
            while (!decimal.TryParse(Console.ReadLine(), out price) || price <= 0)
            {
                Console.Write("Неверное значение! Введите цену: ");
            }

            Console.Write("Способ оплаты (наличные/карта): ");
            string payment = Console.ReadLine();

            customers.Add(new SportCustomer(name, age, product, size, price, payment));
            Console.WriteLine("\n✅ Покупатель успешно добавлен!");
        }

        static void ShowAllCustomers()
        {
            Console.WriteLine("═══ ВСЕ ПОКУПАТЕЛИ ═══\n");

            if (customers.Count == 0)
            {
                Console.WriteLine("📭 Список покупателей пуст.");
                return;
            }

            Console.WriteLine($"Всего покупок: {customers.Count}");
            Console.WriteLine($"Общая выручка: {customers.Sum(c => c.Price):C}\n");

            foreach (var customer in customers)
            {
                customer.DisplayInfo();
            }
        }

        static void SearchByAge()
        {
            Console.WriteLine("═══ ПОИСК ПО ВОЗРАСТУ ═══\n");

            Console.Write("Введите возраст: ");
            int age;
            if (!int.TryParse(Console.ReadLine(), out age))
            {
                Console.WriteLine("❌ Неверный формат возраста!");
                return;
            }

            var found = customers.Where(c => c.Age == age).ToList();

            if (found.Count == 0)
            {
                Console.WriteLine($"\n❌ Покупателей {age} лет не найдено.");
            }
            else
            {
                Console.WriteLine($"\n✅ Найдено покупателей {age} лет: {found.Count}\n");
                foreach (var customer in found)
                {
                    customer.DisplayInfo();
                }
            }
        }

        static void SearchByAgeRange()
        {
            Console.WriteLine("═══ ПОИСК ПО ВОЗРАСТНОМУ ДИАПАЗОНУ ═══\n");

            Console.Write("Введите минимальный возраст: ");
            int minAge;
            if (!int.TryParse(Console.ReadLine(), out minAge))
            {
                Console.WriteLine("❌ Неверный формат!");
                return;
            }

            Console.Write("Введите максимальный возраст: ");
            int maxAge;
            if (!int.TryParse(Console.ReadLine(), out maxAge))
            {
                Console.WriteLine("❌ Неверный формат!");
                return;
            }

            var found = customers.Where(c => c.Age >= minAge && c.Age <= maxAge).ToList();

            if (found.Count == 0)
            {
                Console.WriteLine($"\n❌ Покупателей в возрасте {minAge}-{maxAge} лет не найдено.");
            }
            else
            {
                Console.WriteLine($"\n✅ Найдено покупателей ({minAge}-{maxAge} лет): {found.Count}\n");
                foreach (var customer in found)
                {
                    customer.DisplayInfo();
                }
            }
        }

        static void SortByPrice()
        {
            Console.WriteLine("═══ СОРТИРОВКА ПО СТОИМОСТИ ═══\n");

            if (customers.Count == 0)
            {
                Console.WriteLine("📭 Список покупателей пуст.");
                return;
            }

            Console.WriteLine("Выберите порядок сортировки:");
            Console.WriteLine("1. По возрастанию (от дешевых к дорогим)");
            Console.WriteLine("2. По убыванию (от дорогих к дешевым)");
            Console.Write("\nВыбор: ");

            string choice = Console.ReadLine();

            List<SportCustomer> sorted;

            if (choice == "1")
            {
                sorted = customers.OrderBy(c => c.Price).ToList();
                Console.WriteLine("\n📈 Покупатели отсортированы по возрастанию цены:\n");
            }
            else if (choice == "2")
            {
                sorted = customers.OrderByDescending(c => c.Price).ToList();
                Console.WriteLine("\n📉 Покупатели отсортированы по убыванию цены:\n");
            }
            else
            {
                Console.WriteLine("❌ Неверный выбор!");
                return;
            }

            foreach (var customer in sorted)
            {
                customer.DisplayInfo();
            }
        }

        static void SearchByProduct()
        {
            Console.WriteLine("═══ ПОИСК ПО ТОВАРУ ═══\n");

            Console.Write("Введите название товара (или его часть): ");
            string product = Console.ReadLine();

            var found = customers.Where(c => c.Product.ToLower().Contains(product.ToLower())).ToList();

            if (found.Count == 0)
            {
                Console.WriteLine($"\n❌ Товар '{product}' не найден.");
            }
            else
            {
                Console.WriteLine($"\n✅ Найдено покупок: {found.Count}\n");
                decimal totalRevenue = found.Sum(c => c.Price);
                Console.WriteLine($"💰 Общая выручка по этому товару: {totalRevenue:C}\n");

                foreach (var customer in found)
                {
                    customer.DisplayInfo();
                }
            }
        }

        static void ShowStatistics()
        {
            Console.WriteLine("═══ СТАТИСТИКА ПРОДАЖ ═══\n");

            if (customers.Count == 0)
            {
                Console.WriteLine("📭 Нет данных для отображения.");
                return;
            }

            // Общая статистика
            Console.WriteLine("📊 ОБЩАЯ ИНФОРМАЦИЯ:");
            Console.WriteLine($"  • Всего покупок: {customers.Count}");
            Console.WriteLine($"  • Общая выручка: {customers.Sum(c => c.Price):C}");
            Console.WriteLine($"  • Средний чек: {customers.Average(c => c.Price):C}");
            Console.WriteLine($"  • Средний возраст покупателей: {customers.Average(c => c.Age):F1} лет");

            // Возрастные группы
            Console.WriteLine("\n👥 ВОЗРАСТНЫЕ ГРУППЫ:");
            var ageGroups = new[]
            {
                new { Name = "18-25 лет", Min = 18, Max = 25 },
                new { Name = "26-35 лет", Min = 26, Max = 35 },
                new { Name = "36-50 лет", Min = 36, Max = 50 },
                new { Name = "50+ лет", Min = 51, Max = 120 }
            };

            foreach (var group in ageGroups)
            {
                var count = customers.Count(c => c.Age >= group.Min && c.Age <= group.Max);
                if (count > 0)
                {
                    var revenue = customers.Where(c => c.Age >= group.Min && c.Age <= group.Max).Sum(c => c.Price);
                    Console.WriteLine($"  • {group.Name}: {count} покупок, выручка {revenue:C}");
                }
            }

            // Популярные товары
            Console.WriteLine("\n🏆 ТОП-5 ПОПУЛЯРНЫХ ТОВАРОВ:");
            var topProducts = customers.GroupBy(c => c.Product)
                                      .Select(g => new { Product = g.Key, Count = g.Count(), Revenue = g.Sum(c => c.Price) })
                                      .OrderByDescending(x => x.Count)
                                      .Take(5);

            int place = 1;
            foreach (var item in topProducts)
            {
                Console.WriteLine($"  {place}. {item.Product}: {item.Count} шт., выручка {item.Revenue:C}");
                place++;
            }

            // Самая дорогая и дешевая покупка
            var mostExpensive = customers.OrderByDescending(c => c.Price).First();
            var cheapest = customers.OrderBy(c => c.Price).First();

            Console.WriteLine($"\n💎 Самая дорогая покупка: {mostExpensive.Product} - {mostExpensive.Price:C}");
            Console.WriteLine($"💸 Самая дешевая покупка: {cheapest.Product} - {cheapest.Price:C}");
        }

        static void ShowPaymentStatistics()
        {
            Console.WriteLine("═══ СТАТИСТИКА ПО СПОСОБАМ ОПЛАТЫ ═══\n");

            if (customers.Count == 0)
            {
                Console.WriteLine("📭 Нет данных для отображения.");
                return;
            }

            var paymentStats = customers.GroupBy(c => c.PaymentMethod.ToLower())
                                       .Select(g => new
                                       {
                                           Method = g.Key,
                                           Count = g.Count(),
                                           Revenue = g.Sum(c => c.Price),
                                           Percentage = (g.Count() * 100.0 / customers.Count)
                                       })
                                       .OrderByDescending(x => x.Count);

            Console.WriteLine("💳 СПОСОБЫ ОПЛАТЫ:\n");

            foreach (var stat in paymentStats)
            {
                string methodName = stat.Method == "карта" ? "💳 Карта" : "💵 Наличные";
                Console.WriteLine($"{methodName}:");
                Console.WriteLine($"  • Количество: {stat.Count} ({stat.Percentage:F1}%)");
                Console.WriteLine($"  • Выручка: {stat.Revenue:C}");
                Console.WriteLine($"  • Средний чек: {(stat.Revenue / stat.Count):C}");
                Console.WriteLine();
            }

            decimal totalRevenue = customers.Sum(c => c.Price);
            Console.WriteLine($"📊 Общая выручка: {totalRevenue:C}");
        }
    }
}