using System.Collections.Generic;
using Microsoft.VisualBasic;
using System.Diagnostics;
using System.Text;
namespace MainProject;

public class Player
{
    public string Login { get; }
    public int Level { get; private set; }
    public int Health { get; private set; }
    public bool IsOnline { get; private set; }

    public Player(string[] playerInfo)
    {
        if (playerInfo == null)
        {
            throw new FileErrorFormatException("Не переданы входные данные");
        }
        if (playerInfo.Length != 4)
        {
            throw new FileErrorFormatException("Неверное количество входных данных.");
        }
        
        CheckStructPlayer(playerInfo);
        Login = playerInfo[0].Trim();

        if (Program.CheckLoginPlayer(Login))
        {
            throw new AlreadyExistSomethingException("Игрок с таким логином уже есть в системе.");
        }

        CheckPlayerInfo(playerInfo);

        Level = Convert.ToInt32(playerInfo[1].Trim());
        Health = Convert.ToInt32(playerInfo[2].Trim());
        IsOnline = Convert.ToBoolean(playerInfo[3].Trim());
    }



// проверяет данные, чтобы они аварийно не завершали программу
    private void CheckStructPlayer(string[] tempPlayerInfo)
    {
        List<string> onePlayerErrors = new List<string>();

        if (tempPlayerInfo[0].Trim() == "")
        {
            onePlayerErrors.Add("Отсутствует Логин");
        }

        if (tempPlayerInfo[1].Trim() == "")
        {
            onePlayerErrors.Add("Отсутствует Уровень");
        }
        else if (!int.TryParse(tempPlayerInfo[1], out _))
        {
            onePlayerErrors.Add("Неверный формат входных данных. Уровень представлен не int");
        }

        if (tempPlayerInfo[2].Trim() == "")
        {
            onePlayerErrors.Add("Отсутствует Здоровье");
        }
        else if (!int.TryParse(tempPlayerInfo[2], out _))
        {
            onePlayerErrors.Add("Неверный формат входных данных. Здоровье представлено не int");
        }

        if (tempPlayerInfo[3].Trim() == "")
        {
            onePlayerErrors.Add("Отсутствует Статус Онлайна");
        }
        else if (!bool.TryParse(tempPlayerInfo[3], out _))
        {
            onePlayerErrors.Add("Неверный формат входных данных. Статус онлайна представлен не bool");
        }
        
        if (onePlayerErrors.Count != 0)
        {
            string errorMessage = string.Join("\n", onePlayerErrors);
            throw new InvalidPlayerParameterException(errorMessage);
        }
    }

// проверяет данные, чтобы они не нарушали логику работы программы
    private void CheckPlayerInfo(string[] tempPlayerInfo)
    {
        int tempLevel = Convert.ToInt32(tempPlayerInfo[1].Trim());
        int tempHealth = Convert.ToInt32(tempPlayerInfo[2].Trim());

        string errors = "";
        bool wasErr = false;

        if (tempHealth < 0)
        {
            errors = errors+"Здоровье не может быть отрицательным.\n";
            wasErr = true;
        }
        if (tempLevel < 0)
        {
            errors = errors+"Уровень не может быть отрицательным.\n";
            wasErr = true;
            
        }

        if (wasErr)
        {
            throw new InvalidPlayerParameterException(errors);
        }
    }

    public void ChangeParameter(string[] newPlayerInfo)
    {
        if (newPlayerInfo == null)
        {
            throw new FileErrorFormatException("Не переданы входные данные");
        }
        if (newPlayerInfo.Length != 4)
        {
            throw new FileErrorFormatException("Неверное количество входных данных.");
        }

        CheckStructPlayer(newPlayerInfo);
        CheckPlayerInfo(newPlayerInfo);

        Level = Convert.ToInt32(newPlayerInfo[1].Trim());
        Health = Convert.ToInt32(newPlayerInfo[2].Trim());
        IsOnline = Convert.ToBoolean(newPlayerInfo[3].Trim());
    }

    public void SetOnline()
    {
        IsOnline = true;
    }

    public void SetOffline()
    {
        IsOnline  = false;
    }
}

public class GameRoom
{
    public string Name { get; }
    private List<Player> Room = new List<Player>();

    public GameRoom(string newName)
    {
        if (newName.Trim() == "")
        {
            throw new InvalidPlayerParameterException("Нельзя сделать пустую строку именем Игровой комнаты");
        }
        Name = newName.Trim();
    }

    public void AddPlayer(Player newPlayer)
    {
        if (CheckLoginInRoom(newPlayer))
        {
            throw new AlreadyExistSomethingException("Игрок с таким логином уже есть в комнате.");
        }
        Room.Add(newPlayer);
    }

