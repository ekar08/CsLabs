using System.Globalization;

namespace MainProject;

class Player
{
    public string _name { get; }
    public string _charClass { get; private set; }
    public int _level { get; private set; }
    public int _experience { get; private set; }
    public int _health { get; private set; }
    public int _maxHealth { get; }
    public int _gold { get; private set; }
    public int _strong { get; private set; }
    public int _defence { get; private set; }

    public Player(string tempName, int tempMHealth)
    {
        if (tempName==null || tempName == "")
        {
            throw new NullReferenceException("Имя персонажа не может быть пустым");
        }
        if (tempMHealth <= 0)
        {
            throw new InvalidParametrException($"Максимальное здоровье не может быть = {tempMHealth}");
        }
        _name = tempName;
        _maxHealth = tempMHealth;
    }

    public void LoadOtherInfo(string tempCharClass, int tempLevel, int tempExperience, int tempGold, int tempStrong,int tempDefence)
    {
        string Errors = "";
        bool wasErr = false;

        _charClass = tempCharClass;

        if (tempLevel < 0)
        {
            Errors = Errors+"Уровень не может быть отрицательным.\n";
            wasErr = true;
        }
        else
        {
            _level = tempLevel;
        }

        if (tempExperience < 0)
        {
            Errors = Errors+"Опыт не может быть отрицательным.\n";
            wasErr = true;
        }
        else
        {
            _experience = tempExperience;
        }

        if (tempGold < 0)
        {
            Errors = Errors+"Золото не может быть отрицательным.\n";
            wasErr = true;
        }
        else
        {
            _gold = tempGold;
        }

        if (tempStrong < 0)
        {
            Errors = Errors+"Сила не может быть отрицательным.\n";
            wasErr = true;
        }
        else
        {
            _strong = tempStrong;
        }

        if (tempDefence < 0)
        {
            Errors = Errors+"Защита не может быть отрицательным.\n";
            wasErr = true;
        }
        else
        {
            _defence = tempDefence;
        }

        if (wasErr)
        {
            throw new InvalidParametrException(Errors);
        } 
    }

    public string ShowInfo()
    {
        string Info = 
        $"""
        Name:       {_name}
        Class:      {_charClass}
        Level:      {_level}
        EXP:        {_experience}
        Health:     {_health}
        Max Health: {_maxHealth}
        Gold:       {_gold}
        Strong:     {_strong}
        Defence:    {_defence}
        """;
        

        return Info;
    }

    public void TakeDamage(int damage)
    {
        int NewHealth = _health - damage;
        if (damage<0)
        {
            throw new InvalidParametrException("Неправильный формат данных.");
        }
        else if (NewHealth < 0)
        {
            throw new ImpossibleParametrException("Невозможная операция.\nЗдоровье не может быть отрицательным");
        }
        else
        {
            _health = NewHealth;
        }
    }

    public void RestoreHealth(int cure)
    {
        int NewHealth = _health + cure;
        if (cure<0)
        {
            throw new InvalidParametrException("Неправильный формат данных.");
        }
        else if (NewHealth > _maxHealth)
        {
            throw new ImpossibleParametrException($"Невозможная операция.\nЗдоровье не может быть больше {_maxHealth}");
        }
        else
        {
            _health = NewHealth;
        }
    }

    public void GetEXP(int exp)
    {
        int NewEXP = _experience + exp;
        if (exp<0)
        {
            throw new InvalidParametrException("Неправильный формат данных.");
        }
        else
        {
            _experience = NewEXP;
        }
    }

    public void GetGold(int gold)
    {
        int NewGold = _gold + gold;
        if (gold<0)
        {
            throw new InvalidParametrException("Неправильный формат данных.");
        }
        else
        {
            _gold = NewGold;
        }
    }
    
