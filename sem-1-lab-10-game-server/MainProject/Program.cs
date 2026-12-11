using System.Collections.Generic;
using Microsoft.VisualBasic;
using System.Diagnostics;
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


    public bool CheckLogin()
    {
        if (Program.DictionaryPlayers.ContainsKey(login))
        {
            return false;
        }
        return true;
    }

    public void CheckStructPlayer(string[] tempPlayerInfo)
    {
        List<string> OnePlayerErrors = new List<string>();

        if (tempPlayerInfo[0].Trim() == "")
        {
            OnePlayerErrors.Add("Отсутствует Логин");
        }

        tempPlayerInfo[0] = tempPlayerInfo[0].Trim();

        if (tempPlayerInfo[1].Trim() == "")
        {
            OnePlayerErrors.Add("Отсутствует Уровень");
        }
        else if (!int.TryParse(tempPlayerInfo[1], out _))
        {
            OnePlayerErrors.Add("Неверный формат входных данных. Уровень представлен не int");
        }

        if (tempPlayerInfo[2].Trim() == "")
        {
            OnePlayerErrors.Add("Отсутствует Здоровье");
        }
        else if (!int.TryParse(tempPlayerInfo[2], out _))
        {
            OnePlayerErrors.Add("Неверный формат входных данных. Здоровье представлено не int");
        }

        if (tempPlayerInfo[3].Trim() == "")
        {
            OnePlayerErrors.Add("Отсутствует Статус Онлайна");
        }
        else if (!bool.TryParse(tempPlayerInfo[3], out _))
        {
            OnePlayerErrors.Add("Неверный формат входных данных. Статус онлайна представлен не bool");
        }
        
        if (OnePlayerErrors.Count != 0)
        {
            string errorMessage = string.Join("\n", OnePlayerErrors);
            throw new InvalidPlayerParameterException(errorMessage);
        }
    }

    public void Deserialisation(int tempLevel, int tempHealth, bool tempIsOnline)
    {
        this.level = tempLevel;
        this.health = tempHealth;
        this.isOnline = tempIsOnline;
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
public class AlreadyExistPlayerException : Exception
{
    public AlreadyExistPlayerException(string message) : base(message)
    {
    }
}

//неправильный формат входных данных
public class InvalidPlayerParameterException : Exception
{
    public InvalidPlayerParameterException(string message) : base(message)
    {
    }
}


class Program
{
    public static List<Player> ListPlayers = new List<Player>();

    public static Dictionary<string, Player> DictionaryPlayers = new Dictionary<string, Player>();

    static void Main()
    {
        string path = "players.csv";
        try
        {
            CheckFileStruct(path);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
        UserInterface();
    }

    static void CheckFileStruct(string path)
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
            throw new FileErrorFormatException("Отсутствуют записи об игроках. Файл пустой.");
        }

        CheckStructPlayerFromFile(file);
    }
    
    static void CheckStructPlayerFromFile(string[] file)
    {   
        List<string> AllPlayersErrors = new List<string>();

        for (int i=0; i<file.Length; i++)
        {
            string oneplayer = file[i];
            if (oneplayer.Count('|') != 3)
            {
                throw new FileErrorFormatException("Неверный формат входных данных. Отсутствуют разделители.");
            }
            //можно тоже сделать сборщик ошибок, чтобы в итоге было: Отсутствуют разделители в строках ...
            string[] onePlayerInfo = oneplayer.Split('|');

            try
            {
                CreatePlayer(onePlayerInfo);
            }
            catch (InvalidPlayerParameterException e)
            {
                string[] OnePlayerErrors = e.Message.Split("\n");
                OnePlayerErrors[0] = $"Строка {i+1}. "+OnePlayerErrors[0];
                string errorMessage = string.Join($"\nСтрока {i+1}. ", OnePlayerErrors);
                AllPlayersErrors.Add(errorMessage);
            }
        }
        if (AllPlayersErrors.Count != 0)
        {
            string errorMessage = string.Join("\n", AllPlayersErrors);
            throw new InvalidPlayerParameterException(errorMessage);
        }
    }

    static void CreatePlayer(string[] tempPlayerInfo)
    {
        Player tempPlayer = new Player(tempPlayerInfo[0]);

        tempPlayer.CheckStructPlayer(tempPlayerInfo);

        if (tempPlayer.CheckLogin())
        {
            int tempLevel = Convert.ToInt32(tempPlayerInfo[1]);
            int tempHealth = Convert.ToInt32(tempPlayerInfo[2]);
            bool tempIsOnline = Convert.ToBoolean(tempPlayerInfo[3]);

            tempPlayer.Deserialisation(tempLevel,tempHealth,tempIsOnline);
            
            AddToListAndDictionary(tempPlayer);
        }

        else
        {
            throw new AlreadyExistPlayerException("Игрок с таким логином уже есть в системе.");
        }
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
        7 - Сравнить производительность разных структур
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
            case 7:
                ResearchSearchSpeed();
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

        try
        {
            CreatePlayer(newAllData);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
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

    static void ResearchSearchSpeed()
    {
        string testLogin = ListPlayers[ListPlayers.Count-1].login;
        int iterations = 10000;

        Stopwatch stopwatch = new Stopwatch();

        //поиск через List
        stopwatch.Start();

        for (int i = 0; i < iterations; i++)
        {
            foreach (Player player in ListPlayers)
            {
                if (player.login == testLogin)
                {
                    break;
                }
            }
        }

        stopwatch.Stop();
        Console.WriteLine($"Поиск через List: {stopwatch.Elapsed.TotalMilliseconds} мс");

        //поиск через Dictionary
        stopwatch.Restart();

        for (int i = 0; i < iterations; i++)
        {
            if (DictionaryPlayers.ContainsKey(testLogin))
            {
                Player foundPlayer = DictionaryPlayers[testLogin];
            }
        }

        stopwatch.Stop();
        Console.WriteLine($"Поиск через Dictionary: {stopwatch.Elapsed.TotalMilliseconds} мс");
    }
}
