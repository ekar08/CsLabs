using System.Text;
using GameReplay;

public class WorldNotFormatException : Exception
{
    public WorldNotFormatException(string message) : base(message)
    {
    }
}

internal static class Program
{
    private static void Main()
    {
        try
        {
            ReplayScreen.Run(new Session());
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }
}

public static class StringBuiderExtention
{
    public static void AppendGameEvent(this StringBuilder LogText, string log)
    {
        LogText.Append(log);
    }
}

public class Player
{
    public int maxHealth { get; }
    public int Health { get; private set;  }
    public int ChangeHealth(int change)
    {
        int oldHealth = Health;
        Health += change;
        
        if (Health > maxHealth)
        {
            Health = maxHealth;
        }
        if (Health < 0)
        {
            Health = 0;
        }

        return Health - oldHealth;
    }

    public Player()
    {
        maxHealth = 30;
        Health = maxHealth;
    }
}

public abstract class GameObject
{
    public ReplayCell Position { get; }
    public abstract char MapSymbol { get; protected set;}
    public abstract string Interact(Player player);
    public abstract bool isUpdate {get; set;}

    public GameObject(ReplayCell objectsPos)
    {
        Position = objectsPos;
    }
}

public class NotInteractive : GameObject
{
    public NotInteractive(ReplayCell objectsPos, char symbol) : base(objectsPos)
    {
        MapSymbol = symbol;
        isUpdate = false;
    }
    public override bool isUpdate {get; set;}
    public override char MapSymbol { get; protected set; }

    public override string Interact(Player player)
    {
        return "Объект для взаимодействия отсутствует.";
    }

}
public class Monster : GameObject
{

    public override char MapSymbol { get; protected set;}

    public Monster(ReplayCell objectsPos) : base(objectsPos)
    {
        MapSymbol = 'M';
        isUpdate = false;
    }
    public override bool isUpdate {get; set;}
    public override string Interact(Player player)
    {
        string LogText;
        int changeHealth = player.ChangeHealth(-10);
        if (changeHealth == -10)
        {
            
            LogText = $"Монстр нанёс {changeHealth*(-1)} урона. Здоровье: {player.Health}.";
        }
        else
        {
            LogText = $"Монстр атаковал. Здоровье: {player.Health}.";
        }

        return LogText;
    }

}

public class Fire : GameObject
{
    public override char MapSymbol { get; protected set; }

    public Fire(ReplayCell objectsPos) : base(objectsPos)
    {
        MapSymbol = 'F';
        isUpdate = false;
    }
    public override bool isUpdate {get; set;}
    public override string Interact(Player player)
    {
        string LogText;
        int changeHealth = player.ChangeHealth(5);
        if (changeHealth == 0)
        {
            LogText = $"У игрока уже полное здоровье.";
        }
        else
        {
            LogText = $"Костёр восстановил {changeHealth} здоровья. Здоровье: {player.Health}.";
        }

        return LogText;
    }
}

public class Chest : GameObject
{
    public bool isOpen;

    public override char MapSymbol { get; protected set; }

    public Chest(ReplayCell objectsPos) : base(objectsPos)
    {
        isOpen = false;
        MapSymbol = 'C';
        isUpdate = false;
    }
    public override bool isUpdate {get; set;}
    public override string Interact(Player player)
    {
        string LogText;

        if (isOpen)
        {
            
            LogText = $"Сундук уже открыт.";
        }
        else
        {
            LogText = $"Сундук открыт.";
            isOpen = true;
            isUpdate = true;
            MapSymbol = 'c';

        }

        return LogText;
    }

}


public class Trap : GameObject
{
    public bool isOpen;

    public override char MapSymbol { get; protected set; }

    public Trap(ReplayCell objectsPos) : base(objectsPos)
    {
        isOpen = false;
        MapSymbol = 'T';
        isUpdate = false;
    }
    public override bool isUpdate {get; set;}
    public override string Interact(Player player)
    {
        string LogText;

        if (isOpen)
        {
            LogText = $"Ловушка уже сработала. Здоровье: {player.Health}.";
        }
        else
        {
            isOpen = true;
            isUpdate = true;
            MapSymbol = 't';

            int changeHealth = player.ChangeHealth(-15);
            if (changeHealth == -15)
            {
                LogText = $"Ловушка нанесла {changeHealth*(-1)} урона. Здоровье: {player.Health}.";
            }
            else
            {
                LogText = $"Ловушка травмировала. Здоровье: {player.Health}.";
            }
        }

        return LogText;
    }
}


sealed class Session : IReplaySession //IReplaySession - интерфейс, который мы реализуем
{
    private string[] wordRowList;
    static private ReplayCell[] interactionsList;
    private int _step = -1;
    public Player player = new Player();
    private List<GameObject> ListGameObjects;
    private StringBuilder AllLogs = new StringBuilder();
    public ReplayFrame GetFrame()
    {
        ReplayCell? sessionCell = GetReplayCell();
        ReplayFrame currentFrame = new ReplayFrame(wordRowList.ToArray(),player.Health,_step+1,interactionsList.Length,sessionCell,AllLogs.ToString());

        return currentFrame;
    }

