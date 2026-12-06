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

    public void Deserialisation(string[] tempData)
    {
        DeserialisationCheck(tempData, out int tempLevel, out int tempHealth, out bool tempIsOnline);
        DeserialisationCreate(tempLevel, tempHealth, tempIsOnline);
    }


    public void DeserialisationCreate(int tempLevel, int tempHealth, bool tempIsOnline)
    {
        this.level = tempLevel;
        this.health = tempHealth;
        this.isOnline = tempIsOnline;
    }


    public void DeserialisationCheck(string[] tempData, out int tempLevel, out int tempHealth, out bool tempIsOnline)
    {
        try   
        {
            tempLevel = Program.TryConvert(tempData[1]);
            tempHealth = Program.TryConvert(tempData[2]);
            tempIsOnline = Convert.ToBoolean(tempData[3]);
        }
        catch (FormatException e)
        {
            throw e;
        }
    }
}

//проверка файла
public class FileErrorFormatException : Exception
{
    public FileErrorFormatException(string message) : base(message)
    {
    }
}

//проверка наличия параметра
public class VoidParameter : Exception
{
    public VoidParameter(string message) : base(message)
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
        catch (FileErrorFormatException e)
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
        string ful_path = $"./{path}";

        if (File.Exists(ful_path) == false)
        {
            throw new FileNotFoundException("Файл не найден");
        }

        string[] file = File.ReadAllLines(ful_path);

        if (file[0].Contains("|")==false)
        {
            throw new FileErrorFormatException("Неверный формат входного файла");
        }

