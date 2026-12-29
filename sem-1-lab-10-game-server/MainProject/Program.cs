using System.Diagnostics;
using System.Text;
namespace MainProject;

public class Player
{
    public string Login { get; }
    public int Level { get; private set; }
    public int Health { get; private set; }
    public bool IsOnline { get; private set; }
    public string InRoom { get; private set; }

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
        InRoom = "";
    }

    public string ShowInfo()
    {
        string status = "Offline";

        if (IsOnline)
        {
            status = "Online";
        }
        
        return (
            $"""

            Информация об игроке
            Логин:    {Login}
            Уровень:  {Level}
            Здоровье: {Health}
            Статус:   {status}
            Комната:  {InRoom}
            """);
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

    public void AddInRoom(string nameRoom)
    {   
        if (nameRoom.Trim() == "")
        {
            throw new InvalidPlayerParameterException("Нельзя переместить игрока в несуществующую комнату (имя - пустая строка)");
        }
        if (InRoom == nameRoom)
        {
            throw new AlreadyInThisRoomException($"Игрок уже находится в данной комнате.");
        }
        if (InRoom != "")
        {
            throw new AlreadyInRoomException($"Игрок уже находится в комнате {InRoom}.");
        }
        InRoom = nameRoom;
    }

    public void RemoveFromRoom(string nameRoom)
    {   
        if (InRoom != nameRoom)
        {
            throw new NotInThisRoomException($"Игрок не находится в данной комнате.");
        }
        
        InRoom = "";
    } 
}

