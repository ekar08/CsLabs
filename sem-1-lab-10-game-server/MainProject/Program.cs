using System.Collections.Generic;
using Microsoft.VisualBasic;
namespace MainProject;

class Player
{
    public string login { get; }
    public int level { get; private set; }
    public int health { get; private set; }
    public bool isOnline { get; private set; }

    public Player(string tempLogin)
    {
        login = tempLogin;
    }

    public Player Deserialisation(Player tempPlayer, string[] tempData)
    {
        int tempLevel = Convert.ToInt32(tempData[1]);
        int tempHealth = Convert.ToInt32(tempData[2]);
        bool tempIsOnline = Convert.ToBoolean(tempData[3]);
        //мб лучше все проверки форматов засунуть сюда, чтобы сам класс отвечал за то, что к нему отправляется, а не миллион сторонних методов. мбмб
        
        
        tempPlayer.level = tempLevel;
        tempPlayer.health = tempHealth;
        tempPlayer.isOnline = tempIsOnline;
        

        return tempPlayer;
    }
}

//проверка файла
public class FileNotFormatException : Exception
{
    public FileNotFormatException(string message) : base(message)
    {
    }
}

//неправильный формат входных данных
public class InvalidParametrException : Exception
{
    public InvalidParametrException(string message) : base(message)
    {
    }
}


class Program
{
    public static List<Player> ListPlayers = new List<Player>();

    public static Dictionary<string, Player> DictionaryPlayers = new Dictionary<string, Player>();

    static void Main()
    {
        string path_to_file = "players.csv";
        LoadFile_I(path_to_file);
        UserInterface();
        
    }


    static void LoadFile_I(string path)
    {
        try
        {
            LoadFile(path);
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
    }

    static void LoadFile(string path)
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

        //тут я проверяю записи о каждом игроке, мб это стоит выкинуть в отдельный метод
        foreach (string oneplayer in file)
        {

            string[] onePlayerInfo = oneplayer.Split("|");

            if (onePlayerInfo.Length != 4)
            {
                throw new IndexOutOfRangeException("Неверный формат входного файла\nНедостаточно данных");
            }

            try
            {
                DeserialisationCheck(onePlayerInfo);
            }
            catch (FormatException e)
            {
                throw e;
            }
            string currentLogin = onePlayerInfo[0];

            Player currentPlayer = new Player(currentLogin);
            currentPlayer = currentPlayer.Deserialisation(currentPlayer,onePlayerInfo);
            AddToListAndDictionary(currentPlayer);
        } 
    }

    static void AddToListAndDictionary(Player tempPlayer)
    {
        ListPlayers.Add(tempPlayer);

        //вот тут возникает ошибка null, потому что что-то что я отправяляю сюда в итоге null, хотя хз что, ибо я ВСЕЕЕЕ ПРОВЕРИЛА Т_Т
        DictionaryPlayers.Add(tempPlayer.login, tempPlayer);
    }

    static void DeserialisationCheck(string[] tempData)
    {
        int tempLevel;
        int tempHealth;
        bool tempIsOnline;

        try   
        {
            tempLevel = TryConvert(tempData[1]);
            tempHealth = TryConvert(tempData[2]);
            tempIsOnline = Convert.ToBoolean(tempData[3]);
        }
        catch (FormatException e)
        {
            throw e;
        }
    }

    static int TryConvert(string tempData)
    {
        int correctData;
        
        if (int.TryParse(tempData, out int Data) == false)
        {
            throw new FormatException("Не верный формат входных данных");
        }

        correctData = Convert.ToInt32(tempData);
        return correctData;
    }

    static void UserInterface()
    {
        string AllComands = 
        """
        1 - Подключить игрока
        2 - Отключить игрока
        3 - Показать всех игроков
        4 - Найти игрока
        5 - Изменить характеристики
        6 - Показать информацию
        0 - Выход
        """;
        
        int UserCommand;
        do
        {
            Console.Write($"\n------------\n{AllComands}\n\n: ");
            UserCommand = strToint();
            if (UserCommand>=0 && UserCommand<=6)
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
            case 3:
                ShowListPlayers();
                break;
        }
    }
    
    static void ShowListPlayers()
    {
        foreach (Player player in ListPlayers)
        {
            Console.WriteLine(player.login);
        }
    }
}
