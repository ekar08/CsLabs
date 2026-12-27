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

    public Player(string[] playerInfo)
    {
        CheckStructFile(playerInfo);
        CheckPlayerInfo(playerInfo);

        _name = playerInfo[0];
        _charClass = playerInfo[1];
        _maxHealth = Convert.ToInt32(playerInfo[2]);
        _health = _maxHealth;
        _level = Convert.ToInt32(playerInfo[3]);
        _experience = Convert.ToInt32(playerInfo[4]);
        _gold = Convert.ToInt32(playerInfo[5]);
        _strong = Convert.ToInt32(playerInfo[6]);
        _defence = Convert.ToInt32(playerInfo[7]);
    }


// проверяет данные, чтобы они аварийно не завершали программу
    private void CheckStructFile(string[] Parametrs)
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
    private void CheckPlayerInfo(string[] tempPlayerInfo)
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
        int NewHealth = checked(_health - damage);
        if (damage<0)
        {
            throw new InvalidParametrException("Неправильный формат входных данных. Нельзя нанести отрицательный урон.");
        }

        if (NewHealth < 0)
        {
            _health = 0;
        }
        else
        {
            _health = NewHealth;
        }
    }

    public void RestoreHealth(int cure)
    {
        int NewHealth = checked(_health + cure);
        if (cure<0)
        {
            throw new InvalidParametrException("Неправильный формат входных данных. Нельзя передать отрицательное здоровье.");
        }

        if (NewHealth > _maxHealth)
        {
            _health = _maxHealth;
        }
        else
        {
            _health = NewHealth;
        }
    }

    public void GetEXP(int exp)
    {
        int NewEXP = checked(_experience + exp);
        if (exp<0)
        {
            throw new InvalidParametrException("Неправильный формат входных данных. Нельзя передать отрицательное кол-во опыта.");
        }
        
        _experience = NewEXP;
    }

    public void GetGold(int gold)
    {
        int NewGold = checked(_gold + gold);
        if (gold<0)
        {
            throw new InvalidParametrException("Неправильный формат входных данных. Нельзя передать отрицательное кол-во золота.");
        }
        
        _gold = NewGold;
        
    }
    
    public void SpendGold(int gold)
    {
        int NewGold = checked(_gold - gold);
        if (gold<0)
        {
            throw new InvalidParametrException("Неправильный формат входных данных. Нельзя передать отрицательное кол-во золота.");
        }
        if (NewGold < 0)
        {
            throw new ImpossibleParametrException($"Невозможная операция.\nНельзя потратить золота больше чем есть");
        }
        
        _gold = NewGold;
        
    }
  
    public void LevelUp(int newlevel)
    {
        if (newlevel<0)
        {
            throw new InvalidParametrException("Неправильный формат входных данных. Нельзя передать отрицательный уровень.");
        }
        if (newlevel < _level)
        {
            throw new ImpossibleParametrException($"Невозможная операция.\nНельзя уменьшить уровень");
        }
        
        _level = newlevel;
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
            UserCommand = -1;
            Console.Write($"""
            ------------
            {AllComands}

            
            """);

            while (UserCommand == -1)
            {
                UserCommand = strToint();

                if (UserCommand < 0 || UserCommand > 7)
                {
                    UserCommand = -1;
                    Console.WriteLine("Ввод несуществующей команды.");
                }
            }
            
            Console.WriteLine("\n");
            if (CurrentPlayer == null)
            {
                Console.WriteLine("Невозможно выполнить операцию. Персонаж не создан.");  
            }

            try
            {
                Commands(UserCommand);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            
        }
        while (UserCommand!=0); 
    }  

    static int strToint()
    {
        string CommandFromUser;
        int command = -1;

        while (command == -1)
        {
            Console.Write(": ");
            CommandFromUser = Console.ReadLine();

            if (!int.TryParse(CommandFromUser, out command))
            {
                Console.WriteLine("Неправильный формат входных данных. Команда представлена не int.");
                command = -1;
            }
        }
        
        return command;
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
        Console.WriteLine("Введите количество полученного урона");
        int damage = strToint();

        CurrentPlayer.TakeDamage(damage);
    }

    static void RestoreHealth_I()
    {
        Console.WriteLine("Введите количество восстанавливаемого здоровья");
        int cure = strToint();

        CurrentPlayer.RestoreHealth(cure);
    }

    static void GetEXP_I()
    {
        Console.WriteLine("Введите количество полученного опыта");
        int exp = strToint();

        CurrentPlayer.GetEXP(exp);
    }

    static void GetGold_I()
    {
        Console.WriteLine("Введите количество полученного золота");
        int gold = strToint();

        CurrentPlayer.GetGold(gold);
    }

    static void SpendGold_I()
    {
        Console.WriteLine("Введите количество потраченного золота");
        int gold = strToint();

        CurrentPlayer.SpendGold(gold);
    }

    static void LevelUp_I()
    {
        Console.WriteLine("Введите новый уровень");
        int level = strToint();

        CurrentPlayer.LevelUp(level);
    }
}