        foreach (string oneplayer in file)
        {
            string[] onePlayerInfo = oneplayer.Split("|");

            if (onePlayerInfo.Length != 4)
            {
                throw new IndexOutOfRangeException("Неверный формат входного файла\nНедостаточно данных");
            }

            try
            {
                CreatePlayer(onePlayerInfo);
            }
                catch (FormatException e)
                {
                    throw e;
                }

                
        } 
    }

    static void CheckFile(string path)
    {
        string ful_path = $"./{path}";

        //существование файла
        if (File.Exists(ful_path) == false)
        {
            throw new FileNotFoundException("Файл не найден.");
        }

        //чтение
        string[] file = File.ReadAllLines(ful_path);

        if (file.Length == 0)
        {
            throw new IndexOutOfRangeException("Отсутствуют записи об игроках. Файл пустой.");
        }

        //проверяем каждую строку
        foreach (string oneplayer in file)
        {
            if (oneplayer.Count('|') != 3)
            {
                throw new FileErrorFormatException("Неверный формат входных данных. Отсутствуют разделители.");
            }

            string[] onePlayerInfo = oneplayer.Split('|');

            if (onePlayerInfo[0].Trim() == "")
            {
                throw new VoidParameter("У игрока отсутствует Логин");
            }

            if (onePlayerInfo[1].Trim() == "")
            {
                throw new VoidParameter("У игрока отсутствует Уровень");
            }

            if (onePlayerInfo[2].Trim() == "")
            {
                throw new VoidParameter("У игрока отсутствует Здоровье");
            }

            if (onePlayerInfo[3].Trim() == "")
            {
                throw new VoidParameter("У игрока отсутствует Статус Онлайна");
            }

            if (!int.TryParse(onePlayerInfo[1], out int level))
            {
                throw new FormatException("Неверный формат входных данных. Уровень представлен не int");
            }
            
            if (!int.TryParse(onePlayerInfo[2], out int health))
            {
                throw new FormatException("Неверный формат входных данных. Здоровье представлено не int");
            }

            if (!bool.TryParse(onePlayerInfo[3], out bool isOnline))
            {
                throw new FormatException("Неверный формат входных данных. Статус онлайна представлен не bool");
            }
        }
    }

    static void CreatePlayer(string[] tempPlayerInfo)
    {
        Player tempPlayer = new Player(tempPlayerInfo[0]);

        try
        {
            tempPlayer.Deserialisation(tempPlayerInfo);
        }
            catch (FormatException e)
            {
                throw e;
            }
        
        AddToListAndDictionary(tempPlayer);
    }

    static void AddToListAndDictionary(Player tempPlayer)
    {
        ListPlayers.Add(tempPlayer);
        DictionaryPlayers.Add(tempPlayer.login, tempPlayer);
    }

    static void DeleteFromListAndDictionary(Player tempPlayer)
    {
        ListPlayers.Remove(tempPlayer);
        DictionaryPlayers.Remove(tempPlayer.login);
    }

    static void FindPlayer_I()
    {
        Console.Write("Логин игрока, которого вы хотите найти\n: ");
        string findLogin = Console.ReadLine();

        try
        {
            FindPlayer(findLogin);
            Console.WriteLine("Игрок с таким логином есть на сервере");
        }
        catch (KeyNotFoundException e)
        {
            Console.Write(e.Message);
        }
    }
    static Player FindPlayer(string tempLogin)
    {
        if (!DictionaryPlayers.ContainsKey(tempLogin))
        {
            throw new KeyNotFoundException("Нет игрока с таким логином");
        }
        Player tempPlayer = DictionaryPlayers[tempLogin];
        return tempPlayer;
        
    }

    public static int TryConvert(string tempData)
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
                try
                {
                    Commands(UserCommand);
                }
                    catch (FormatException e)
                    {
                        Console.WriteLine(e.Message);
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
                ConnectNewPlayer_I();
                break;
            case 2:
                DisconnectPlayer_I();
                break;
            case 3:
                ShowListPlayers();
                break;
            case 4:
                FindPlayer_I();
                break;
            case 5:
                ChangeParameter_I();
                break;
            case 6:
                ShowPlayerInfo_I();
                break;
        }
    }

    //сделать проверку, что такого логина еще не существует
    static void ConnectNewPlayer_I()
    {
        Console.Write("Начинаем подключение игрока\nВведите логин\n: ");
        string newLogin = Console.ReadLine();

        Console.Write("Введите уровень\n: ");
        string newLevel = Console.ReadLine();

        Console.Write("Введите здоровье\n: ");
        string newHealth = Console.ReadLine();

        Console.Write("Введите статус(онлайн true/false)\n: ");
        string newIsOnline = Console.ReadLine();
        string[] newAllData = {newLogin,newLevel,newHealth,newIsOnline};

        CreatePlayer(newAllData);
    }


    static void DisconnectPlayer_I()
    {
        Console.Write("Начинаем отключение игрока\nВведите логин\n: ");
        string oldLogin = Console.ReadLine();

        try
        {
            Player oldPlayer = FindPlayer(oldLogin);
            DeleteFromListAndDictionary(oldPlayer);
            Console.WriteLine("Игрок успешно удален");
        }
        catch (KeyNotFoundException e)
        {
            Console.WriteLine(e.Message);
        }
        
    }
    
    static void ShowListPlayers()
    {
        foreach (Player player in ListPlayers)
        {
            Console.WriteLine(player.login);
        }
    }

    static void ShowPlayerInfo(Player tempPlayer)
    {
        string status = "Offline";

        if (tempPlayer.isOnline)
        {
            status = "Online";
        }
        Console.Write(
            $"""
            Информация об игроке
            Логин: {tempPlayer.login}
            Уровень: {tempPlayer.level}
            Здоровье: {tempPlayer.health}
            Статус: {status}
            """);
    }

    static void ShowPlayerInfo_I()
    {
        Console.Write("Введите логин\n: ");
        string infoLogin = Console.ReadLine();

        Player infoPlayer;
        try
        {
            infoPlayer = FindPlayer(infoLogin);
            ShowPlayerInfo(infoPlayer);
        }
        catch (KeyNotFoundException e)
        {
            Console.WriteLine(e.Message);
        }
    }

    //надо как-нибудь вынести всю эту работу с логином игрока в другое место
    static void ChangeParameter_I()
    {
        Console.Write("Введите логин\n: ");
        string changeLogin = Console.ReadLine();

        Player changePlayer;
        try
        {
            changePlayer = FindPlayer(changeLogin);
            ChangeParameter(changePlayer);
        }
        catch (KeyNotFoundException e)
        {
            Console.WriteLine(e.Message);
        }
    }

    static void ChangeParameter(Player tempPlayer)
    {
        
        string newLogin = tempPlayer.login;

        Console.Write($"Введите уровень (старый: {tempPlayer.level})\n: ");
        string newLevel = Console.ReadLine();

        Console.Write($"Введите здоровье (старое: {tempPlayer.health})\n: ");
        string newHealth = Console.ReadLine();

        Console.Write($"Введите статус (старый: {tempPlayer.isOnline})\n: ");
        string newIsOnline = Console.ReadLine();
        string[] newAllData = {newLogin,newLevel,newHealth,newIsOnline};

        DeleteFromListAndDictionary(FindPlayer(newLogin));
        CreatePlayer(newAllData);
        
    }
}