    public Session()
    {
        interactionsList = LoadFileInteractions("interactions.txt");
        wordRowList = LoadFileWorld("world.txt");
        ListGameObjects = LoadGameObjects();
        player = new Player();
    }
    public void Step() 
    {   
        if (_step < interactionsList.Length-1)
        {
            _step++;
            ReplayCell sessionCell = interactionsList[_step];
            

            StringBuilder sessionLog = new StringBuilder();
            sessionLog.Append($"Ход {_step+1} | ({sessionCell.X}, {sessionCell.Y}) | ");
            
            GameObject? sessionGameObject = FindGameObject(sessionCell);

            if (sessionGameObject != null)
            {
                sessionLog.Append($"{sessionGameObject.Interact(player)}");

                ChangeMap(sessionGameObject);
            }

            else
            {
                sessionLog.Append("Объект для взаимодействия отсутствует.");
            }

            sessionLog.Append(Environment.NewLine);
            AllLogs.AppendGameEvent(sessionLog.ToString());

            if (_step == interactionsList.Length - 1)
            {
                AllLogs.AppendGameEvent($"Итоговое здоровье: {player.Health}.");
                File.WriteAllText("game.log", AllLogs.ToString());
            }
        }
        
    }

    public void ChangeMap(GameObject changeGameObject)
    {
        if (changeGameObject.isUpdate)
        {
            int changeX = changeGameObject.Position.X;
            int changeY = changeGameObject.Position.Y;

            char changeMapSymbol = wordRowList[changeY][changeX];
            
            if (changeGameObject.MapSymbol != changeMapSymbol)
            {
                StringBuilder newRow = new StringBuilder(wordRowList[changeY]);
                newRow[changeX] = changeGameObject.MapSymbol;
                wordRowList[changeY] = newRow.ToString();
            }
            changeGameObject.isUpdate = false;
        }
    }
    
    public ReplayCell? GetReplayCell()
    {
        if (_step >= 0 && _step < interactionsList.Length)
        {
            ReplayCell? sessionCell = interactionsList[_step];
            return sessionCell;
        }
        return null;
    }
    
    static ReplayCell[] LoadFileInteractions(string path)
    {
        string fulPathToFile = Path.Combine(AppContext.BaseDirectory, path);

        if (!File.Exists(fulPathToFile))
        {
            throw new FileNotFoundException("Файл не найден");
        }

        string[] fileLines = File.ReadAllLines(fulPathToFile);

        if (fileLines.Length == 0)
        {
            throw new WorldNotFormatException("Файл взаимодействий пуст.");
        }

        ReplayCell[] allPositions = new ReplayCell[fileLines.Length];

        for (int i=0; i<allPositions.Length; i++)
        {
            if (!fileLines[i].Contains('|'))
            {
                throw new WorldNotFormatException("Отсутствуют разделители.");
            }

            string[] allPosInStr = fileLines[i].Split('|');

            if (allPosInStr.Length != 2)
            {
                throw new WorldNotFormatException("Неверное количество разделителей.");
            }
            allPositions[i] = new ReplayCell{X = Convert.ToInt32(allPosInStr[0]), Y = Convert.ToInt32(allPosInStr[1])};
        }

        return allPositions;

    }

    static string[] LoadFileWorld(string path)
    {
        string fulPathToFile = Path.Combine(AppContext.BaseDirectory, path);

        if (!File.Exists(fulPathToFile))
        {
            throw new FileNotFoundException("Файл не найден");
        }

        string[] fileLines = File.ReadAllLines(fulPathToFile);

        if (fileLines.Length == 0)
        {
            throw new WorldNotFormatException("Файл карты пуст.");
        }

        if (!fileLines[0].Contains("|"))
        {
            throw new WorldNotFormatException("Неверный формат карты");
        }
        
        string[] mapRows = new string[fileLines.Length-1];
        
        for (int i=0; i<fileLines.Length-1; i++)
        {
            mapRows[i] = fileLines[i+1];
        }

        return mapRows;
    }

    public List<GameObject> LoadGameObjects()
    {
        List<GameObject> AllGameObjects = new List<GameObject>();

        for (int i = 0; i < wordRowList.Length; i++)
        {
            string row = wordRowList[i];

            for (int j = 0; j < row.Length; j++)
            {
                ReplayCell cell = new ReplayCell { X = j, Y = i };

                if (row[j] == 'M')
                {
                    AllGameObjects.Add(new Monster(cell));
                }
                else if (row[j] == 'F')
                {
                    AllGameObjects.Add(new Fire(cell));
                }
                else if (row[j] == 'C')
                {
                    AllGameObjects.Add(new Chest(cell));
                }
                else if (row[j] == 'T')
                {
                    AllGameObjects.Add(new Trap(cell));
                }
                else
                {
                    AllGameObjects.Add(new NotInteractive(cell, row[j]));
                }
            }
        }

        return AllGameObjects;
    }

    public GameObject? FindGameObject(ReplayCell? currentCell)
    {
        foreach (GameObject gameObject in ListGameObjects)
        {
            if (gameObject.Position == currentCell)
            {
                return gameObject;
            }
        }
        return null;
    }
}