    public void RemovePlayer(Player oldPlayer)
    {
        if (!CheckLoginInRoom(oldPlayer))
        {
            throw new AlreadyExistSomethingException("Игрока с таким логином нет в комнате.");
        }
        Room.Remove(oldPlayer);
    }

    public bool CheckLoginInRoom(Player findPlayer)
    {
        foreach (Player mebmerPlayer in Room)
        {
            if (findPlayer.Login == mebmerPlayer.Login)
            {
                return true;
            }
        }
        return false;
    }

    public string ShowMembers()
    {
        StringBuilder members = new StringBuilder();

        foreach (Player player in Room)
        {
            members.Append(player.Login+Environment.NewLine);
        }

        return members.ToString();
    }

    public int CountMembers()
    {
        return Room.Count();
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
public class AlreadyExistSomethingException : Exception
{
    public AlreadyExistSomethingException(string message) : base(message)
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

public class SomethingNotFoundException : Exception
{
    public SomethingNotFoundException(string message) : base(message)
    {
    }
}

class Program
{
    public static List<Player> ListPlayers = new List<Player>();

    public static Dictionary<string, Player> DictionaryPlayers = new Dictionary<string, Player>();

    public static List<GameRoom> ListGameRooms = new List<GameRoom>();

    static void Main()
    {
        string path = "players.csv";
        try
        {
            LoadFile(path);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
        UserInterface();
    }

    static void LoadFile(string path)
    {
        string fulPath = $"./{path}";

        //существование файла
        if (!File.Exists(fulPath))
        {
            throw new FileNotFoundException("Файл не найден.");
        }

        //чтение
        string[] file = File.ReadAllLines(fulPath);

        if (file.Length == 0)
        {
            throw new FileErrorFormatException("Отсутствуют записи об игроках. Файл пустой.");
        }

        CheckStructPlayerFromFile(file);
    }
    
    static void CheckStructPlayerFromFile(string[] file)
    {   
        List<string> allPlayersErrors = new List<string>();

        for (int i=0; i<file.Length; i++)
        {
            string oneplayer = file[i];
            if (oneplayer.Count('|') != 3)
            {
                throw new FileErrorFormatException("Неверный формат входных данных. Отсутствуют разделители.");
            }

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
                allPlayersErrors.Add(errorMessage);
            }
        }
        if (allPlayersErrors.Count != 0)
        {
            string errorMessage = string.Join("\n", allPlayersErrors);
            throw new InvalidPlayerParameterException(errorMessage);
        }
    }

    static void CreatePlayer(string[] tempPlayerInfo)
    {
        Player tempPlayer = new Player(tempPlayerInfo);
        AddToListAndDictionary(tempPlayer);
    }

    static void AddToListAndDictionary(Player tempPlayer)
    {
        ListPlayers.Add(tempPlayer);
        DictionaryPlayers.Add(tempPlayer.Login, tempPlayer);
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
            throw new KeyNotFoundException("Игрок не найден.");
        }
        Player tempPlayer = DictionaryPlayers[tempLogin];
        return tempPlayer;   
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

    static void UserInterface()
    {
        string allComands = 
        """

        ▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄▄
         1 - Показать всех игроков
         2 - Подключить игрока
         3 - Отключить игрока
         4 - Найти игрока
         5 - Показать информацию об игроке
         6 - Изменить характеристики
        ──────
         7 - Показать все игровые комнаты
         8 - Создать игровую комнату
         9 - Удалить игровую комнату
        10 - Добавить игрока в комнату 
             (одновременно игрок только в одной комнате)
        11 - Удалить игрока из комнаты
        ──────
        12 - Сравнить производительность разных структур
        ──────
         0 - Выход
        

        """;
        
        int userCommand;
        do
        { 
            Console.Write(allComands);

            userCommand = -1;

            while (userCommand == -1)
            {
                userCommand = strToint();

                if (userCommand < 0 || userCommand > 12)
                {
                    userCommand = -1;
                    Console.WriteLine("Ввод несуществующей команды.");
                }
            }
            
            Console.WriteLine("\n");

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

    static void Commands(int tempCommand)
    {
        switch (tempCommand)
        {
            case 1:
                ShowListPlayers();
                break;
            case 2:
                ConnectNewPlayer_I();
                break;
            case 3:
                DisconnectPlayer_I();
                break;
            case 4:
                FindPlayer_I();
                break;
            case 5:
                ShowPlayerInfo_I();
                break;
            case 6:
                ChangeParameter_I(); 
                break;
            case 7:
                ShowListGameRooms_I();
                break;
            case 8:
                CreateGameRoom_I();
                break;
            case 10:
                AddPlayer_I();
                break;
            case 11:
                ResearchSearchSpeed();
                break;
        }
    }

    static void ConnectNewPlayer_I()
    {
        Console.Write("Начинаем подключение игрока\nВведите логин\n: ");
        string newLogin = Console.ReadLine();

        try
        {
            Player newPlayer = FindPlayer(newLogin);
            newPlayer.SetOnline();
        }
        catch (KeyNotFoundException)
        {
            Console.WriteLine("Начинаем подключение нового игрока.");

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
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }

        
    }

    static void DisconnectPlayer_I()
    {
        Console.Write("Начинаем отключение игрока\nВведите логин\n: ");
        string oldLogin = Console.ReadLine().Trim();

        try
        {
            Player oldPlayer = FindPlayer(oldLogin);
            oldPlayer.SetOffline();
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
        
    }
    
    static void ShowListPlayers()
    {
        foreach (Player player in ListPlayers)
        {
            Console.WriteLine(player.Login);
        }
    }

    static void ShowPlayerInfo(Player tempPlayer)
    {
        string status = "Offline";

        if (tempPlayer.IsOnline)
        {
            status = "Online";
        }
        Console.WriteLine(
            $"""

            Информация об игроке
            Логин: {tempPlayer.Login}
            Уровень: {tempPlayer.Level}
            Здоровье: {tempPlayer.Health}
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

    static void ChangeParameter_I()
    {
        Console.Write("Введите логин\n: ");
        string newLogin = Console.ReadLine();

        Player changePlayer;

        try
        {
            changePlayer = FindPlayer(newLogin);

            Console.Write($"Введите уровень (старый: {changePlayer.Level})\n: ");
            string newLevel = Console.ReadLine();

            Console.Write($"Введите здоровье (старое: {changePlayer.Health})\n: ");
            string newHealth = Console.ReadLine();

            Console.Write($"Введите статус (старый: {changePlayer.IsOnline})\n: ");
            string newIsOnline = Console.ReadLine();

            string[] newAllData = {newLogin,newLevel,newHealth,newIsOnline};

            changePlayer.ChangeParameter(newAllData);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }

    static void ResearchSearchSpeed()
    {
        string testLogin = ListPlayers[ListPlayers.Count-1].Login;
        int iterations = 10000;

        Stopwatch stopwatch = new Stopwatch();

        //поиск через List
        stopwatch.Start();

        for (int i = 0; i < iterations; i++)
        {
            foreach (Player player in ListPlayers)
            {
                if (player.Login == testLogin)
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

    public static bool CheckLoginPlayer(string login)
    {
        if (DictionaryPlayers.ContainsKey(login))
        {
            return true;
        }
        return false;
    }

//#######
//#######

    static void ShowListGameRooms_I()
    {
        foreach (GameRoom room in ListGameRooms)
        {
            Console.WriteLine($"{room.Name}: {room.CountMembers()}");
        }
    }

//смешала интерфейс и бизнес логики
    static void CreateGameRoom_I()
    {
        Console.Write("Введите имя Игровой Комнаты\n: ");
        string nameGameRoom = Console.ReadLine();

        if (CheckGameRoomName(nameGameRoom))
        {
            throw new AlreadyExistSomethingException("Игровая комната с таким именем уже есть в системе.");
        }

        GameRoom gameRoom = new GameRoom(nameGameRoom);
        ListGameRooms.Add(gameRoom);
    }

    static void AddPlayer_I()
    {
        Console.Write("Введите имя Игровой Комнаты\n: ");
        string nameGameRoom = Console.ReadLine();

        Console.Write("Введите имя Игрока\n: ");
        string namePlayer = Console.ReadLine();

        AddPlayer(nameGameRoom, namePlayer);
    }

    static void AddPlayer(string nameGameRoom, string namePlayer)
    {
        GameRoom gameRoom = FindGameRoom(nameGameRoom);
        Player player = FindPlayer(namePlayer);
        gameRoom.AddPlayer(player);
    }

    static GameRoom FindGameRoom(string name)
    {
        foreach (GameRoom gameRoom in ListGameRooms)
        {
            if (name.Trim() == gameRoom.Name)
            {
                return gameRoom;
            }
        }
        throw new SomethingNotFoundException("Игровая комната не найдена.");
    }

    public static bool CheckGameRoomName(string name)
    {
        foreach (GameRoom gameRoom in ListGameRooms)
        {
            if (name.Trim() == gameRoom.Name)
            {
                return true;
            }
        }
        return false;
    }
}
