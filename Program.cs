using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    private static List<MagicalCreature> creatures = new List<MagicalCreature>();
    private static int maxCreatures = 0;

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        InitializeProgram();
        ShowMainMenu();
    }

    static void InitializeProgram()
    {
        Console.WriteLine("=== Система Керування Магічними Істотами ===");
        Console.WriteLine("Ласкаво просимо до Світу Магії!\n");

        maxCreatures = ReadPositiveInteger("Введіть максимальну кількість істот для керування (N > 0): ",
            "Некоректне введення! Будь ласка, введіть ціле додатне число.");

        Console.WriteLine($"Максимальна кількість істот встановлена: {maxCreatures}");
    }

    static void ShowMainMenu()
    {
        while (true)
        {
            Console.WriteLine("\n=== ГОЛОВНЕ МЕНЮ ===");
            Console.WriteLine("1 - Додати магічну істоту");
            Console.WriteLine("2 - Переглянути всі істоти");
            Console.WriteLine("3 - Знайти істоту");
            Console.WriteLine("4 - Продемонструвати магічні здібності");
            Console.WriteLine("5 - Видалити істоту");
            Console.WriteLine("0 - Вийти з програми");

            string choice = ReadString("Оберіть опцію: ");

            switch (choice)
            {
                case "1": AddCreature(); break;
                case "2": ViewAllCreatures(); break;
                case "3": FindCreature(); break;
                case "4": DemonstrateAbilities(); break;
                case "5": DeleteCreature(); break;
                case "0":
                    Console.WriteLine("Нехай магія буде з вами! До побачення!");
                    return;
                default:
                    Console.WriteLine("Некоректна опція! Оберіть від 0 до 5.");
                    break;
            }
        }
    }

    // Допоміжні методи для валідації вводу
    static string ReadString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()!.Trim();
    }

    static int ReadInteger(string prompt, string errorMessage = "Некоректне введення! Будь ласка, введіть ціле число.")
    {
        while (true)
        {
            Console.Write(prompt);
            if (int.TryParse(Console.ReadLine(), out int result))
                return result;
            Console.WriteLine(errorMessage);
        }
    }

    static int ReadPositiveInteger(string prompt, string errorMessage = "Некоректне введення! Будь ласка, введіть ціле додатне число.")
    {
        while (true)
        {
            int result = ReadInteger(prompt, errorMessage);
            if (result > 0)
                return result;
            Console.WriteLine(errorMessage);
        }
    }

    static double ReadDouble(string prompt, string errorMessage = "Некоректне введення! Будь ласка, введіть число.")
    {
        while (true)
        {
            Console.Write(prompt);
            if (double.TryParse(Console.ReadLine(), out double result))
                return result;
            Console.WriteLine(errorMessage);
        }
    }

    static double ReadDoubleInRange(string prompt, double min, double max, string errorMessage = "Некоректне введення!")
    {
        while (true)
        {
            double result = ReadDouble(prompt, errorMessage);
            if (result >= min && result <= max)
                return result;
            Console.WriteLine($"Значення має бути між {min} і {max}.");
        }
    }

    static int ReadIntegerInRange(string prompt, int min, int max, string errorMessage = "Некоректне введення!")
    {
        while (true)
        {
            int result = ReadInteger(prompt, errorMessage);
            if (result >= min && result <= max)
                return result;
            Console.WriteLine($"Значення має бути між {min} і {max}.");
        }
    }

    static DateTime ReadDateTime(string prompt, string formatError = "Некоректний формат дати! Використовуйте dd.MM.yyyy")
    {
        while (true)
        {
            Console.Write(prompt);
            if (DateTime.TryParse(Console.ReadLine(), out DateTime result))
                return result;
            Console.WriteLine(formatError);
        }
    }

    static DateTime ReadDateTimeInRange(string prompt, DateTime min, DateTime max)
    {
        while (true)
        {
            DateTime result = ReadDateTime(prompt);
            if (result >= min && result <= max)
                return result;
            Console.WriteLine($"Дата має бути між {min:dd.MM.yyyy} і {max:dd.MM.yyyy}.");
        }
    }

    static bool ReadYesNo(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string input = Console.ReadLine()!.ToLower().Trim();
            if (input == "y" || input == "так")
                return true;
            if (input == "n" || input == "ні")
                return false;
            Console.WriteLine("Будь ласка, введіть 'y' для так або 'n' для ні.");
        }
    }

    static MagicType ReadMagicType(string prompt)
    {
        while (true)
        {
            Console.WriteLine("Доступні типи магії: ");
            for (int i = 0; i < Enum.GetValues(typeof(MagicType)).Length; i++)
                Console.WriteLine($"- {(MagicType)i} ({i})");

            Console.Write(prompt);
            if (Enum.TryParse(Console.ReadLine(), out MagicType result) &&
                Enum.IsDefined(typeof(MagicType), result))
                return result;

            Console.WriteLine("Некоректний тип магії! Будь ласка, введіть вірний номер.");
        }
    }

    static void AddCreature()
    {
        if (creatures.Count >= maxCreatures)
        {
            Console.WriteLine($"Неможливо додати більше істот. Досягнуто максимальний ліміт ({maxCreatures}).");
            return;
        }

        Console.WriteLine("\n=== ДОДАТИ НОВУ МАГІЧНУ ІСТОТУ ===");

        try
        {
            // Використання властивостей з обробкою винятків
            string name = ReadString("Введіть ім'я істоти: ");
            string species = ReadString("Введіть вид: ");
            int age = ReadIntegerInRange("Введіть вік (роки): ", 0, 5000);
            double magicPower = ReadDoubleInRange("Введіть магічну силу (1-1000): ", 1, 1000);
            MagicType magicType = ReadMagicType("Введіть номер типу магії: ");
            bool canFly = ReadYesNo("Вміє літати? (y/n): ");
            DateTime discoveryDate = ReadDateTimeInRange(
                "Введіть дату відкриття (dd.MM.yyyy): ",
                new DateTime(1000, 1, 1),
                DateTime.Now
            );
            int healthPoints = ReadIntegerInRange("Введіть очки здоров'я (1-500): ", 1, 500);

            // Створення об'єкта через властивості
            MagicalCreature newCreature = new MagicalCreature(
                name, species, age, magicPower, magicType, canFly, discoveryDate, healthPoints);

            // Додаткове налаштування через властивості
            Console.Write("Введіть опис істоти (Enter для значення за замовчуванням): ");
            string description = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(description))
            {
                newCreature.Description = description;
            }

            creatures.Add(newCreature);
            Console.WriteLine($"✨ {name} було додано до вашої колекції! ✨");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"❌ Помилка валідації: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Магія не вдалася: {ex.Message}");
        }
    }

    static void ViewAllCreatures()
    {
        if (creatures.Count == 0)
        {
            Console.WriteLine("У вашій колекції немає магічних істот.");
            return;
        }

        Console.WriteLine("\n=== ВАША МАГІЧНА КОЛЕКЦІЯ ===");
        Console.WriteLine($"Всього істот: {creatures.Count}");

        for (int i = 0; i < creatures.Count; i++)
        {
            var creature = creatures[i];
            Console.WriteLine($"{i + 1}. {creature.GetCreatureInfo()}");
            Console.WriteLine($"   Статус: {creature.MagicalStatus}, Опис: {creature.Description}");
            Console.WriteLine($"   Днів з відкриття: {creature.GetDaysSinceDiscovery()}");
        }
    }

    // ДОДАЄМО ВІДСУТНІ МЕТОДИ:

    static void FindCreature()
    {
        if (creatures.Count == 0)
        {
            Console.WriteLine("Немає істот для пошуку.");
            return;
        }

        Console.WriteLine("\n=== ПОШУК МАГІЧНОЇ ІСТОТИ ===");
        Console.WriteLine("Пошук за:");
        Console.WriteLine("1 - Ім'ям");
        Console.WriteLine("2 - Типом магії");
        Console.WriteLine("3 - Видом");
        Console.WriteLine("4 - Літаючі істоти");
        Console.WriteLine("5 - Стародавні істоти (1000+ років)");

        string choice = ReadString("Оберіть опцію пошуку: ");
        List<MagicalCreature> results = new List<MagicalCreature>();

        try
        {
            switch (choice)
            {
                case "1":
                    string name = ReadString("Введіть ім'я для пошуку: ");
                    results = creatures.Where(c => c.Name.Contains(name, StringComparison.OrdinalIgnoreCase)).ToList();
                    break;

                case "2":
                    MagicType searchType = ReadMagicType("Введіть номер типу магії: ");
                    results = creatures.Where(c => c.MagicType == searchType).ToList();
                    break;

                case "3":
                    string species = ReadString("Введіть вид для пошуку: ");
                    results = creatures.Where(c => c.Species.Contains(species, StringComparison.OrdinalIgnoreCase)).ToList();
                    break;

                case "4":
                    results = creatures.Where(c => c.CanFly).ToList();
                    break;

                case "5":
                    results = creatures.Where(c => c.IsAncient()).ToList();
                    break;

                default:
                    Console.WriteLine("Некоректна опція!");
                    return;
            }

            DisplaySearchResults(results);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Помилка пошуку: {ex.Message}");
        }
    }

    static void DisplaySearchResults(List<MagicalCreature> results)
    {
        if (results.Count == 0)
        {
            Console.WriteLine("Магічних істот не знайдено.");
            return;
        }

        Console.WriteLine($"\n🔮 Знайдено {results.Count} магічну істоту(и):");
        foreach (var creature in results)
        {
            Console.WriteLine($"• {creature.GetCreatureInfo()}");
            Console.WriteLine($"  Статус: {creature.MagicalStatus}");
        }
    }

    static void DemonstrateAbilities()
    {
        if (creatures.Count == 0)
        {
            Console.WriteLine("Немає істот для демонстрації.");
            return;
        }

        Console.WriteLine("\n=== ДЕМОНСТРАЦІЯ МАГІЧНИХ ЗДІБНОСТЕЙ ===");
        ViewAllCreatures();

        int creatureNumber = ReadIntegerInRange("Оберіть номер істоти для демонстрації: ", 1, creatures.Count);
        MagicalCreature selectedCreature = creatures[creatureNumber - 1];

        Console.WriteLine($"\n✨ Магічні здібності {selectedCreature.Name} ✨");
        Console.WriteLine("1 - Розрахувати бойову силу");
        Console.WriteLine("2 - Отримати інформацію про істоту");
        Console.WriteLine("3 - Перевірити чи стародавня");
        Console.WriteLine("4 - Тренувати істоту");
        Console.WriteLine("5 - Лікувати істоту");
        Console.WriteLine("6 - Еволюціонувати істоту");
        Console.WriteLine("7 - Перевірити складну магію");

        string choice = ReadString("Оберіть дію: ");

        try
        {
            switch (choice)
            {
                case "1":
                    int opponentLevel = ReadIntegerInRange("Введіть рівень суперника (1-100): ", 1, 100);
                    double battlePower = selectedCreature.CalculateBattlePower(opponentLevel);
                    Console.WriteLine($"⚔️  Бойова сила: {battlePower:F2}");
                    break;

                case "2":
                    Console.WriteLine($"📜 Інформація про істоту: {selectedCreature.GetCreatureInfo()}");
                    break;

                case "3":
                    bool isAncient = selectedCreature.IsAncient();
                    Console.WriteLine($"🏛️  Стародавня: {isAncient}");
                    break;

                case "4":
                    double hours = ReadDoubleInRange("Введіть години тренування (0.5-24): ", 0.5, 24);
                    selectedCreature.Train(hours);
                    break;

                case "5":
                    int healingPoints = ReadIntegerInRange("Введіть очки лікування (1-100): ", 1, 100);
                    selectedCreature.Heal(healingPoints);
                    break;

                case "6":
                    selectedCreature.Evolve();
                    break;

                case "7":
                    bool canPerformAdvanced = selectedCreature.CanPerformAdvancedMagic();
                    Console.WriteLine($"🔮 Може виконувати складну магію: {canPerformAdvanced}");
                    break;

                default:
                    Console.WriteLine("Некоректна дія!");
                    break;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Магія не вдалася: {ex.Message}");
        }
    }

    static void DeleteCreature()
    {
        if (creatures.Count == 0)
        {
            Console.WriteLine("Немає істот для видалення.");
            return;
        }

        Console.WriteLine("\n=== ВИДАЛЕННЯ МАГІЧНОЇ ІСТОТИ ===");
        Console.WriteLine("Видалення за:");
        Console.WriteLine("1 - Номером у списку");
        Console.WriteLine("2 - Ім'ям");
        Console.WriteLine("3 - Видом");

        string choice = ReadString("Оберіть опцію видалення: ");
        int deletedCount = 0;

        try
        {
            switch (choice)
            {
                case "1":
                    ViewAllCreatures();
                    int number = ReadIntegerInRange("Введіть номер істоти для видалення: ", 1, creatures.Count);
                    string name = creatures[number - 1].Name;
                    creatures.RemoveAt(number - 1);
                    deletedCount = 1;
                    Console.WriteLine($"✨ {name} повернувся до магічного світу! ✨");
                    break;

                case "2":
                    string nameToDelete = ReadString("Введіть ім'я для видалення: ");
                    deletedCount = creatures.RemoveAll(c => c.Name.Equals(nameToDelete, StringComparison.OrdinalIgnoreCase));
                    Console.WriteLine($"✨ {deletedCount} істот(а) з іменем '{nameToDelete}' повернулися до магічного світу! ✨");
                    break;

                case "3":
                    string species = ReadString("Введіть вид для видалення: ");
                    deletedCount = creatures.RemoveAll(c => c.Species.Equals(species, StringComparison.OrdinalIgnoreCase));
                    Console.WriteLine($"✨ {deletedCount} {species} істот(а) повернулися до магічного світу! ✨");
                    break;

                default:
                    Console.WriteLine("Некоректна опція!");
                    return;
            }

            if (deletedCount == 0)
                Console.WriteLine("Жодної істоти не було видалено.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Помилка видалення: {ex.Message}");
        }
    }
}