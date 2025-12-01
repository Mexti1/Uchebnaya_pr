using System;
using System.Collections.Generic;
using System.Linq;

namespace JewelryStore
{
    public class JewelryCustomer
    {
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string JewelryType { get; set; }
        public string Material { get; set; }
        public decimal Price { get; set; }
        public double DiscountPercent { get; set; }

        public JewelryCustomer(string fullName, string phone, string jewelryType, string material, decimal price, double discountPercent)
        {
            FullName = fullName;
            Phone = phone;
            JewelryType = jewelryType;
            Material = material;
            Price = price;
            DiscountPercent = discountPercent;
        }

        // Метод для расчета итоговой стоимости с учетом скидки
        public decimal CalculateFinalPrice()
        {
            return Price * (decimal)(1 - DiscountPercent / 100);
        }

        public decimal GetDiscount()
        {
            return Price * (decimal)(DiscountPercent / 100);
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"\nФИО покупателя: {FullName}");
            Console.WriteLine($"Телефон: {Phone}");
            Console.WriteLine($"Тип украшения: {JewelryType}");
            Console.WriteLine($"Материал: {Material}");
            Console.WriteLine($"Цена: {Price:C}");
            Console.WriteLine($"Скидка: {DiscountPercent}% ({GetDiscount():C})");
            Console.WriteLine($"💎 ИТОГОВАЯ СТОИМОСТЬ: {CalculateFinalPrice():C}");
            Console.WriteLine(new string('-', 50));
        }
    }

    class Program
    {
        static List<JewelryCustomer> customers = new List<JewelryCustomer>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║      МАГАЗИН ЮВЕЛИРНЫХ УКРАШЕНИЙ \"БРИЛЛИАНТ\"       ║");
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
                        SearchByPhone();
                        break;
                    case "4":
                        SearchByMaterial();
                        break;
                    case "5":
                        CalculateTotalProfit();
                        break;
                    case "6":
                        ShowStatistics();
                        break;
                    case "7":
                        ShowTopDiscounts();
                        break;
                    case "0":
                        Console.WriteLine("\n✨ Спасибо за посещение! До новых встреч!");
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
            customers.Add(new JewelryCustomer("Сидоров Петр Петрович", "+7-911-111-11-11", "Кольцо", "Золото", 25000, 10));
            customers.Add(new JewelryCustomer("Федорова Анна Ивановна", "+7-922-222-22-22", "Серьги", "Серебро", 8000, 5));
            customers.Add(new JewelryCustomer("Иванова Елена Сергеевна", "+7-933-333-33-33", "Браслет", "Золото", 35000, 15));
            customers.Add(new JewelryCustomer("Петров Андрей Викторович", "+7-944-444-44-44", "Колье", "Платина", 50000, 20));
            customers.Add(new JewelryCustomer("Смирнова Ольга Дмитриевна", "+7-955-555-55-55", "Кольцо", "Серебро", 12000, 8));
        }

        static void ShowMenu()
        {
            Console.WriteLine("╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║      МАГАЗИН ЮВЕЛИРНЫХ УКРАШЕНИЙ \"БРИЛЛИАНТ\"       ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝");
            Console.WriteLine("\n📋 МЕНЮ:");
            Console.WriteLine("1. ➕ Добавить покупателя");
            Console.WriteLine("2. 📄 Показать всех покупателей");
            Console.WriteLine("3. 🔍 Поиск по номеру телефона");
            Console.WriteLine("4. 💍 Поиск по материалу");
            Console.WriteLine("5. 💰 Общая прибыль магазина");
            Console.WriteLine("6. 📊 Статистика продаж");
            Console.WriteLine("7. 🏆 Топ скидок");
            Console.WriteLine("0. 🚪 Выход");
            Console.Write("\nВыберите действие: ");
        }

        static void AddCustomer()
        {
            Console.WriteLine("═══ РЕГИСТРАЦИЯ ПОКУПКИ ═══\n");

            Console.Write("ФИО покупателя: ");
            string name = Console.ReadLine();

            Console.Write("Номер телефона: ");
            string phone = Console.ReadLine();

            Console.Write("Тип украшения (кольцо, браслет, серьги, колье, цепь): ");
            string type = Console.ReadLine();

            Console.Write("Материал (золото, серебро, платина): ");
            string material = Console.ReadLine();

            Console.Write("Цена украшения: ");
            decimal price;
            while (!decimal.TryParse(Console.ReadLine(), out price) || price <= 0)
            {
                Console.Write("Неверное значение! Введите цену: ");
            }

            Console.Write("Скидка (%): ");
            double discount;
            while (!double.TryParse(Console.ReadLine(), out discount) || discount < 0 || discount > 100)
            {
                Console.Write("Неверное значение! Введите скидку (0-100): ");
            }

            var customer = new JewelryCustomer(name, phone, type, material, price, discount);
            customers.Add(customer);

            Console.WriteLine("\n✅ Покупатель успешно добавлен!");
            Console.WriteLine($"\n💎 Итоговая сумма к оплате: {customer.CalculateFinalPrice():C}");
        }

        static void ShowAllCustomers()
        {
            Console.WriteLine("═══ ВСЕ ПОКУПАТЕЛИ ═══\n");

            if (customers.Count == 0)
            {
                Console.WriteLine("📭 Список покупателей пуст.");
                return;
            }

            Console.WriteLine($"Всего покупок: {customers.Count}\n");

            foreach (var customer in customers)
            {
                customer.DisplayInfo();
            }
        }

        static void SearchByPhone()
        {
            Console.WriteLine("═══ ПОИСК ПО НОМЕРУ ТЕЛЕФОНА ═══\n");

            Console.Write("Введите номер телефона: ");
            string phone = Console.ReadLine();

            var found = customers.Where(c => c.Phone.Contains(phone)).ToList();

            if (found.Count == 0)
            {
                Console.WriteLine("\n❌ Покупатели с таким номером не найдены.");
            }
            else
            {
                Console.WriteLine($"\n✅ Найдено покупок: {found.Count}\n");
                foreach (var customer in found)
                {
                    customer.DisplayInfo();
                }
            }
        }

        static void SearchByMaterial()
        {
            Console.WriteLine("═══ ПОИСК ПО МАТЕРИАЛУ ═══\n");

            Console.Write("Введите материал (золото, серебро, платина): ");
            string material = Console.ReadLine();

            var found = customers.Where(c => c.Material.ToLower().Contains(material.ToLower())).ToList();

            if (found.Count == 0)
            {
                Console.WriteLine($"\n❌ Украшения из материала '{material}' не найдены.");
            }
            else
            {
                Console.WriteLine($"\n✅ Найдено украшений из {material}: {found.Count}\n");
                decimal totalValue = found.Sum(c => c.CalculateFinalPrice());
                Console.WriteLine($"💰 Общая стоимость: {totalValue:C}\n");

                foreach (var customer in found)
                {
                    customer.DisplayInfo();
                }
            }
        }

        static void CalculateTotalProfit()
        {
            Console.WriteLine("═══ ОБЩАЯ ПРИБЫЛЬ МАГАЗИНА ═══\n");

            if (customers.Count == 0)
            {
                Console.WriteLine("📭 Нет данных для расчета.");
                return;
            }

            decimal totalProfit = customers.Sum(c => c.CalculateFinalPrice());
            decimal totalOriginalPrice = customers.Sum(c => c.Price);
            decimal totalDiscounts = customers.Sum(c => c.GetDiscount());

            Console.WriteLine($"💎 Общая прибыль: {totalProfit:C}");
            Console.WriteLine($"📊 Цена без скидок: {totalOriginalPrice:C}");
            Console.WriteLine($"🎁 Общая сумма скидок: {totalDiscounts:C}");
            Console.WriteLine($"📈 Количество продаж: {customers.Count}");
            Console.WriteLine($"📉 Средняя скидка: {customers.Average(c => c.DiscountPercent):F1}%");
        }

        static void ShowStatistics()
        {
            Console.WriteLine("═══ СТАТИСТИКА ПРОДАЖ ═══\n");

            if (customers.Count == 0)
            {
                Console.WriteLine("📭 Нет данных для отображения.");
                return;
            }

            // Популярные типы украшений
            Console.WriteLine("💍 ПОПУЛЯРНЫЕ ТИПЫ УКРАШЕНИЙ:");
            var typeStats = customers.GroupBy(c => c.JewelryType)
                                    .Select(g => new { Type = g.Key, Count = g.Count(), Total = g.Sum(c => c.CalculateFinalPrice()) })
                                    .OrderByDescending(x => x.Count);

            foreach (var stat in typeStats)
            {
                Console.WriteLine($"  • {stat.Type}: {stat.Count} шт., на сумму {stat.Total:C}");
            }

            // Популярные материалы
            Console.WriteLine("\n✨ ПОПУЛЯРНЫЕ МАТЕРИАЛЫ:");
            var materialStats = customers.GroupBy(c => c.Material)
                                        .Select(g => new { Material = g.Key, Count = g.Count(), Total = g.Sum(c => c.CalculateFinalPrice()) })
                                        .OrderByDescending(x => x.Count);

            foreach (var stat in materialStats)
            {
                Console.WriteLine($"  • {stat.Material}: {stat.Count} шт., на сумму {stat.Total:C}");
            }

            // Средний чек
            decimal averageCheck = customers.Average(c => c.CalculateFinalPrice());
            Console.WriteLine($"\n💰 Средний чек: {averageCheck:C}");
        }

        static void ShowTopDiscounts()
        {
            Console.WriteLine("═══ ТОП СКИДОК ═══\n");

            if (customers.Count == 0)
            {
                Console.WriteLine("📭 Нет данных для отображения.");
                return;
            }

            var topDiscounts = customers.OrderByDescending(c => c.DiscountPercent)
                                       .Take(5)
                                       .ToList();

            Console.WriteLine("🏆 Покупатели с наибольшими скидками:\n");

            int place = 1;
            foreach (var customer in topDiscounts)
            {
                Console.WriteLine($"#{place}. {customer.FullName}");
                Console.WriteLine($"    Скидка: {customer.DiscountPercent}% ({customer.GetDiscount():C})");
                Console.WriteLine($"    Украшение: {customer.JewelryType} из {customer.Material}");
                Console.WriteLine($"    К оплате: {customer.CalculateFinalPrice():C}");
                Console.WriteLine();
                place++;
            }
        }
    }
}