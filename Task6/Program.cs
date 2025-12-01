using System;
using System.Collections.Generic;
using System.Linq;

namespace TaxiPark
{
    public class TaxiCar
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public int Year { get; set; }
        public int Mileage { get; set; }
        public string Status { get; set; }
        public string Driver { get; set; }

        public TaxiCar(string brand, string model, int year, int mileage, string driver)
        {
            Brand = brand;
            Model = model;
            Year = year;
            Mileage = mileage;
            Status = "в работе";
            Driver = driver;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"\n🚖 Марка: {Brand}");
            Console.WriteLine($"🚗 Модель: {Model}");
            Console.WriteLine($"📅 Год выпуска: {Year}");
            Console.WriteLine($"🛣  Пробег: {Mileage:N0} км");
            Console.WriteLine($"⚙️  Статус: {(Status == "в работе" ? "✅ В работе" : "🔧 На ремонте")}");
            Console.WriteLine($"👤 Водитель: {Driver}");

            int carAge = DateTime.Now.Year - Year;
            Console.WriteLine($"🕐 Возраст автомобиля: {carAge} {GetYearWord(carAge)}");

            if (Mileage > 200000)
            {
                Console.WriteLine("⚠️ Высокий пробег! Требуется техническое обслуживание.");
            }

            Console.WriteLine(new string('-', 50));
        }

        private string GetYearWord(int years)
        {
            if (years % 10 == 1 && years % 100 != 11)
                return "год";
            else if ((years % 10 >= 2 && years % 10 <= 4) && (years % 100 < 10 || years % 100 >= 20))
                return "года";
            else
                return "лет";
        }

        // Метод для изменения статуса
        public void SetStatus(string newStatus)
        {
            if (newStatus.ToLower() != "в работе" && newStatus.ToLower() != "на ремонте")
            {
                Console.WriteLine("❌ Неверный статус! Используйте 'в работе' или 'на ремонте'.");
                return;
            }

            string oldStatus = Status;
            Status = newStatus.ToLower();

            if (oldStatus == Status)
            {
                Console.WriteLine($"\n✅ Автомобиль {Brand} {Model} уже имеет статус '{Status}'.");
            }
            else
            {
                Console.WriteLine($"\n✅ Статус автомобиля {Brand} {Model} изменён:");
                Console.WriteLine($"   {oldStatus} → {Status}");
            }
        }

        // Метод для обновления пробега
        public void UpdateMileage(int additionalKm)
        {
            if (additionalKm <= 0)
            {
                Console.WriteLine("❌ Количество километров должно быть положительным!");
                return;
            }

            int oldMileage = Mileage;
            Mileage += additionalKm;

            Console.WriteLine($"\n✅ Пробег автомобиля {Brand} {Model} обновлён:");
            Console.WriteLine($"   Было: {oldMileage:N0} км");
            Console.WriteLine($"   Добавлено: {additionalKm:N0} км");
            Console.WriteLine($"   Стало: {Mileage:N0} км");

            if (Mileage > 200000)
            {
                Console.WriteLine("\n⚠️ Внимание! Пробег превысил 200 000 км!");
                Console.WriteLine("   Рекомендуется провести полное техническое обслуживание.");
            }
        }

        public bool IsWorking()
        {
            return Status == "в работе";
        }

        public string GetFullName()
        {
            return $"{Brand} {Model}";
        }
    }

    class Program
    {
        static List<TaxiCar> cars = new List<TaxiCar>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║              ТАКСОПАРК \"БЫСТРОЕ ТАКСИ\"             ║");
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
                        AddCar();
                        break;
                    case "2":
                        ShowAllCars();
                        break;
                    case "3":
                        ShowWorkingCars();
                        break;
                    case "4":
                        ShowCarsInRepair();
                        break;
                    case "5":
                        ChangeCarStatus();
                        break;
                    case "6":
                        UpdateCarMileage();
                        break;
                    case "7":
                        SearchByDriver();
                        break;
                    case "8":
                        SearchByCar();
                        break;
                    case "9":
                        ShowHighMileageCars();
                        break;
                    case "10":
                        ShowStatistics();
                        break;
                    case "0":
                        Console.WriteLine("\n🚖 Спасибо за работу! Хороших поездок!");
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
            cars.Add(new TaxiCar("Toyota", "Camry", 2020, 120000, "Смирнов Алексей Викторович"));
            cars.Add(new TaxiCar("Hyundai", "Solaris", 2019, 150000, "Кузнецов Владимир Иванович"));
            cars.Add(new TaxiCar("Kia", "Rio", 2021, 80000, "Морозов Дмитрий Петрович"));
            cars.Add(new TaxiCar("Volkswagen", "Polo", 2018, 180000, "Петров Сергей Александрович"));
            cars.Add(new TaxiCar("Skoda", "Rapid", 2020, 95000, "Иванов Игорь Николаевич"));
            cars.Add(new TaxiCar("Renault", "Logan", 2017, 220000, "Федоров Андрей Дмитриевич"));

            // Несколько машин на ремонте
            cars[1].SetStatus("на ремонте");
            cars[5].SetStatus("на ремонте");
        }

        static void ShowMenu()
        {
            Console.WriteLine("╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║              ТАКСОПАРК \"БЫСТРОЕ ТАКСИ\"             ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝");
            Console.WriteLine("\n📋 МЕНЮ:");
            Console.WriteLine("1.  ➕ Добавить автомобиль");
            Console.WriteLine("2.  📄 Показать все автомобили");
            Console.WriteLine("3.  ✅ Автомобили в работе");
            Console.WriteLine("4.  🔧 Автомобили на ремонте");
            Console.WriteLine("5.  ⚙️  Изменить статус автомобиля");
            Console.WriteLine("6.  🛣  Обновить пробег");
            Console.WriteLine("7.  👤 Поиск по водителю");
            Console.WriteLine("8.  🚗 Поиск по автомобилю");
            Console.WriteLine("9.  ⚠️  Автомобили с большим пробегом");
            Console.WriteLine("10. 📊 Статистика таксопарка");
            Console.WriteLine("0.  🚪 Выход");
            Console.Write("\nВыберите действие: ");
        }

        static void AddCar()
        {
            Console.WriteLine("═══ ДОБАВЛЕНИЕ АВТОМОБИЛЯ ═══\n");

            Console.Write("Марка: ");
            string brand = Console.ReadLine();

            Console.Write("Модель: ");
            string model = Console.ReadLine();

            Console.Write("Год выпуска: ");
            int year;
            while (!int.TryParse(Console.ReadLine(), out year) || year < 1990 || year > DateTime.Now.Year)
            {
                Console.Write($"Неверное значение! Введите год (1990-{DateTime.Now.Year}): ");
            }

            Console.Write("Пробег (км): ");
            int mileage;
            while (!int.TryParse(Console.ReadLine(), out mileage) || mileage < 0)
            {
                Console.Write("Неверное значение! Введите пробег: ");
            }

            Console.Write("ФИО водителя: ");
            string driver = Console.ReadLine();

            cars.Add(new TaxiCar(brand, model, year, mileage, driver));
            Console.WriteLine($"\n✅ Автомобиль {brand} {model} успешно добавлен в таксопарк!");
        }

        static void ShowAllCars()
        {
            Console.WriteLine("═══ ВСЕ АВТОМОБИЛИ ТАКСОПАРКА ═══\n");

            if (cars.Count == 0)
            {
                Console.WriteLine("📭 В таксопарке нет автомобилей.");
                return;
            }

            Console.WriteLine($"Всего автомобилей: {cars.Count}");
            Console.WriteLine($"В работе: {cars.Count(c => c.IsWorking())}");
            Console.WriteLine($"На ремонте: {cars.Count(c => !c.IsWorking())}\n");

            foreach (var car in cars)
            {
                car.DisplayInfo();
            }
        }

        static void ShowWorkingCars()
        {
            Console.WriteLine("═══ АВТОМОБИЛИ В РАБОТЕ ═══\n");

            var workingCars = cars.Where(c => c.IsWorking()).ToList();

            if (workingCars.Count == 0)
            {
                Console.WriteLine("❌ Нет автомобилей в работе!");
                return;
            }

            Console.WriteLine($"✅ Автомобилей в работе: {workingCars.Count}\n");

            foreach (var car in workingCars)
            {
                car.DisplayInfo();
            }
        }

        static void ShowCarsInRepair()
        {
            Console.WriteLine("═══ АВТОМОБИЛИ НА РЕМОНТЕ ═══\n");

            var repairCars = cars.Where(c => !c.IsWorking()).ToList();

            if (repairCars.Count == 0)
            {
                Console.WriteLine("✅ Все автомобили в работе!");
                return;
            }

            Console.WriteLine($"🔧 Автомобилей на ремонте: {repairCars.Count}\n");

            foreach (var car in repairCars)
            {
                car.DisplayInfo();
            }
        }

        static void ChangeCarStatus()
        {
            Console.WriteLine("═══ ИЗМЕНЕНИЕ СТАТУСА АВТОМОБИЛЯ ═══\n");

            Console.Write("Введите марку и модель автомобиля: ");
            string query = Console.ReadLine();

            var foundCars = cars.Where(c => c.GetFullName().ToLower().Contains(query.ToLower())).ToList();

            if (foundCars.Count == 0)
            {
                Console.WriteLine($"\n❌ Автомобиль не найден.");
                return;
            }

            if (foundCars.Count > 1)
            {
                Console.WriteLine($"\n⚠️ Найдено несколько автомобилей:");
                for (int i = 0; i < foundCars.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {foundCars[i].GetFullName()} ({foundCars[i].Driver})");
                }

                Console.Write("\nВыберите номер автомобиля: ");
                if (!int.TryParse(Console.ReadLine(), out int choice) || choice < 1 || choice > foundCars.Count)
                {
                    Console.WriteLine("❌ Неверный выбор!");
                    return;
                }

                var car = foundCars[choice - 1];
                ChangeStatus(car);
            }
            else
            {
                ChangeStatus(foundCars[0]);
            }
        }

        static void ChangeStatus(TaxiCar car)
        {
            Console.WriteLine($"\nТекущий статус: {car.Status}");
            Console.WriteLine("\n1. В работе");
            Console.WriteLine("2. На ремонте");
            Console.Write("\nВыберите новый статус: ");

            string choice = Console.ReadLine();
            string newStatus = choice == "1" ? "в работе" : "на ремонте";

            car.SetStatus(newStatus);
        }

        static void UpdateCarMileage()
        {
            Console.WriteLine("═══ ОБНОВЛЕНИЕ ПРОБЕГА ═══\n");

            Console.Write("Введите марку и модель автомобиля: ");
            string query = Console.ReadLine();

            var car = cars.FirstOrDefault(c => c.GetFullName().ToLower().Contains(query.ToLower()));

            if (car == null)
            {
                Console.WriteLine($"\n❌ Автомобиль не найден.");
                return;
            }

            Console.WriteLine($"\nТекущий пробег: {car.Mileage:N0} км");
            Console.Write("Сколько километров добавить?: ");

            int additionalKm;
            if (!int.TryParse(Console.ReadLine(), out additionalKm))
            {
                Console.WriteLine("❌ Неверное значение!");
                return;
            }

            car.UpdateMileage(additionalKm);
        }

        static void SearchByDriver()
        {
            Console.WriteLine("═══ ПОИСК ПО ВОДИТЕЛЮ ═══\n");

            Console.Write("Введите ФИО водителя (или его часть): ");
            string driver = Console.ReadLine();

            var found = cars.Where(c => c.Driver.ToLower().Contains(driver.ToLower())).ToList();

            if (found.Count == 0)
            {
                Console.WriteLine($"\n❌ Водитель '{driver}' не найден.");
            }
            else
            {
                Console.WriteLine($"\n✅ Найдено автомобилей: {found.Count}\n");
                foreach (var car in found)
                {
                    car.DisplayInfo();
                }
            }
        }

        static void SearchByCar()
        {
            Console.WriteLine("═══ ПОИСК ПО АВТОМОБИЛЮ ═══\n");

            Console.Write("Введите марку или модель: ");
            string query = Console.ReadLine();

            var found = cars.Where(c =>
                c.Brand.ToLower().Contains(query.ToLower()) ||
                c.Model.ToLower().Contains(query.ToLower())).ToList();

            if (found.Count == 0)
            {
                Console.WriteLine($"\n❌ Автомобили не найдены.");
            }
            else
            {
                Console.WriteLine($"\n✅ Найдено автомобилей: {found.Count}\n");
                foreach (var car in found)
                {
                    car.DisplayInfo();
                }
            }
        }

        static void ShowHighMileageCars()
        {
            Console.WriteLine("═══ АВТОМОБИЛИ С БОЛЬШИМ ПРОБЕГОМ ═══\n");

            var highMileageCars = cars.Where(c => c.Mileage > 150000)
                                     .OrderByDescending(c => c.Mileage)
                                     .ToList();

            if (highMileageCars.Count == 0)
            {
                Console.WriteLine("✅ Нет автомобилей с пробегом более 150 000 км!");
                return;
            }

            Console.WriteLine($"⚠️ Автомобилей с пробегом > 150 000 км: {highMileageCars.Count}");
            Console.WriteLine("Рекомендуется провести техническое обслуживание!\n");

            foreach (var car in highMileageCars)
            {
                car.DisplayInfo();
            }
        }

        static void ShowStatistics()
        {
            Console.WriteLine("═══ СТАТИСТИКА ТАКСОПАРКА ═══\n");

            if (cars.Count == 0)
            {
                Console.WriteLine("📭 Нет данных для отображения.");
                return;
            }

            // Общая статистика
            int working = cars.Count(c => c.IsWorking());
            int inRepair = cars.Count(c => !c.IsWorking());

            Console.WriteLine("📊 ОБЩАЯ ИНФОРМАЦИЯ:");
            Console.WriteLine($"  • Всего автомобилей: {cars.Count}");
            Console.WriteLine($"  • ✅ В работе: {working}");
            Console.WriteLine($"  • 🔧 На ремонте: {inRepair}");

            if (cars.Count > 0)
            {
                double workingPercentage = (working * 100.0) / cars.Count;
                Console.WriteLine($"  • 📈 Коэффициент использования: {workingPercentage:F1}%");
            }

            // Статистика по пробегу
            int totalMileage = cars.Sum(c => c.Mileage);
            double avgMileage = cars.Average(c => c.Mileage);

            Console.WriteLine($"\n🛣  СТАТИСТИКА ПО ПРОБЕГУ:");
            Console.WriteLine($"  • Общий пробег парка: {totalMileage:N0} км");
            Console.WriteLine($"  • Средний пробег: {avgMileage:N0} км");

            var minMileageCar = cars.OrderBy(c => c.Mileage).First();
            var maxMileageCar = cars.OrderByDescending(c => c.Mileage).First();

            Console.WriteLine($"  • Минимальный пробег: {minMileageCar.GetFullName()} - {minMileageCar.Mileage:N0} км");
            Console.WriteLine($"  • Максимальный пробег: {maxMileageCar.GetFullName()} - {maxMileageCar.Mileage:N0} км");

            // Распределение по пробегу
            int lowMileage = cars.Count(c => c.Mileage < 100000);
            int mediumMileage = cars.Count(c => c.Mileage >= 100000 && c.Mileage < 150000);
            int highMileage = cars.Count(c => c.Mileage >= 150000);

            Console.WriteLine($"\n📊 РАСПРЕДЕЛЕНИЕ ПО ПРОБЕГУ:");
            Console.WriteLine($"  • < 100 000 км: {lowMileage} автомобилей");
            Console.WriteLine($"  • 100 000 - 150 000 км: {mediumMileage} автомобилей");
            Console.WriteLine($"  • > 150 000 км: {highMileage} автомобилей");

            // Статистика по возрасту
            int currentYear = DateTime.Now.Year;
            double avgAge = cars.Average(c => currentYear - c.Year);
            var newestCar = cars.OrderByDescending(c => c.Year).First();
            var oldestCar = cars.OrderBy(c => c.Year).First();

            Console.WriteLine($"\n📅 СТАТИСТИКА ПО ВОЗРАСТУ:");
            Console.WriteLine($"  • Средний возраст автомобилей: {avgAge:F1} лет");
            Console.WriteLine($"  • Самый новый: {newestCar.GetFullName()} ({newestCar.Year} год)");
            Console.WriteLine($"  • Самый старый: {oldestCar.GetFullName()} ({oldestCar.Year} год)");

            // Статистика по маркам
            Console.WriteLine($"\n🚗 ТОП-5 МАРОК:");
            var brandStats = cars.GroupBy(c => c.Brand)
                                .Select(g => new { Brand = g.Key, Count = g.Count() })
                                .OrderByDescending(x => x.Count)
                                .Take(5);

            int place = 1;
            foreach (var stat in brandStats)
            {
                Console.WriteLine($"  {place}. {stat.Brand}: {stat.Count} автомобилей");
                place++;
            }

            // Водители
            Console.WriteLine($"\n👥 ВОДИТЕЛИ:");
            Console.WriteLine($"  • Всего водителей: {cars.Select(c => c.Driver).Distinct().Count()}");

            var driversWithMultipleCars = cars.GroupBy(c => c.Driver)
                                             .Where(g => g.Count() > 1)
                                             .Select(g => new { Driver = g.Key, Count = g.Count() })
                                             .ToList();

            if (driversWithMultipleCars.Any())
            {
                Console.WriteLine($"  • Водителей с несколькими машинами: {driversWithMultipleCars.Count}");
            }
        }
    }
}