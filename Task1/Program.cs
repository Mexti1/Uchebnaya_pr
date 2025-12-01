using System;
using System.Collections.Generic;
using System.Linq;

namespace TouristAgency
{
    public class TouristClient
    {
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Destination { get; set; }
        public DateTime TripDate { get; set; }
        public int NumberOfPeople { get; set; }
        public decimal Price { get; set; }

        public TouristClient(string fullName, string phone, string destination, DateTime tripDate, int numberOfPeople, decimal price)
        {
            FullName = fullName;
            Phone = phone;
            Destination = destination;
            TripDate = tripDate;
            NumberOfPeople = numberOfPeople;
            Price = price;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"\nФИО: {FullName}");
            Console.WriteLine($"Телефон: {Phone}");
            Console.WriteLine($"Направление: {Destination}");
            Console.WriteLine($"Дата поездки: {TripDate.ToShortDateString()}");
            Console.WriteLine($"Количество человек: {NumberOfPeople}");
            Console.WriteLine($"Стоимость: {Price:C}");
            Console.WriteLine(new string('-', 50));
        }
    }

    class Program
    {
        static List<TouristClient> tourists = new List<TouristClient>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║         ТУРИСТИЧЕСКОЕ АГЕНТСТВО \"МЕЧТА\"            ║");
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
                        AddTourist();
                        break;
                    case "2":
                        ShowAllTourists();
                        break;
                    case "3":
                        SearchByPhone();
                        break;
                    case "4":
                        SearchByDestination();
                        break;
                    case "5":
                        CalculateTotalRevenue();
                        break;
                    case "6":
                        ShowUpcomingTrips();
                        break;
                    case "0":
                        Console.WriteLine("\nСпасибо за использование программы! До свидания!");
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
            tourists.Add(new TouristClient("Иванов Иван Иванович", "+7-900-123-45-67", "Турция", new DateTime(2025, 12, 15), 2, 50000));
            tourists.Add(new TouristClient("Петрова Мария Сергеевна", "+7-900-234-56-78", "Египет", new DateTime(2025, 12, 20), 4, 120000));
            tourists.Add(new TouristClient("Сидоров Петр Петрович", "+7-900-345-67-89", "Таиланд", new DateTime(2026, 1, 10), 2, 75000));
            tourists.Add(new TouristClient("Федорова Анна Ивановна", "+7-900-456-78-90", "Турция", new DateTime(2026, 1, 5), 3, 90000));
            tourists.Add(new TouristClient("Козлов Дмитрий Андреевич", "+7-900-567-89-01", "ОАЭ", new DateTime(2025, 12, 25), 2, 110000));
        }

        static void ShowMenu()
        {
            Console.WriteLine("\n╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║         ТУРИСТИЧЕСКОЕ АГЕНТСТВО \"МЕЧТА\"            ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝");
            Console.WriteLine("\n📋 МЕНЮ:");
            Console.WriteLine("1. ➕ Добавить клиента");
            Console.WriteLine("2. 📄 Показать всех клиентов");
            Console.WriteLine("3. 🔍 Поиск по номеру телефона");
            Console.WriteLine("4. 🌍 Поиск по направлению");
            Console.WriteLine("5. 💰 Общая выручка агентства");
            Console.WriteLine("6. 📅 Ближайшие поездки");
            Console.WriteLine("0. 🚪 Выход");
            Console.Write("\nВыберите действие: ");
        }

        static void AddTourist()
        {
            Console.WriteLine("\n═══ ДОБАВЛЕНИЕ НОВОГО КЛИЕНТА ═══\n");

            Console.Write("Введите ФИО: ");
            string name = Console.ReadLine();

            Console.Write("Введите телефон: ");
            string phone = Console.ReadLine();

            Console.Write("Введите направление: ");
            string destination = Console.ReadLine();

            Console.Write("Введите дату поездки (дд.мм.гггг): ");
            DateTime date;
            while (!DateTime.TryParse(Console.ReadLine(), out date))
            {
                Console.Write("Неверный формат! Введите дату (дд.мм.гггг): ");
            }

            Console.Write("Введите количество человек: ");
            int people;
            while (!int.TryParse(Console.ReadLine(), out people) || people <= 0)
            {
                Console.Write("Неверное значение! Введите количество человек: ");
            }

            Console.Write("Введите стоимость: ");
            decimal price;
            while (!decimal.TryParse(Console.ReadLine(), out price) || price <= 0)
            {
                Console.Write("Неверное значение! Введите стоимость: ");
            }

            tourists.Add(new TouristClient(name, phone, destination, date, people, price));
            Console.WriteLine("\n✅ Клиент успешно добавлен!");
        }

        static void ShowAllTourists()
        {
            Console.WriteLine("\n═══ ВСЕ КЛИЕНТЫ АГЕНТСТВА ═══\n");

            if (tourists.Count == 0)
            {
                Console.WriteLine("📭 Список клиентов пуст.");
                return;
            }

            Console.WriteLine($"Всего клиентов: {tourists.Count}\n");

            foreach (var tourist in tourists)
            {
                tourist.DisplayInfo();
            }
        }

        static void SearchByPhone()
        {
            Console.WriteLine("\n═══ ПОИСК ПО НОМЕРУ ТЕЛЕФОНА ═══\n");

            Console.Write("Введите номер телефона (или его часть): ");
            string phone = Console.ReadLine();

            var found = tourists.Where(t => t.Phone.Contains(phone)).ToList();

            if (found.Count == 0)
            {
                Console.WriteLine("\n❌ Клиенты с таким номером не найдены.");
            }
            else
            {
                Console.WriteLine($"\n✅ Найдено клиентов: {found.Count}\n");
                foreach (var tourist in found)
                {
                    tourist.DisplayInfo();
                }
            }
        }

        static void SearchByDestination()
        {
            Console.WriteLine("\n═══ ПОИСК ПО НАПРАВЛЕНИЮ ═══\n");

            Console.Write("Введите направление: ");
            string destination = Console.ReadLine();

            var found = tourists.Where(t => t.Destination.ToLower().Contains(destination.ToLower())).ToList();

            if (found.Count == 0)
            {
                Console.WriteLine($"\n❌ Клиенты, едущие в {destination}, не найдены.");
            }
            else
            {
                Console.WriteLine($"\n✅ Найдено поездок в {destination}: {found.Count}\n");
                int totalPeople = found.Sum(t => t.NumberOfPeople);
                Console.WriteLine($"👥 Всего туристов: {totalPeople} человек\n");

                foreach (var tourist in found)
                {
                    tourist.DisplayInfo();
                }
            }
        }

        static void CalculateTotalRevenue()
        {
            Console.WriteLine("\n═══ ФИНАНСОВАЯ СТАТИСТИКА ═══\n");

            if (tourists.Count == 0)
            {
                Console.WriteLine("📭 Нет данных для расчета.");
                return;
            }

            decimal totalRevenue = tourists.Sum(t => t.Price);
            int totalPeople = tourists.Sum(t => t.NumberOfPeople);
            decimal averagePrice = tourists.Average(t => t.Price);

            Console.WriteLine($"💰 Общая выручка агентства: {totalRevenue:C}");
            Console.WriteLine($"📊 Количество клиентов: {tourists.Count}");
            Console.WriteLine($"👥 Всего туристов: {totalPeople}");
            Console.WriteLine($"📈 Средняя стоимость путевки: {averagePrice:C}");

            // Самое популярное направление
            var popularDestination = tourists.GroupBy(t => t.Destination)
                                             .OrderByDescending(g => g.Count())
                                             .FirstOrDefault();

            if (popularDestination != null)
            {
                Console.WriteLine($"\n🌟 Самое популярное направление: {popularDestination.Key} ({popularDestination.Count()} поездок)");
            }
        }

        static void ShowUpcomingTrips()
        {
            Console.WriteLine("\n═══ БЛИЖАЙШИЕ ПОЕЗДКИ ═══\n");

            var upcomingTrips = tourists.Where(t => t.TripDate >= DateTime.Now)
                                        .OrderBy(t => t.TripDate)
                                        .ToList();

            if (upcomingTrips.Count == 0)
            {
                Console.WriteLine("📭 Нет запланированных поездок.");
                return;
            }

            Console.WriteLine($"✈ Найдено поездок: {upcomingTrips.Count}\n");

            foreach (var trip in upcomingTrips)
            {
                int daysUntilTrip = (trip.TripDate - DateTime.Now).Days;
                Console.WriteLine($"⏰ Осталось дней: {daysUntilTrip}");
                trip.DisplayInfo();
            }
        }
    }
}