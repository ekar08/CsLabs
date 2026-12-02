using System.Globalization;

namespace MainProject;

class Player
{
    public string _name { get; }
    public string _charClass;
    public int _level;
    public int _experience;
    public int _health=100;
    public int _maxHealth { get; }
    public int _gold;
    public int _strong;
    public int _defence;
    static int Count=0;

    public Player()
    {
        Count++;
        _name = $"Player{Count}";
        _maxHealth = 100;
    }

    public string PlayerInfo()
    {
        string Info = 
        $"""
        Name: {_name}
        Class: {_charClass}
        Level: {_level}
        Experience: {_experience}
        Health: {_health}
        Max Health: {_maxHealth}
        Gold: {_gold}
        Strong: {_strong}
        Defence: {_defence}
        """;

        return Info;
    }

    public void TakeDamage(int damage)
    {
        int NewHealth = _health - damage;
        if (damage<0)
        {
            throw new InvalidHealthException("Неправильный формат данных.");
        }
        else if (NewHealth < 0)
        {
            throw new NegativeHealthException("Невозможная операция.\nЗдоровье не может быть отрицательным");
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
            throw new InvalidHealthException("Неправильный формат данных.");
        }
        else if (NewHealth > _maxHealth)
        {
            throw new NegativeHealthException($"Невозможная операция.\nЗдоровье не может быть больше {_maxHealth}");
        }
        else
        {
            _health = NewHealth;
        }
    }

}

//неправильный формат входного здоровья
public class InvalidHealthException : Exception
{
    public InvalidHealthException(string message) : base(message)
    {
    }
}

//невозможное итоговое здоровья
public class NegativeHealthException : Exception
{
    public NegativeHealthException(string message) : base(message)
    {
    }
}

class Program
{
    public static Player CurrentPlayer = new Player();

    static void Main()
    {
        UserInterface();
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
        }
    }

    static void ShowInfo_I()
    {
        Console.WriteLine(CurrentPlayer.PlayerInfo());
    }

    static void TakeDamage_I()
    {
        Console.Write("Введите количество полученного урона\n: ");
        int damage = strToint();

        try
        {
        CurrentPlayer.TakeDamage(damage);
        }
        catch (InvalidHealthException e)
        {
            Console.WriteLine(e.Message);
        }
        catch (NegativeHealthException e)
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
        catch (InvalidHealthException e)
        {
            Console.WriteLine(e.Message);
        }
        catch (NegativeHealthException e)
        {
            Console.WriteLine(e.Message);
        }
    }
}

