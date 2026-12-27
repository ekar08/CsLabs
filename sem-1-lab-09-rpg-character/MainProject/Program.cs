using System.Globalization;

namespace MainProject;

class Player
{
    public string _name { get; }
    public string _charClass { get; private set; }
    public int? _level { get; private set; }
    public int? _experience { get; private set; }
    public int? _health { get; private set; }
    public int _maxHealth { get; }
    public int? _gold { get; private set; }
    public int? _strong { get; private set; }
    public int? _defence { get; private set; }

    public Player(string[] playerInfo)
    {
        CheckStructFile(playerInfo);
        _name = playerInfo[0];

        
        
    }

// присваивает значения переменным
    public void Deserialisation(string[] tempPlayerInfo)
    {
        _charClass = tempPlayerInfo[1];
        _health = _maxHealth;
        _level = Convert.ToInt32(tempPlayerInfo[3]);
        _experience = Convert.ToInt32(tempPlayerInfo[4]);
        _gold = Convert.ToInt32(tempPlayerInfo[5]);
        _strong = Convert.ToInt32(tempPlayerInfo[6]);
        _defence = Convert.ToInt32(tempPlayerInfo[7]);
    }

// проверяет данные, чтобы они аварийно не завершали программу
    public void CheckStructFile(string[] Parametrs)
    {

        List<string> PlayerErrors = new List<string>();

        if (Parametrs[0].Trim() == "")
        {
            PlayerErrors.Add("Отсутствует Имя");
        }
        Parametrs[0] = Parametrs[0].Trim();

        if (Parametrs[1].Trim() == "")
        {
            PlayerErrors.Add("Отсутствует Класс");
        }
        

        if (Parametrs[2].Trim() == "")
        {
            PlayerErrors.Add("Отсутствует Максимальное здоровье");
        }
        else if (!int.TryParse(Parametrs[2], out _))
        {
            PlayerErrors.Add("Неверный формат входных данных. Максимальное здоровье представлено не int");
        }

        if (Parametrs[3].Trim() == "")
        {
            PlayerErrors.Add("Отсутствует Уровень");
        }
        else if (!int.TryParse(Parametrs[3], out _))
        {
            PlayerErrors.Add("Неверный формат входных данных. Уровень представлен не int");
        }

        if (Parametrs[4].Trim() == "")
        {
            PlayerErrors.Add("Отсутствует Опыт");
        }
        else if (!int.TryParse(Parametrs[4], out _))
        {
            PlayerErrors.Add("Неверный формат входных данных. Опыт представлен не int");
        }

        if (Parametrs[5].Trim() == "")
        {
            PlayerErrors.Add("Отсутствует Золото");
        }
        else if (!int.TryParse(Parametrs[5], out _))
        {
            PlayerErrors.Add("Неверный формат входных данных. Золото представлено не int");
        }

        if (Parametrs[6].Trim() == "")
        {
            PlayerErrors.Add("Отсутствует Сила");
        }
        else if (!int.TryParse(Parametrs[6], out _))
        {
            PlayerErrors.Add("Неверный формат входных данных. Сила представлена не int");
        }

        if (Parametrs[7].Trim() == "")
        {
            PlayerErrors.Add("Отсутствует Защита");
        }
        else if (!int.TryParse(Parametrs[7], out _))
        {
            PlayerErrors.Add("Неверный формат входных данных. Защита представлена не int");
        }
        
        if (PlayerErrors.Count != 0)
        {
            string errorMessage = string.Join("\n", PlayerErrors);
            throw new InvalidParametrException(errorMessage);
        }
    }

// проверяет данные, чтобы они сохраняли логику игры
    public void CheckPlayerInfo(string[] tempPlayerInfo)
    {
        string tempCharClass = tempPlayerInfo[1];
        int mHealth = Convert.ToInt32(tempPlayerInfo[2]);
        int tempLevel = Convert.ToInt32(tempPlayerInfo[3]);
        int tempExperience = Convert.ToInt32(tempPlayerInfo[4]);
        int tempGold = Convert.ToInt32(tempPlayerInfo[5]);
        int tempStrong = Convert.ToInt32(tempPlayerInfo[6]);
        int tempDefence = Convert.ToInt32(tempPlayerInfo[7]);

        string Errors = "";
        bool wasErr = false;

        _charClass = tempCharClass;

        if (mHealth <= 0)
        {
            Errors = Errors+"Максимальное здоровье не может быть отрицательным.\n";
            wasErr = true;
        }

        if (tempLevel < 0)
        {
            Errors = Errors+"Уровень не может быть отрицательным.\n";
            wasErr = true;
        }

        if (tempExperience < 0)
        {
            Errors = Errors+"Опыт не может быть отрицательным.\n";
            wasErr = true;
        }

        if (tempGold < 0)
        {
            Errors = Errors+"Золото не может быть отрицательным.\n";
            wasErr = true;
        }

        if (tempStrong < 0)
        {
            Errors = Errors+"Сила не может быть отрицательным.\n";
            wasErr = true;
        }

        if (tempDefence < 0)
        {
            Errors = Errors+"Защита не может быть отрицательным.\n";
            wasErr = true;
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
        if (_health == null)
        {
            throw new NullReferenceException("Отсутствует начальное здоровье");
        }

        int _Health = Convert.ToInt32(_health);
        int NewHealth = _Health - damage;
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
        if (_health == null)
        {
            throw new NullReferenceException("Отсутствует начальное здоровье");
        }
        
        int _Health = Convert.ToInt32(_health);
        int NewHealth = _Health + cure;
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
        if (_experience == null)
        {
            throw new NullReferenceException("Отсутствует начальный опыт");
        }
        int _Experience = Convert.ToInt32(_experience);
        
        int NewEXP = _Experience + exp;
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
        if (_gold == null)
        {
            throw new NullReferenceException("Отсутствует начальное золото");
        }
        
        int _Gold = Convert.ToInt32(_gold);
        
        int NewGold = _Gold + gold;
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
        if (_gold == null)
        {
            throw new NullReferenceException("Отсутствует начальное золото");
        }
        
        int _Gold = Convert.ToInt32(_gold);
        
        int NewGold = _Gold - gold;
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

public class PlayerNotExistException : Exception
{
    public PlayerNotExistException(string message) : base(message)
    {
    }
}
class Program
{
    public static string pathToFile = "./character.txt";
    public static Player CurrentPlayer;
    
    static void Main()
    {
        try
        {
            LoadFile(pathToFile);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }

        try
        {
            UserInterface();
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
        
    }

    static void LoadFile(string path)
    {   
        string fulPath = $"./{path}";

        if (File.Exists(fulPath) == false)
        {
            throw new FileNotFoundException("Файл не найден");
        }

        string fileLines = File.ReadAllText(fulPath);

        if (fileLines.Count('|')!=7)
        {
            throw new FileNotFormatException("Неверный формат входного файла");
        }

        string[] playerInfo = fileLines.Split('|');

        CreatePlayer(playerInfo);
    }


    static void CreatePlayer(string[] tempPlayerInfo)
    {
        CurrentPlayer = new Player(tempPlayerInfo);

        CurrentPlayer.Deserialisation(tempPlayerInfo);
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
                if (CurrentPlayer != null)
                {
                    Commands(UserCommand);
                }
                else if (UserCommand != 0)
                {
                    Console.WriteLine("Невозможно выполнить операцию. Персонаж не создан.");
                }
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

    static void TakeDamage_I()
    {
        Console.Write("Введите количество полученного урона\n: ");
        int damage = strToint();

        try
        {
            CurrentPlayer.TakeDamage(damage);
        }
        catch (NullReferenceException e)
        {
            Console.WriteLine(e.Message);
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
        catch (NullReferenceException e)
        {
            Console.WriteLine(e.Message);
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
        catch (NullReferenceException e)
        {
            Console.WriteLine(e.Message);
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
        catch (NullReferenceException e)
        {
            Console.WriteLine(e.Message);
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
        catch (NullReferenceException e)
        {
            Console.WriteLine(e.Message);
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
        catch (NullReferenceException e)
        {
            Console.WriteLine(e.Message);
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

