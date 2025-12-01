using System;
using System.Collections.Generic;
using System.Linq;

namespace AnimalShelter
{
    public class ShelterAnimal
    {
        public string Nickname { get; set; }
        public string Species { get; set; }
        public int Age { get; set; }
        public bool HasVaccinations { get; set; }
        public DateTime ArrivalDate { get; set; }
        public string Status { get; set; }

        public ShelterAnimal(string nickname, string species, int age, bool hasVaccinations, DateTime arrivalDate)
        {
            Nickname = nickname;
            Species = species;
            Age = age;
            HasVaccinations = hasVaccinations;
            ArrivalDate = arrivalDate;
            Status = "в приюте";
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"\n🐾 Кличка: {Nickname}");
            Console.WriteLine($"🦁 Вид: {Species}");
            Console.WriteLine($"📅 Возраст: {Age} {GetAgeWord(Age)}");
            Console.WriteLine($"💉 Прививки: {(HasVaccinations ? "✅ Есть" : "❌ Нет")}");
            Console.WriteLine($"📆 Дата поступления: {ArrivalDate.ToShortDateString()}");
            Console.WriteLine($"📍 Статус: {(Status == "в приюте" ? "🏠 В приюте" : "❤️ Забрали домой")}");

            if (Status == "в приюте")
            {
                int daysInShelter = (DateTime.Now - ArrivalDate).Days;
                Console.WriteLine($"⏰ Дней в приюте: {daysInShelter}");
            }

            Console.WriteLine(new string('-', 50));
        }

        private string GetAgeWord(int age)
        {
            if (age % 10 == 1 && age % 100 != 11)
                return "год";
            else if ((age % 10 >= 2 && age % 10 <= 4) && (age % 100 < 10 || age % 100 >= 20))
                return "года";
            else
                return "лет";
        }

        // Метод для изменения статуса на "забрали домой"
        public void Adopt()
        {
            if (Status == "забрали домой")
            {
                Console.WriteLine($"\n❌ {Nickname} уже нашёл(ла) дом!");
                return;
            }

            Status = "забрали домой";
            int daysInShelter = (DateTime.Now - ArrivalDate).Days;
            Console.WriteLine($"\n🎉 Отличная новость! {Nickname} нашёл(ла) любящий дом!");
            Console.WriteLine($"❤️ Животное провело в приюте {daysInShelter} дней.");
        }

        public void Vaccinate()
        {
            if (HasVaccinations)
            {
                Console.WriteLine($"\n✅ {Nickname} уже привит(а)!");
                return;
            }

            HasVaccinations = true;
            Console.WriteLine($"\n💉 {Nickname} успешно привит(а)!");
        }