    public void SpendGold(int gold)
    {
        int NewGold = _gold - gold;
        if (gold<0)
        {
            throw new InvalidParametrException("Неправильный формат данных.");
        }
        else if (NewGold < 0)
        {
            throw new ImpossibleParametrException($"Невозможная операция.\nНельзя потратить золота больше чем есть");
        }
        else
        {
            _gold = NewGold;
        }
    }

    
    public void LevelUp(int newlevel)
    {
        if (newlevel<0)
        {
            throw new InvalidParametrException("Неправильный формат данных.");
        }
        else if (newlevel < _level)
        {
            throw new ImpossibleParametrException($"Невозможная операция.\nНельзя уменьшить уровень");
        }
        else
        {
            _level = newlevel;
        }
    }

}

//неправильный формат входных данных
public class InvalidParametrException : Exception
{
    public InvalidParametrException(string message) : base(message)
    {
    }
}

//невозможное итоговое значение
public class ImpossibleParametrException : Exception
{
    public ImpossibleParametrException(string message) : base(message)
    {
    }
}

//проверка файла
public class FileNotFormatException : Exception
{
    public FileNotFormatException(string message) : base(message)
    {
    }
}

class Program
{
    public static string path_to_file = "character.txt";
    public static Player CurrentPlayer;
    
    static void Main()
    {
        try
        {
            CurrentPlayer = LoadFile(path_to_file);
        }
        catch (FileNotFoundException e)
        {
            Console.WriteLine(e.Message);
        }
        catch (FileNotFormatException e)
        {
            Console.WriteLine(e.Message);
        }
        catch (IndexOutOfRangeException e)
        {
            Console.WriteLine(e.Message);
        }
        catch (NullReferenceException e)
        {
            Console.WriteLine(e.Message);
        }
        catch (FormatException e)
        {
            Console.WriteLine(e.Message);
        }
        catch (InvalidParametrException e)
        {
            Console.WriteLine(e.Message);
        }

        UserInterface();
    }

    static Player LoadFile(string path)
    {   
        string ful_path = $"../../../{path}";

        if (File.Exists(ful_path) == false)
        {
            throw new FileNotFoundException("Файл не найден");
        }

        string[] file = File.ReadAllLines(ful_path);

        if (file[0].Contains("|")==false)
        {
            throw new FileNotFormatException("Неверный формат входного файла");
        }
        string[] Parametrs = file[0].Split("|");

        if (Parametrs.Length != 8)
        {
            throw new IndexOutOfRangeException("Неверный формат входного файла\nНедостаточно данных");
        }
        
        string tempName = Parametrs[0];
        string tempCharClass = Parametrs[1];
        int tempMaxHealth;
        int tempLevel;
        int tempExperience;
        int tempGold;
        int tempStrong;
        int tempDefence;

        try   
        {
            tempMaxHealth = TryConvert(Parametrs[2]);
            tempLevel = TryConvert(Parametrs[3]);
            tempExperience = TryConvert(Parametrs[4]);
            tempGold = TryConvert(Parametrs[5]);
            tempStrong = TryConvert(Parametrs[6]);
            tempDefence = TryConvert(Parametrs[7]);
        }
        catch (FormatException)
        {
            throw new FormatException("Неверный формат входных данных\nНевозможно создать персонажа");
        }

        
        Player tempPlayer = new Player(tempName, tempMaxHealth);

        try
        {
            tempPlayer.LoadOtherInfo(tempCharClass, tempLevel, tempExperience, tempGold, tempStrong, tempDefence);
        }
        catch (InvalidParametrException e)
        {
            throw e;
        }
        
        
        return tempPlayer;
    }

    //выкидавает исключение
    static int TryConvert(string tempData)
    {
        int correctData;
        
        if (int.TryParse(tempData, out int Data) == false)
        {
            throw new FormatException("Неверный формат входных данных");
        }

        correctData = Convert.ToInt32(tempData);
        return correctData;
    }


