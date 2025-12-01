using System;
using System.Collections.Generic;
using System.Linq;

namespace BuildingStore
{
    public class BuildingItem
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal PricePerUnit { get; set; }
        public int StockQuantity { get; set; }
        public int MinimumStock { get; set; }

        public BuildingItem(string name, string category, decimal pricePerUnit, int stockQuantity, int minimumStock)
        {
            Name = name;
            Category = category;
            PricePerUnit = pricePerUnit;
            StockQuantity = stockQuantity;
            MinimumStock = minimumStock;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"\n📦 Название: {Name}");
            Console.WriteLine($"🏷 Категория: {Category}");
            Console.WriteLine($"💰 Цена за единицу: {PricePerUnit:C}");
            Console.WriteLine($"📊 Количество на складе: {StockQuantity}");
            Console.WriteLine($"⚠ Минимальный остаток: {MinimumStock}");
            CheckStock();
            Console.WriteLine(new string('-', 50));
        }

        // Метод продажи товара с уменьшением количества
        public void Sell(int quantity)
        {
            if (quantity <= 0)
            {
                Console.WriteLine("❌ Количество должно быть больше нуля!");
                return;
            }

            if (quantity <= StockQuantity)
            {
                StockQuantity -= quantity;
                decimal totalPrice = quantity * PricePerUnit;
                Console.WriteLine($"\n✅ Продано {quantity} единиц товара '{Name}'");
                Console.WriteLine($"💰 Сумма продажи: {totalPrice:C}");
                CheckStock();
            }
            else
            {
                Console.WriteLine($"\n❌ Недостаточно товара на складе!");
                Console.WriteLine($"Доступно: {StockQuantity}, запрошено: {quantity}");
            }
        }

        // Метод пополнения склада
        public void Restock(int quantity)
        {
            if (quantity <= 0)
            {
                Console.WriteLine("❌ Количество должно быть больше нуля!");
                return;
            }

            StockQuantity += quantity;
            Console.WriteLine($"✅ Склад пополнен! Добавлено {quantity} единиц.");
            Console.WriteLine($"Новое количество: {StockQuantity}");
        }

        // Проверка остатков товара
        public void CheckStock()
        {
            if (StockQuantity < MinimumStock)
            {
                Console.WriteLine($"⚠️  ВНИМАНИЕ! Товар заканчивается!");
                Console.WriteLine($"   Текущий остаток: {StockQuantity}, минимум: {MinimumStock}");
                Console.WriteLine($"   Необходимо заказать: {MinimumStock - StockQuantity + 10} единиц");
            }
            else if (StockQuantity == 0)
            {
                Console.WriteLine($"🚫 ТОВАР ОТСУТСТВУЕТ НА СКЛАДЕ!");
            }
        }

        public bool IsLowStock()
        {
            return StockQuantity < MinimumStock;
        }
    }

    class Program
    {
        static List<BuildingItem> items = new List<BuildingItem>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║          СТРОИТЕЛЬНЫЙ МАГАЗИН \"МАСТЕР\"             ║");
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
                        AddItem();
                        break;
                    case "2":
                        ShowAllItems();
                        break;
                    case "3":
                        SearchByName();
                        break;
                    case "4":
                        SearchByCategory();
                        break;
                    case "5":
                        SellItem();
                        break;
                    case "6":
                        RestockItem();
                        break;
                    case "7":
                        ShowLowStockItems();
                        break;
                    case "8":
                        RemoveItem();
                        break;
                    case "9":
                        ShowStatistics();
                        break;
                    case "0":
                        Console.WriteLine("\n🔨 Спасибо за работу! До встречи!");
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
            items.Add(new BuildingItem("Дрель электрическая", "Инструмент", 5000, 15, 5));
            items.Add(new BuildingItem("Краска белая 10л", "Отделка", 800, 3, 10));
            items.Add(new BuildingItem("Смеситель для ванной", "Сантехника", 3500, 20, 5));
            items.Add(new BuildingItem("Шуруповёрт аккумуляторный", "Инструмент", 7500, 8, 3));
            items.Add(new BuildingItem("Унитаз напольный", "Сантехника", 12000, 6, 2));
            items.Add(new BuildingItem("Обои виниловые", "Отделка", 450, 2, 15));
            items.Add(new BuildingItem("Молоток 500г", "Инструмент", 600, 25, 10));
        }

        static void ShowMenu()
        {
            Console.WriteLine("╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║          СТРОИТЕЛЬНЫЙ МАГАЗИН \"МАСТЕР\"             ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝");
            Console.WriteLine("\n📋 МЕНЮ:");
            Console.WriteLine("1. ➕ Добавить товар");
            Console.WriteLine("2. 📄 Показать все товары");
            Console.WriteLine("3. 🔍 Поиск по названию");
            Console.WriteLine("4. 🏷  Поиск по категории");
            Console.WriteLine("5. 💰 Продать товар");
            Console.WriteLine("6. 📦 Пополнить склад");
            Console.WriteLine("7. ⚠️  Товары с низким остатком");
            Console.WriteLine("8. 🗑  Удалить товар");
            Console.WriteLine("9. 📊 Статистика склада");
            Console.WriteLine("0. 🚪 Выход");
            Console.Write("\nВыберите действие: ");
        }

        static void AddItem()
        {
            Console.WriteLine("═══ ДОБАВЛЕНИЕ ТОВАРА ═══\n");

            Console.Write("Название товара: ");
            string name = Console.ReadLine();

            Console.Write("Категория (инструмент, отделка, сантехника): ");
            string category = Console.ReadLine();

            Console.Write("Цена за единицу: ");
            decimal price;
            while (!decimal.TryParse(Console.ReadLine(), out price) || price <= 0)
            {
                Console.Write("Неверное значение! Введите цену: ");
            }

            Console.Write("Количество на складе: ");
            int quantity;
            while (!int.TryParse(Console.ReadLine(), out quantity) || quantity < 0)
            {
                Console.Write("Неверное значение! Введите количество: ");
            }

            Console.Write("Минимальный остаток: ");
            int minStock;
            while (!int.TryParse(Console.ReadLine(), out minStock) || minStock < 0)
            {
                Console.Write("Неверное значение! Введите минимальный остаток: ");
            }

            items.Add(new BuildingItem(name, category, price, quantity, minStock));
            Console.WriteLine("\n✅ Товар успешно добавлен на склад!");
        }

        static void ShowAllItems()
        {
            Console.WriteLine("═══ ВСЕ ТОВАРЫ НА СКЛАДЕ ═══\n");

            if (items.Count == 0)
            {
                Console.WriteLine("📭 Склад пуст.");
                return;
            }

            Console.WriteLine($"Всего товаров: {items.Count}");
            Console.WriteLine($"Общая стоимость товаров: {items.Sum(i => i.PricePerUnit * i.StockQuantity):C}\n");

            foreach (var item in items)
            {
                item.DisplayInfo();
            }
        }

        static void SearchByName()
        {
            Console.WriteLine("═══ ПОИСК ПО НАЗВАНИЮ ═══\n");

            Console.Write("Введите название товара (или его часть): ");
            string name = Console.ReadLine();

            var found = items.Where(i => i.Name.ToLower().Contains(name.ToLower())).ToList();

            if (found.Count == 0)
            {
                Console.WriteLine($"\n❌ Товар '{name}' не найден.");
            }
            else
            {
                Console.WriteLine($"\n✅ Найдено товаров: {found.Count}\n");
                foreach (var item in found)
                {
                    item.DisplayInfo();
                }
            }
        }

        static void SearchByCategory()
        {
            Console.WriteLine("═══ ПОИСК ПО КАТЕГОРИИ ═══\n");

            Console.Write("Введите категорию (инструмент, отделка, сантехника): ");
            string category = Console.ReadLine();

            var found = items.Where(i => i.Category.ToLower().Contains(category.ToLower())).ToList();

            if (found.Count == 0)
            {
                Console.WriteLine($"\n❌ Товары категории '{category}' не найдены.");
            }
            else
            {
                Console.WriteLine($"\n✅ Найдено товаров в категории '{category}': {found.Count}");
                decimal totalValue = found.Sum(i => i.PricePerUnit * i.StockQuantity);
                Console.WriteLine($"💰 Общая стоимость: {totalValue:C}\n");

                foreach (var item in found)
                {
                    item.DisplayInfo();
                }
            }
        }

        static void SellItem()
        {
            Console.WriteLine("═══ ПРОДАЖА ТОВАРА ═══\n");

            Console.Write("Введите название товара: ");
            string name = Console.ReadLine();

            var item = items.FirstOrDefault(i => i.Name.ToLower() == name.ToLower());

            if (item == null)
            {
                Console.WriteLine($"\n❌ Товар '{name}' не найден.");
                return;
            }

            Console.WriteLine("\nТекущая информация о товаре:");
            item.DisplayInfo();

            Console.Write($"\nСколько единиц продать? (доступно: {item.StockQuantity}): ");
            int quantity;
            if (!int.TryParse(Console.ReadLine(), out quantity))
            {
                Console.WriteLine("❌ Неверное значение!");
                return;
            }

            item.Sell(quantity);
        }

        static void RestockItem()
        {
            Console.WriteLine("═══ ПОПОЛНЕНИЕ СКЛАДА ═══\n");

            Console.Write("Введите название товара: ");
            string name = Console.ReadLine();

            var item = items.FirstOrDefault(i => i.Name.ToLower() == name.ToLower());

            if (item == null)
            {
                Console.WriteLine($"\n❌ Товар '{name}' не найден.");
                return;
            }

            Console.WriteLine($"\nТекущее количество: {item.StockQuantity}");
            Console.Write("Сколько единиц добавить?: ");

            int quantity;
            if (!int.TryParse(Console.ReadLine(), out quantity))
            {
                Console.WriteLine("❌ Неверное значение!");
                return;
            }

            item.Restock(quantity);
        }

        static void ShowLowStockItems()
        {
            Console.WriteLine("═══ ТОВАРЫ С НИЗКИМ ОСТАТКОМ ═══\n");

            var lowStockItems = items.Where(i => i.IsLowStock()).ToList();

            if (lowStockItems.Count == 0)
            {
                Console.WriteLine("✅ Все товары в достаточном количестве!");
                return;
            }

            Console.WriteLine($"⚠️  Внимание! Найдено товаров с низким остатком: {lowStockItems.Count}\n");

            foreach (var item in lowStockItems)
            {
                item.DisplayInfo();
            }

            // Расчет необходимого заказа
            Console.WriteLine("\n📋 РЕКОМЕНДУЕМЫЙ ЗАКАЗ:");
            decimal totalOrderCost = 0;

            foreach (var item in lowStockItems)
            {
                int needToOrder = item.MinimumStock - item.StockQuantity + 10;
                decimal orderCost = needToOrder * item.PricePerUnit;
                totalOrderCost += orderCost;

                Console.WriteLine($"• {item.Name}: {needToOrder} шт. на сумму {orderCost:C}");
            }

            Console.WriteLine($"\n💰 Общая сумма заказа: {totalOrderCost:C}");
        }

        static void RemoveItem()
        {
            Console.WriteLine("═══ УДАЛЕНИЕ ТОВАРА ═══\n");

            Console.Write("Введите название товара для удаления: ");
            string name = Console.ReadLine();

            var item = items.FirstOrDefault(i => i.Name.ToLower() == name.ToLower());

            if (item == null)
            {
                Console.WriteLine($"\n❌ Товар '{name}' не найден.");
                return;
            }

            Console.WriteLine("\nИнформация о товаре:");
            item.DisplayInfo();

            Console.Write("\nВы уверены, что хотите удалить этот товар? (да/нет): ");
            string confirmation = Console.ReadLine().ToLower();

            if (confirmation == "да" || confirmation == "yes")
            {
                items.Remove(item);
                Console.WriteLine($"\n✅ Товар '{name}' успешно удалён!");
            }
            else
            {
                Console.WriteLine("\n❌ Удаление отменено.");
            }
        }

        static void ShowStatistics()
        {
            Console.WriteLine("═══ СТАТИСТИКА СКЛАДА ═══\n");

            if (items.Count == 0)
            {
                Console.WriteLine("📭 Нет данных для отображения.");
                return;
            }

            // Общая статистика
            Console.WriteLine("📊 ОБЩАЯ ИНФОРМАЦИЯ:");
            Console.WriteLine($"  • Всего наименований: {items.Count}");
            Console.WriteLine($"  • Общее количество товаров: {items.Sum(i => i.StockQuantity)}");
            Console.WriteLine($"  • Общая стоимость склада: {items.Sum(i => i.PricePerUnit * i.StockQuantity):C}");
            Console.WriteLine($"  • Средняя цена товара: {items.Average(i => i.PricePerUnit):C}");

            // Статистика по категориям
            Console.WriteLine("\n🏷  СТАТИСТИКА ПО КАТЕГОРИЯМ:");
            var categoryStats = items.GroupBy(i => i.Category)
                                    .Select(g => new
                                    {
                                        Category = g.Key,
                                        Count = g.Count(),
                                        TotalQuantity = g.Sum(i => i.StockQuantity),
                                        TotalValue = g.Sum(i => i.PricePerUnit * i.StockQuantity)
                                    })
                                    .OrderByDescending(x => x.TotalValue);

            foreach (var stat in categoryStats)
            {
                Console.WriteLine($"\n  📁 {stat.Category}:");
                Console.WriteLine($"     • Наименований: {stat.Count}");
                Console.WriteLine($"     • Всего единиц: {stat.TotalQuantity}");
                Console.WriteLine($"     • Стоимость: {stat.TotalValue:C}");
            }

            // Самые дорогие товары
            Console.WriteLine("\n💎 ТОП-5 САМЫХ ДОРОГИХ ТОВАРОВ:");
            var topExpensive = items.OrderByDescending(i => i.PricePerUnit).Take(5);

            int place = 1;
            foreach (var item in topExpensive)
            {
                Console.WriteLine($"  {place}. {item.Name} - {item.PricePerUnit:C}");
                place++;
            }

            // Товары с критическим остатком
            int criticalCount = items.Count(i => i.StockQuantity == 0);
            int lowStockCount = items.Count(i => i.IsLowStock() && i.StockQuantity > 0);

            Console.WriteLine($"\n⚠️  СОСТОЯНИЕ СКЛАДА:");
            Console.WriteLine($"  • Товары отсутствуют: {criticalCount}");
            Console.WriteLine($"  • Товары с низким остатком: {lowStockCount}");
            Console.WriteLine($"  • Товары в норме: {items.Count - criticalCount - lowStockCount}");
        }
    }
}