public class GameRoom
{
    public string Name { get; }
    private List<Player> Members = new List<Player>();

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
        Members.Add(newPlayer);
    }

    public void RemovePlayer(Player oldPlayer)
    {
        if (!CheckLoginInRoom(oldPlayer))
        {
            throw new AlreadyExistSomethingException("Игрока с таким логином нет в комнате.");
        }
        oldPlayer.RemoveFromRoom(Name);
        Members.Remove(oldPlayer);
    }

    public bool CheckLoginInRoom(Player findPlayer)
    {
        foreach (Player memberPlayer in Members)
        {
            if (findPlayer.Login == memberPlayer.Login)
            {
                return true;
            }
        }
        return false;
    }

    public string ShowMembers()
    {
        StringBuilder members = new StringBuilder();

        foreach (Player player in Members)
        {
            members.Append(player.Login+Environment.NewLine);
        }

        return members.ToString();
    }

    public int CountMembers()
    {
        return Members.Count();
    }

    public void RemoveAllPlayers()
    {
        foreach (Player player in Members)
        {
            player.RemoveFromRoom(Name);
        }
        Members = new List<Player>();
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

public class AlreadyInRoomException : Exception
{
    public AlreadyInRoomException(string message) : base(message)
    {
    }
}

public class AlreadyInThisRoomException : Exception
{
    public AlreadyInThisRoomException(string message) : base(message)
    {
    }
}

public class NotInThisRoomException : Exception
{
    public NotInThisRoomException(string message) : base(message)
    {
    }
}

public class Program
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
        string fullPath = $"./{path}";

        //существование файла
        if (!File.Exists(fullPath))
        {
            throw new FileNotFoundException("Файл не найден.");
        }

        //чтение
        string[] file = File.ReadAllLines(fullPath);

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
            catch (Exception e) when (e is InvalidPlayerParameterException || e is AlreadyExistSomethingException)
            {
                string[] onePlayerErrors = e.Message.Split("\n");
                onePlayerErrors[0] = $"Строка {i+1}. "+onePlayerErrors[0];
                string errorMessage = string.Join($"\nСтрока {i+1}. ", onePlayerErrors);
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
        string findLogin = Input("Логин игрока, которого вы хотите найти");

        FindPlayer(findLogin);
        Console.WriteLine("Игрок с таким логином есть на сервере");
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

    static string Input(string phrase)
    {
        Console.Write(phrase+"\n: ");
        string input = Console.ReadLine();
        return input.Trim();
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
        10 - Показать членов игровой комнаты
        11 - Добавить игрока в комнату 
             (одновременно игрок только в одной комнате)
        12 - Удалить игрока из комнаты
        ──────
        13 - Сравнить производительность разных структур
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

                if (userCommand < 0 || userCommand > 13)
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
                ShowListPlayers_I();
                break;
            case 2:
                ConnectNewPlayer();
                break;
            case 3:
                DisconnectPlayer();
                break;
            case 4:
                FindPlayer_I();
                break;
            case 5:
                ShowPlayerInfo_I();
                break;
            case 6:
                ChangeParameter(); 
                break;
            case 7:
                ShowListGameRooms_I();
                break;
            case 8:
                CreateGameRoom();
                break;
            case 9:
                DeleteGameRoom();
                break;
            case 10:
                ShowMembersInGameRoom_I();
                break;
            case 11:
                AddPlayer();
                break;
            case 12:
                RemovePlayer();
                break;
            case 13:
                ResearchSearchSpeed();
                break;
        }
    }

    static void ConnectNewPlayer()
    {
        string newLogin = Input("Начинаем подключение игрока\nВведите логин");

        try
        {
            Player newPlayer = FindPlayer(newLogin);
            newPlayer.SetOnline();
        }
        catch (KeyNotFoundException)
        {
            string newLevel = Input("Начинаем подключение нового игрока.\nВведите уровень");

            string newHealth = Input("Введите здоровье");

            string newIsOnline = Input("Введите статус(онлайн true/false)");

            string[] newAllData = {newLogin,newLevel,newHealth,newIsOnline};

            CreatePlayer(newAllData);
        }      
    }

    static void DisconnectPlayer()
    {
        string oldLogin = Input("Начинаем отключение игрока\nВведите логин");

        Player oldPlayer = FindPlayer(oldLogin);
        oldPlayer.SetOffline();  
    }
    
    static void ShowListPlayers_I()
    {
        foreach (Player player in ListPlayers)
        {
            Console.WriteLine(player.Login);
        }
    }

    static void ShowPlayerInfo_I()
    {
        string infoLogin = Input("Введите логин");
        Player player = FindPlayer(infoLogin);

        Console.WriteLine(player.ShowInfo());
    }

    static void ChangeParameter()
    {
        string newLogin = Input("Введите логин");

        Player changePlayer = FindPlayer(newLogin);

        string newLevel = Input($"Введите уровень (старый: {changePlayer.Level})");
        string newHealth = Input($"Введите здоровье (старое: {changePlayer.Health})");
        string newIsOnline = Input($"Введите статус (старый: {changePlayer.IsOnline})");

        string[] newAllData = {newLogin,newLevel,newHealth,newIsOnline};

        changePlayer.ChangeParameter(newAllData);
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
        return DictionaryPlayers.ContainsKey(login);
    }



//#######


    static void ShowListGameRooms_I()
    {
        foreach (GameRoom room in ListGameRooms)
        {
            Console.WriteLine($"{room.Name}: {room.CountMembers()}");
        }
    }

    static void CreateGameRoom()
    {
        string nameGameRoom = Input("Введите имя Игровой Комнаты");

        if (CheckGameRoomName(nameGameRoom))
        {
            throw new AlreadyExistSomethingException("Игровая комната с таким именем уже есть в системе.");
        }

        GameRoom gameRoom = new GameRoom(nameGameRoom);
        ListGameRooms.Add(gameRoom);
    }

    static void DeleteGameRoom()
    {
        string nameGameRoom = Input("Введите имя Игровой Комнаты");

        if (!CheckGameRoomName(nameGameRoom))
        {
            throw new SomethingNotFoundException("Игровая комната не найдена.");
        }

        GameRoom gameRoom = FindGameRoom(nameGameRoom);

        gameRoom.RemoveAllPlayers();

        ListGameRooms.Remove(gameRoom);
    }

    static void AddPlayer()
    {
        if (ListGameRooms.Count == 0)
        {
            throw new SomethingNotFoundException("Не создано ни одной игровой комнаты.");
        }

        string nameGameRoom = Input("Введите имя Игровой Комнаты");
        string namePlayer = Input("Введите имя Игрока");

        GameRoom gameRoom = FindGameRoom(nameGameRoom);
        Player player = FindPlayer(namePlayer);

        try
        {
            player.AddInRoom(nameGameRoom);
            gameRoom.AddPlayer(player);
        }
        catch (AlreadyInRoomException e)
        {
            string succeed = Input(e.Message + Environment.NewLine + "Вы желаете переместить игрока (y/n)");

            GameRoom currentGameRoom = FindGameRoom(player.InRoom);

            if (succeed == "y")
            {
                currentGameRoom.RemovePlayer(player);
                player.AddInRoom(nameGameRoom);
                gameRoom.AddPlayer(player);
            }
        }
    }

    static void RemovePlayer()
    {
        if (ListGameRooms.Count == 0)
        {
            throw new SomethingNotFoundException("Не создано ни одной игровой комнаты.");
        }

        string nameGameRoom = Input("Введите имя Игровой Комнаты");
        string namePlayer = Input("Введите имя Игрока");

        GameRoom gameRoom = FindGameRoom(nameGameRoom);
        Player player = FindPlayer(namePlayer);
        gameRoom.RemovePlayer(player);
    }

    static void ShowMembersInGameRoom_I()
    {
        string nameGameRoom = Input("Введите имя Игровой Комнаты");
        GameRoom gameRoom = FindGameRoom(nameGameRoom);
        Console.WriteLine(gameRoom.ShowMembers());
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
