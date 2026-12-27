using System.Globalization;
using System.Text;

namespace MainProject;

class Player
{
    private string Name { get; }
    private string CharClass;
    private int Level;
    private int Experience;
    private int Health;
    private int MaxHealth { get; }
    private int Gold;
    private int Strong;
    private int Defence;
    private Dictionary<string, int> Inventory = new Dictionary<string, int>();

    public Player(string[] playerInfo)
    {
        if (playerInfo.Length != 8)
        {
            throw new FileNotFormatException("Неверное количество входных данных.");
        }
        CheckStructFile(playerInfo);
        CheckPlayerInfo(playerInfo);

        Name = playerInfo[0];
        CharClass = playerInfo[1];
        MaxHealth = Convert.ToInt32(playerInfo[2]);
        Health = MaxHealth;
        Level = Convert.ToInt32(playerInfo[3]);
        Experience = Convert.ToInt32(playerInfo[4]);
        Gold = Convert.ToInt32(playerInfo[5]);
        Strong = Convert.ToInt32(playerInfo[6]);
        Defence = Convert.ToInt32(playerInfo[7]);
    }


// проверяет данные, чтобы они аварийно не завершали программу
    private void CheckStructFile(string[] parametrs)
    {

        List<string> playerErrors = new List<string>();

        if (parametrs[0].Trim() == "")
        {
            playerErrors.Add("Отсутствует Имя");
        }
        parametrs[0] = parametrs[0].Trim();

        if (parametrs[1].Trim() == "")
        {
            playerErrors.Add("Отсутствует Класс");
        }
        

        if (parametrs[2].Trim() == "")
        {
            playerErrors.Add("Отсутствует Максимальное здоровье");
        }
        else if (!int.TryParse(parametrs[2], out _))
        {
            playerErrors.Add("Неверный формат входных данных. Максимальное здоровье представлено не int");
        }

        if (parametrs[3].Trim() == "")
        {
            playerErrors.Add("Отсутствует Уровень");
        }
        else if (!int.TryParse(parametrs[3], out _))
        {
            playerErrors.Add("Неверный формат входных данных. Уровень представлен не int");
        }

        if (parametrs[4].Trim() == "")
        {
            playerErrors.Add("Отсутствует Опыт");
        }
        else if (!int.TryParse(parametrs[4], out _))
        {
            playerErrors.Add("Неверный формат входных данных. Опыт представлен не int");
        }

        if (parametrs[5].Trim() == "")
        {
            playerErrors.Add("Отсутствует Золото");
        }
        else if (!int.TryParse(parametrs[5], out _))
        {
            playerErrors.Add("Неверный формат входных данных. Золото представлено не int");
        }

        if (parametrs[6].Trim() == "")
        {
            playerErrors.Add("Отсутствует Сила");
        }
        else if (!int.TryParse(parametrs[6], out _))
        {
            playerErrors.Add("Неверный формат входных данных. Сила представлена не int");
        }

        if (parametrs[7].Trim() == "")
        {
            playerErrors.Add("Отсутствует Защита");
        }
        else if (!int.TryParse(parametrs[7], out _))
        {
            playerErrors.Add("Неверный формат входных данных. Защита представлена не int");
        }
        
        if (playerErrors.Count != 0)
        {
            string errorMessage = string.Join("\n", playerErrors);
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

        string errors = "";
        bool wasErr = false;

        CharClass = tempCharClass;

        if (mHealth <= 0)
        {
            errors = errors+"Максимальное здоровье не может быть отрицательным.\n";
            wasErr = true;
        }

        if (tempLevel < 0)
        {
            errors = errors+"Уровень не может быть отрицательным.\n";
            wasErr = true;
        }

        if (tempExperience < 0)
        {
            errors = errors+"Опыт не может быть отрицательным.\n";
            wasErr = true;
        }

        if (tempGold < 0)
        {
            errors = errors+"Золото не может быть отрицательным.\n";
            wasErr = true;
        }

        if (tempStrong < 0)
        {
            errors = errors+"Сила не может быть отрицательным.\n";
            wasErr = true;
        }

        if (tempDefence < 0)
        {
            errors = errors+"Защита не может быть отрицательным.\n";
            wasErr = true;
        }

        if (wasErr)
        {
            throw new InvalidParametrException(errors);
        } 
    }

    public string ShowInfo()
    {
        string inventory = ShowInventory();
        string info = 
        $"""
        Name:       {Name}
        Class:      {CharClass}
        Level:      {Level}
        EXP:        {Experience}
        Health:     {Health}
        Max Health: {MaxHealth}
        Gold:       {Gold}
        Strong:     {Strong}
        Defence:    {Defence}
        Inventory:  {inventory}
        """;
        

        return info;
    }

    public string ShowInventory()
    {
        StringBuilder info = new StringBuilder();
        

        foreach (var item in Inventory)
        {
            info.Append($"{item.Key}: {item.Value}" + Environment.NewLine);
            info.Append("            ");
        }

        if (info.ToString() == "")
        {
            info.Append("|empty|");
        }

        return info.ToString();
    }

    public void TakeDamage(int damage)
    {
        if (damage<0)
        {
            throw new InvalidParametrException("Неправильный формат входных данных. Нельзя нанести отрицательный урон.");
        }

        int newHealth = checked(Health - damage);

        if (newHealth < 0)
        {
            Health = 0;
        }
        else
        {
            Health = newHealth;
        }
    }

    public void RestoreHealth(int cure)
    {
        if (cure<0)
        {
            throw new InvalidParametrException("Неправильный формат входных данных. Нельзя передать отрицательное здоровье.");
        }

        int newHealth = checked(Health + cure);

        if (newHealth > MaxHealth)
        {
            Health = MaxHealth;
        }
        else
        {
            Health = newHealth;
        }
    }

    public void GetEXP(int exp)
    {
        if (exp<0)
        {
            throw new InvalidParametrException("Неправильный формат входных данных. Нельзя передать отрицательное кол-во опыта.");
        }
        
        int newEXP = checked(Experience + exp);
        Experience = newEXP;
    }

    public void GetGold(int gold)
    {
        if (gold<0)
        {
            throw new InvalidParametrException("Неправильный формат входных данных. Нельзя передать отрицательное кол-во золота.");
        }

        int newGold = checked(Gold + gold);
        Gold = newGold;
        
    }
    
    public void SpendGold(int gold)
    {
        if (gold<0)
        {
            throw new InvalidParametrException("Неправильный формат входных данных. Нельзя передать отрицательное кол-во золота.");
        }

        int newGold = checked(Gold - gold);
        if (newGold < 0)
        {
            throw new ImpossibleParametrException($"Невозможная операция.\nНельзя потратить золота больше чем есть");
        }
        
        Gold = newGold;
    }
  
    public void LevelUp(int newlevel)
    {
        if (newlevel<0)
        {
            throw new InvalidParametrException("Неправильный формат входных данных. Нельзя передать отрицательный уровень.");
        }
        if (newlevel < Level)
        {
            throw new ImpossibleParametrException($"Невозможная операция.\nНельзя уменьшить уровень");
        }
        
        Level = newlevel;
    }

    public void AddItem(string item)
    {
        if (item == null)
        {
            throw new InvalidOperationException("Нельзя добавить пустой элемент.");
        }
        if (item.Trim() == "")
        {
            throw new InvalidOperationException("Нельзя добавить пустой элемент.");
        }
        string newItem = item.Trim().ToLower();
        
        if (Inventory.ContainsKey(newItem))
        {
            Inventory[newItem]++;
        }
        else
        {
            Inventory.Add(newItem, 1);
        }
    }

    public void RemoveItem(string item)
    {
        if (item == null)
        {
            throw new InvalidOperationException("Нельзя добавить пустой элемент.");
        }
        if (item.Trim() == "")
        {
            throw new InvalidOperationException("Нельзя удалить пустой элемент.");
        }

        string newItem = item.Trim().ToLower();

        if (!Inventory.ContainsKey(newItem))
        {
            throw new InvalidOperationException("Нельзя удалить несуществующий элемент.");
        }

        Inventory[newItem]--;
        
        if (Inventory[newItem] == 0)
        {
            Inventory.Remove(newItem);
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

        if (!File.Exists(fulPath))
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
        string allComands = 
        """
        1 - Показать информацию о персонаже
        2 - Получить урон
        3 - Восстановить здоровье
        4 - Получить опыт
        5 - Получить золото
        6 - Потратить золото
        7 - Повысить уровень
        8 - Добавить элемент в инвентарь
        9 - Удалить элемент из инвентаря
        0 - Выход
        """;
        
        int userCommand;
        do
        {
            userCommand = -1;
            Console.Write($"""
            ------------
            {allComands}

            
            """);

            while (userCommand == -1)
            {
                userCommand = strToint();

                if (userCommand < 0 || userCommand > 9)
                {
                    userCommand = -1;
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
                Commands(userCommand);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
            
        }
        while (userCommand!=0); 
    }  

    static int strToint()
    {
        string commandFromUser;
        int command = -1;

        while (command == -1)
        {
            Console.Write(": ");
            commandFromUser = Console.ReadLine();

            if (!int.TryParse(commandFromUser, out command))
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
            case 8:
                AddItem_I();
                break;
            case 9:
                RemoveItem_I();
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

    static void AddItem_I()
    {
        Console.Write("Введите новый предмет инвентаря\n: ");
        string item = Console.ReadLine();

        CurrentPlayer.AddItem(item);
    }

    static void RemoveItem_I()
    {
        Console.Write("Введите предмет инвентаря, который хотите удалить\n: ");
        string item = Console.ReadLine();

        CurrentPlayer.RemoveItem(item);
    }
}