    static void UserInterface()
    {
        string AllComands = 
        """
        1 - Показать информацию о персонаже
        2 - Получить урон
        3 - Восстановить здоровье
        4 - Получить опыт
        5 - Получить золото
        6 - Потратить золото
        7 - Повысить уровень
        0 - Выход
        """;
        
        int UserCommand;
        do
        {
            Console.Write($"\n------------\n{AllComands}\n\n: ");
            UserCommand = strToint();
            if (UserCommand>=0 && UserCommand<=7)
            {
                Console.WriteLine("\n");
                Commands(UserCommand);
                
            }
        }
        while (UserCommand!=0);

        
    }  

    static int strToint()
    {
        string CommandFromUser;
//добавить сюда обработку переполнения int, а то щас непонятно, почему надо много раз вводить здовровье
        do
        {
            CommandFromUser = Console.ReadLine();
        }
        while(int.TryParse(CommandFromUser, out int command)==false);

        int Command = Convert.ToInt32(CommandFromUser);
        return Command;
    }

    static void Commands(int tempCommand)
    {
        switch (tempCommand)
        {
            case 1:
                ShowInfo_I();
                break;
            case 2:
                TakeDamage_I();
                break;
            case 3:
                RestoreHealth_I();
                break; 
            case 4:
                GetEXP_I();
                break;
            case 5:
                GetGold_I();
                break;
            case 6:
                SpendGold_I();
                break;
            case 7:
                LevelUp_I();
                break;
        }
    }

    static void ShowInfo_I()
    {
        try
        {
            Console.WriteLine(CurrentPlayer.ShowInfo());
        }
        catch (NullReferenceException)
        {
            Console.WriteLine("Невозможно просмотреть\nПерсонаж не создан/создан не полностью");
        }
    }

    //чисто потенциально все эти функции делают одно и то же, но с разным текстом, мб можно это все объединить в две потенциально разные - потратить и повысить
    static void TakeDamage_I()
    {
        Console.Write("Введите количество полученного урона\n: ");
        int damage = strToint();

        try
        {
            CurrentPlayer.TakeDamage(damage);
        }
        catch (InvalidParametrException e)
        {
            Console.WriteLine(e.Message);
        }
        catch (ImpossibleParametrException e)
        {
            Console.WriteLine(e.Message);
        }
    }

    static void RestoreHealth_I()
    {
        Console.Write("Введите количество восстанавливаемого здоровья\n: ");
        int cure = strToint();

        try
        {
            CurrentPlayer.RestoreHealth(cure);
        }
        catch (InvalidParametrException e)
        {
            Console.WriteLine(e.Message);
        }
        catch (ImpossibleParametrException e)
        {
            Console.WriteLine(e.Message);
        }
    }

    static void GetEXP_I()
    {
        Console.Write("Введите количество полученного опыта\n: ");
        int exp = strToint();

        try
        {
            CurrentPlayer.GetEXP(exp);
        }
        catch (InvalidParametrException e)
        {
            Console.WriteLine(e.Message);
        }
        catch (ImpossibleParametrException e)
        {
            Console.WriteLine(e.Message);
        }
    }

    static void GetGold_I()
    {
        Console.Write("Введите количество полученного золота\n: ");
        int gold = strToint();

        try
        {
            CurrentPlayer.GetGold(gold);
        }
        catch (InvalidParametrException e)
        {
            Console.WriteLine(e.Message);
        }
        catch (ImpossibleParametrException e)
        {
            Console.WriteLine(e.Message);
        }
    }

    static void SpendGold_I()
    {
        Console.Write("Введите количество потраченного золота\n: ");
        int gold = strToint();

        try
        {
            CurrentPlayer.SpendGold(gold);
        }
        catch (InvalidParametrException e)
        {
            Console.WriteLine(e.Message);
        }
        catch (ImpossibleParametrException e)
        {
            Console.WriteLine(e.Message);
        }
    }

    static void LevelUp_I()
    {
        Console.Write("Введите новый уровень\n: ");
        int level = strToint();

        try
        {
            CurrentPlayer.LevelUp(level);
        }
        catch (InvalidParametrException e)
        {
            Console.WriteLine(e.Message);
        }
        catch (ImpossibleParametrException e)
        {
            Console.WriteLine(e.Message);
        }
    }
}

