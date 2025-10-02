using System;

public class MagicalCreature
{
    // 1. ВСЕ ПОЛЯ PRIVATE (інкапсуляція)
    private string _name;
    private string _species;
    private int _age;
    private double _magicPower;
    private MagicType _magicType;
    private bool _canFly;
    private DateTime _discoveryDate;
    private int _healthPoints;
    private int _evolutionLevel;

    // 2. АВТОВЛАСТИВІСТЬ з значенням за замовчуванням
    public string Description { get; set; } = "Таємнича магічна істота";

    // 3. ВЛАСТИВОСТІ з валідацією
    public string Name
    {
        get { return _name; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Ім'я не може бути порожнім");
            if (value.Length < 2)
                throw new ArgumentException("Ім'я має містити мінімум 2 символи");
            if (value.Length > 50)
                throw new ArgumentException("Ім'я занадто довге (макс. 50 символів)");
            _name = value;
        }
    }

    public string Species
    {
        get { return _species; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Вид не може бути порожнім");
            if (value.Length < 2)
                throw new ArgumentException("Вид має містити мінімум 2 символи");
            _species = value;
        }
    }

    public int Age
    {
        get { return _age; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Вік не може бути від'ємним");
            if (value > 10000)
                throw new ArgumentException("Вік не може перевищувати 10000 років");
            _age = value;
        }
    }

    public double MagicPower
    {
        get { return _magicPower; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Магічна сила не може бути від'ємною");
            if (value > 10000)
                throw new ArgumentException("Магічна сила занадто велика");
            _magicPower = value;
        }
    }

    public MagicType MagicType
    {
        get { return _magicType; }
        set
        {
            if (!Enum.IsDefined(typeof(MagicType), value))
                throw new ArgumentException("Невірний тип магії");
            _magicType = value;
        }
    }

    public bool CanFly
    {
        get { return _canFly; }
        set { _canFly = value; }
    }

    // 4. ВЛАСТИВІСТЬ з РІЗНИМ РІВНЕМ ДОСТУПУ
    public DateTime DiscoveryDate
    {
        get { return _discoveryDate; }
        private set { _discoveryDate = value; } // set приватний
    }

    public int HealthPoints
    {
        get { return _healthPoints; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Здоров'я не може бути від'ємним");
            if (value > 1000)
                throw new ArgumentException("Здоров'я занадто велике");
            _healthPoints = value;
        }
    }

    public int EvolutionLevel
    {
        get { return _evolutionLevel; }
        private set { _evolutionLevel = value; } // set приватний
    }

    // 5. ОБЧИСЛЮВАЛЬНА ВЛАСТИВІСТЬ
    public string MagicalStatus
    {
        get
        {
            return CalculateMagicalStatus();
        }
    }

    // 6. КОНСТРУКТОРИ
    public MagicalCreature(string name, string species, int age, double magicPower,
                         MagicType magicType, bool canFly, DateTime discoveryDate, int healthPoints)
    {
        Name = name;
        Species = species;
        Age = age;
        MagicPower = magicPower;
        MagicType = magicType;
        CanFly = canFly;
        DiscoveryDate = discoveryDate;
        HealthPoints = healthPoints;
        _evolutionLevel = 1;
    }

    // 7. PUBLIC МЕТОДИ, що використовують PRIVATE методи
    public string GetCreatureInfo()
    {
        return FormatCreatureInfo();
    }

    public double CalculateBattlePower(int opponentLevel)
    {
        return CalculateBattlePowerInternal(opponentLevel);
    }

    public bool IsAncient()
    {
        return CheckIfAncient();
    }

    public void Train(double hours)
    {
        TrainCreature(hours);
    }

    public void Heal(int healingPoints)
    {
        HealCreature(healingPoints);
    }

    public void Evolve()
    {
        EvolveCreature();
    }

    // 8. PRIVATE МЕТОДИ (приховування реалізації)
    private string FormatCreatureInfo()
    {
        string flyStatus = _canFly ? "Так" : "Ні";
        return $"{_name} ({_species}), {_age} років, {_magicType} магія, " +
               $"Сила: {_magicPower:F1}, Літає: {flyStatus}, " +
               $"Здоров'я: {_healthPoints}, Відкрито: {_discoveryDate:dd.MM.yyyy}";
    }

    private double CalculateBattlePowerInternal(int opponentLevel)
    {
        if (opponentLevel <= 0)
            throw new ArgumentException("Рівень суперника має бути більше 0");

        double basePower = _magicPower * (1 + _evolutionLevel * 0.1);
        double levelMultiplier = 1.0 + (_age / 100.0);
        double opponentFactor = 1.0 / (1.0 + opponentLevel * 0.05);

        return basePower * levelMultiplier * opponentFactor;
    }

    private bool CheckIfAncient()
    {
        return _age >= 1000;
    }

    private void TrainCreature(double hours)
    {
        if (hours <= 0)
            throw new ArgumentException("Час тренування має бути більше 0");

        double powerIncrease = hours * 0.5;
        _magicPower += powerIncrease;

        // Перевірка максимального значення
        if (_magicPower > 10000)
            _magicPower = 10000;

        Console.WriteLine($"{_name} потренувався {hours} годин. Магічна сила збільшена на {powerIncrease:F1}!");
    }

    private void HealCreature(int healingPoints)
    {
        if (healingPoints <= 0)
            throw new ArgumentException("Кількість лікування має бути більше 0");

        _healthPoints += healingPoints;

        // Перевірка максимального значення
        if (_healthPoints > 1000)
            _healthPoints = 1000;

        Console.WriteLine($"{_name} отримав {healingPoints} очків лікування. Здоров'я: {_healthPoints}");
    }

    private void EvolveCreature()
    {
        if (_evolutionLevel >= 5)
            throw new InvalidOperationException($"{_name} вже досяг максимального рівня еволюції!");

        _evolutionLevel++;
        _magicPower *= 1.2;
        _healthPoints += 50;

        Console.WriteLine($"✨ {_name} еволюціонував до рівня {_evolutionLevel}! ✨");
        Console.WriteLine($"Нова магічна сила: {_magicPower:F1}, Здоров'я: {_healthPoints}");
    }

    private string CalculateMagicalStatus()
    {
        if (_magicPower < 100)
            return "Початківець";
        else if (_magicPower < 500)
            return "Досвідчений";
        else if (_magicPower < 2000)
            return "Майстер";
        else
            return "Архімаг";
    }

    // 9. ДОДАТКОВІ PUBLIC МЕТОДИ
    public void UpdateAge(int newAge)
    {
        Age = newAge; // Використання властивості для валідації
    }

    public void UpdateMagicPower(double newPower)
    {
        MagicPower = newPower; // Використання властивості для валідації
    }

    public bool CanPerformAdvancedMagic()
    {
        return _magicPower > 300 && _evolutionLevel >= 2;
    }

    public int GetDaysSinceDiscovery()
    {
        return (DateTime.Now - _discoveryDate).Days;
    }
}