        public bool IsInShelter()
        {
            return Status == "в приюте";
        }
    }

    class Program
    {
        static List<ShelterAnimal> animals = new List<ShelterAnimal>();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║        ПРИЮТ ДЛЯ БЕЗДОМНЫХ ЖИВОТНЫХ \"НАДЕЖДА\"      ║");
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
                        AddAnimal();
                        break;
                    case "2":
                        ShowAllAnimals();
                        break;
                    case "3":
                        ShowAnimalsInShelter();
                        break;
                    case "4":
                        ShowAdoptedAnimals();
                        break;
                    case "5":
                        ShowAnimalsWithoutVaccinations();
                        break;
                    case "6":
                        SearchByNickname();
                        break;
                    case "7":
                        SearchBySpecies();
                        break;
                    case "8":
                        AdoptAnimal();
                        break;
                    case "9":
                        VaccinateAnimal();
                        break;
                    case "10":
                        ShowStatistics();
                        break;
                    case "0":
                        Console.WriteLine("\n🐾 Спасибо за заботу о животных! До встречи!");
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
            animals.Add(new ShelterAnimal("Барсик", "Кот", 2, true, new DateTime(2025, 10, 1)));
            animals.Add(new ShelterAnimal("Шарик", "Собака", 5, false, new DateTime(2025, 11, 15)));
            animals.Add(new ShelterAnimal("Мурка", "Кошка", 1, true, new DateTime(2025, 11, 20)));
            animals.Add(new ShelterAnimal("Рекс", "Собака", 3, true, new DateTime(2025, 9, 10)));
            animals.Add(new ShelterAnimal("Дымка", "Кошка", 4, false, new DateTime(2025, 10, 25)));
            animals.Add(new ShelterAnimal("Бобик", "Собака", 7, true, new DateTime(2025, 8, 5)));

            // Несколько животных уже нашли дом
            animals[0].Adopt();
            animals[3].Adopt();
        }

        static void ShowMenu()
        {
            Console.WriteLine("╔════════════════════════════════════════════════════╗");
            Console.WriteLine("║        ПРИЮТ ДЛЯ БЕЗДОМНЫХ ЖИВОТНЫХ \"НАДЕЖДА\"      ║");
            Console.WriteLine("╚════════════════════════════════════════════════════╝");
            Console.WriteLine("\n📋 МЕНЮ:");
            Console.WriteLine("1.  ➕ Добавить животное");
            Console.WriteLine("2.  📄 Показать всех животных");
            Console.WriteLine("3.  🏠 Животные в приюте");
            Console.WriteLine("4.  ❤️  Пристроенные животные");
            Console.WriteLine("5.  💉 Животные без прививок");
            Console.WriteLine("6.  🔍 Поиск по кличке");
            Console.WriteLine("7.  🦁 Поиск по виду");
            Console.WriteLine("8.  🏡 Отметить \"забрали домой\"");
            Console.WriteLine("9.  💉 Привить животное");
            Console.WriteLine("10. 📊 Статистика приюта");
            Console.WriteLine("0.  🚪 Выход");
            Console.Write("\nВыберите действие: ");
        }

        static void AddAnimal()
        {
            Console.WriteLine("═══ РЕГИСТРАЦИЯ НОВОГО ЖИВОТНОГО ═══\n");

            Console.Write("Кличка: ");
            string nickname = Console.ReadLine();

            Console.Write("Вид (кот, кошка, собака, другое): ");
            string species = Console.ReadLine();

            Console.Write("Возраст (лет): ");
            int age;
            while (!int.TryParse(Console.ReadLine(), out age) || age < 0 || age > 30)
            {
                Console.Write("Неверное значение! Введите возраст (0-30): ");
            }

            Console.Write("Есть прививки? (да/нет): ");
            bool hasVaccinations = Console.ReadLine().ToLower() == "да";

            Console.Write("Дата поступления (дд.мм.гггг) или Enter для сегодня: ");
            string dateInput = Console.ReadLine();
            DateTime arrivalDate = string.IsNullOrWhiteSpace(dateInput) ? DateTime.Now : DateTime.Parse(dateInput);

            animals.Add(new ShelterAnimal(nickname, species, age, hasVaccinations, arrivalDate));
            Console.WriteLine($"\n✅ Животное '{nickname}' успешно добавлено в приют!");
        }

        static void ShowAllAnimals()
        {
            Console.WriteLine("═══ ВСЕ ЖИВОТНЫЕ ═══\n");

            if (animals.Count == 0)
            {
                Console.WriteLine("📭 В базе нет животных.");
                return;
            }

            Console.WriteLine($"Всего животных в базе: {animals.Count}");
            Console.WriteLine($"В приюте: {animals.Count(a => a.IsInShelter())}");
            Console.WriteLine($"Пристроено: {animals.Count(a => !a.IsInShelter())}\n");

            foreach (var animal in animals)
            {
                animal.DisplayInfo();
            }
        }

        static void ShowAnimalsInShelter()
        {
            Console.WriteLine("═══ ЖИВОТНЫЕ В ПРИЮТЕ ═══\n");

            var inShelter = animals.Where(a => a.IsInShelter()).ToList();

            if (inShelter.Count == 0)
            {
                Console.WriteLine("🎉 В приюте нет животных! Все нашли дом!");
                return;
            }

            Console.WriteLine($"🏠 Животных в приюте: {inShelter.Count}\n");

            foreach (var animal in inShelter)
            {
                animal.DisplayInfo();
            }
        }

        static void ShowAdoptedAnimals()
        {
            Console.WriteLine("═══ ПРИСТРОЕННЫЕ ЖИВОТНЫЕ ═══\n");

            var adopted = animals.Where(a => !a.IsInShelter()).ToList();

            if (adopted.Count == 0)
            {
                Console.WriteLine("📭 Пока никого не пристроили.");
                return;
            }

            Console.WriteLine($"❤️ Животных нашли дом: {adopted.Count}\n");

            foreach (var animal in adopted)
            {
                animal.DisplayInfo();
            }
        }

        static void ShowAnimalsWithoutVaccinations()
        {
            Console.WriteLine("═══ ЖИВОТНЫЕ БЕЗ ПРИВИВОК ═══\n");

            var unvaccinated = animals.Where(a => !a.HasVaccinations && a.IsInShelter()).ToList();

            if (unvaccinated.Count == 0)
            {
                Console.WriteLine("✅ Все животные в приюте привиты!");
                return;
            }

            Console.WriteLine($"⚠️ Животных без прививок: {unvaccinated.Count}");
            Console.WriteLine("Необходимо провести вакцинацию!\n");

            foreach (var animal in unvaccinated)
            {
                animal.DisplayInfo();
            }
        }

        static void SearchByNickname()
        {
            Console.WriteLine("═══ ПОИСК ПО КЛИЧКЕ ═══\n");

            Console.Write("Введите кличку: ");
            string nickname = Console.ReadLine();

            var found = animals.Where(a => a.Nickname.ToLower().Contains(nickname.ToLower())).ToList();

            if (found.Count == 0)
            {
                Console.WriteLine($"\n❌ Животное с кличкой '{nickname}' не найдено.");
            }
            else
            {
                Console.WriteLine($"\n✅ Найдено животных: {found.Count}\n");
                foreach (var animal in found)
                {
                    animal.DisplayInfo();
                }
            }
        }

        static void SearchBySpecies()
        {
            Console.WriteLine("═══ ПОИСК ПО ВИДУ ═══\n");

            Console.Write("Введите вид (кот, кошка, собака): ");
            string species = Console.ReadLine();

            var found = animals.Where(a => a.Species.ToLower().Contains(species.ToLower())).ToList();

            if (found.Count == 0)
            {
                Console.WriteLine($"\n❌ Животные вида '{species}' не найдены.");
            }
            else
            {
                Console.WriteLine($"\n✅ Найдено животных ({species}): {found.Count}");
                Console.WriteLine($"В приюте: {found.Count(a => a.IsInShelter())}");
                Console.WriteLine($"Пристроено: {found.Count(a => !a.IsInShelter())}\n");

                foreach (var animal in found)
                {
                    animal.DisplayInfo();
                }
            }
        }

        static void AdoptAnimal()
        {
            Console.WriteLine("═══ ПРИСТРОЙСТВО ЖИВОТНОГО ═══\n");

            Console.Write("Введите кличку животного: ");
            string nickname = Console.ReadLine();

            var animal = animals.FirstOrDefault(a => a.Nickname.ToLower() == nickname.ToLower());

            if (animal == null)
            {
                Console.WriteLine($"\n❌ Животное с кличкой '{nickname}' не найдено.");
                return;
            }

            Console.WriteLine("\nИнформация о животном:");
            animal.DisplayInfo();

            if (!animal.IsInShelter())
            {
                return;
            }

            Console.Write("\nПодтвердите пристройство (да/нет): ");
            string confirmation = Console.ReadLine().ToLower();

            if (confirmation == "да" || confirmation == "yes")
            {
                animal.Adopt();
            }
            else
            {
                Console.WriteLine("\n❌ Операция отменена.");
            }
        }

        static void VaccinateAnimal()
        {
            Console.WriteLine("═══ ВАКЦИНАЦИЯ ЖИВОТНОГО ═══\n");

            Console.Write("Введите кличку животного: ");
            string nickname = Console.ReadLine();

            var animal = animals.FirstOrDefault(a => a.Nickname.ToLower() == nickname.ToLower());

            if (animal == null)
            {
                Console.WriteLine($"\n❌ Животное с кличкой '{nickname}' не найдено.");
                return;
            }

            if (!animal.IsInShelter())
            {
                Console.WriteLine($"\n❌ {nickname} уже не в приюте!");
                return;
            }

            animal.Vaccinate();
        }

        static void ShowStatistics()
        {
            Console.WriteLine("═══ СТАТИСТИКА ПРИЮТА ═══\n");

            if (animals.Count == 0)
            {
                Console.WriteLine("📭 Нет данных для отображения.");
                return;
            }

            // Общая статистика
            int inShelter = animals.Count(a => a.IsInShelter());
            int adopted = animals.Count(a => !a.IsInShelter());

            Console.WriteLine("📊 ОБЩАЯ ИНФОРМАЦИЯ:");
            Console.WriteLine($"  • Всего животных в базе: {animals.Count}");
            Console.WriteLine($"  • 🏠 В приюте сейчас: {inShelter}");
            Console.WriteLine($"  • ❤️ Пристроено: {adopted}");

            if (animals.Count > 0)
            {
                double adoptionRate = (adopted * 100.0) / animals.Count;
                Console.WriteLine($"  • 📈 Процент пристройства: {adoptionRate:F1}%");
            }

            // Статистика по прививкам
            int vaccinated = animals.Count(a => a.HasVaccinations && a.IsInShelter());
            int unvaccinated = animals.Count(a => !a.HasVaccinations && a.IsInShelter());

            Console.WriteLine($"\n💉 ВАКЦИНАЦИЯ (животные в приюте):");
            Console.WriteLine($"  • ✅ Привиты: {vaccinated}");
            Console.WriteLine($"  • ❌ Не привиты: {unvaccinated}");

            // Статистика по видам
            Console.WriteLine($"\n🦁 СТАТИСТИКА ПО ВИДАМ:");
            var speciesStats = animals.GroupBy(a => a.Species)
                                     .Select(g => new
                                     {
                                         Species = g.Key,
                                         Total = g.Count(),
                                         InShelter = g.Count(a => a.IsInShelter()),
                                         Adopted = g.Count(a => !a.IsInShelter())
                                     })
                                     .OrderByDescending(x => x.Total);

            foreach (var stat in speciesStats)
            {
                Console.WriteLine($"\n  {stat.Species}:");
                Console.WriteLine($"     • Всего: {stat.Total}");
                Console.WriteLine($"     • В приюте: {stat.InShelter}");
                Console.WriteLine($"     • Пристроено: {stat.Adopted}");
            }

            // Средний возраст
            if (inShelter > 0)
            {
                double avgAge = animals.Where(a => a.IsInShelter()).Average(a => a.Age);
                Console.WriteLine($"\n📅 Средний возраст животных в приюте: {avgAge:F1} лет");
            }

            // Самое долгое пребывание
            var longestStay = animals.Where(a => a.IsInShelter())
                                    .OrderBy(a => a.ArrivalDate)
                                    .FirstOrDefault();

            if (longestStay != null)
            {
                int daysInShelter = (DateTime.Now - longestStay.ArrivalDate).Days;
                Console.WriteLine($"\n⏰ Дольше всех в приюте: {longestStay.Nickname} ({daysInShelter} дней)");
            }

            // Последние пристройства
            var recentAdoptions = animals.Where(a => !a.IsInShelter())
                                        .OrderByDescending(a => a.ArrivalDate)
                                        .Take(3)
                                        .ToList();

            if (recentAdoptions.Count > 0)
            {
                Console.WriteLine($"\n🏆 ПОСЛЕДНИЕ ПРИСТРОЙСТВА:");
                foreach (var animal in recentAdoptions)
                {
                    Console.WriteLine($"  • {animal.Nickname} ({animal.Species})");
                }
            }
        }
    }
}