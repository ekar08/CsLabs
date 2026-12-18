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
        ReplayScreen.Run(new Session());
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
    public bool ChangeHealth(int change, out int changeHealth)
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

        changeHealth = Health - oldHealth;

        return Health - oldHealth == change;
    }

    public Player()
    {
        maxHealth = 30;
        Health = 28;//Health = maxHealth;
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
        return $"Объект для взаимодействия отсутствует.";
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
        if (player.ChangeHealth(-10, out int changeHealth))
        {
            
            LogText = $"Монстр нанёс 10 урона. Здоровье: {player.Health}.";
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
        int changeHealth;
        if (player.ChangeHealth(5, out changeHealth) || changeHealth == 0)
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

sealed class Session : IReplaySession //IReplaySession - интерфейс, который мы реализуем
{
    private string[] wordRowList = LoadFileWorld("world.txt");
    static private ReplayCell[] interactionsList = LoadFileInteractions("interactions.txt");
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
        wordRowList = LoadFileWorld("world.txt");
        ListGameObjects = LoadGameObjects();
        player = new Player();
    }
    public void Step() 
    {   
        if (_step < interactionsList.Length-1)
        {
            _step++;
            ReplayCell? sessionCell = GetReplayCell();
            
            if (sessionCell != null)
            {
                GameObject sessionGameObject = FindGameObject(sessionCell);
                
                string sessionLog = $"Ход {_step+1} | ({sessionGameObject.Position.X}, {sessionGameObject.Position.Y}) | {sessionGameObject.Interact(player)}" + Environment.NewLine;


                ChangeMap(sessionGameObject);


                AllLogs.AppendGameEvent(sessionLog);

                if (_step == interactionsList.Length - 1)
                {
                    AllLogs.AppendGameEvent($"Итоговое здоровье: {player.Health}.");
                    File.WriteAllText("game.log", AllLogs.ToString());
                }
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
        string ful_path = $"./{path}";

        if (File.Exists(ful_path) == false)
        {
            throw new FileNotFoundException("Файл не найден");
        }

        string[] fileLines = File.ReadAllLines(ful_path);

        ReplayCell[] allPositions = new ReplayCell[fileLines.Length];

        for (int i=0; i<allPositions.Length; i++)
        {
            string[] allPosInStr = fileLines[i].Split('|');
            allPositions[i] = new ReplayCell{X = Convert.ToInt32(allPosInStr[0]), Y = Convert.ToInt32(allPosInStr[1])};
        }

        return allPositions;

    }

    static string[] LoadFileWorld(string path)
    {
        string ful_path = Path.Combine(AppContext.BaseDirectory, path);

        if (File.Exists(ful_path) == false)
        {
            throw new FileNotFoundException("Файл не найден");
        }

        string[] fileLines = File.ReadAllLines(ful_path);

        //добавить проверку что файл не пустой

        if (fileLines[0].Contains("|") == false)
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
                else
                {
                    AllGameObjects.Add(new NotInteractive(cell, row[j]));
                }
            }
        }

        bool isExist = false;
        foreach (ReplayCell stepCell in interactionsList)
        {
            int stepX = stepCell.X;
            int stepY = stepCell.Y;
            
            foreach (GameObject exist in AllGameObjects)
            {
                if (exist.Position == stepCell)
                {
                    isExist = true;
                    break;
                }
            }
            if (isExist)
            {
                isExist = false;
                continue;
            }

            if (stepY >= 0 && stepX >= 0 && stepY < wordRowList.Length && stepX < wordRowList[0].Length)
            {
                if (wordRowList[stepY][stepX] == 'M')
                {
                    AllGameObjects.Add(new Monster(stepCell));
                }

                if (wordRowList[stepY][stepX] == 'F')
                {
                    AllGameObjects.Add(new Fire(stepCell));
                }

                if (wordRowList[stepY][stepX] == 'C')
                {
                    AllGameObjects.Add(new Chest(stepCell));
                }

                if (wordRowList[stepY][stepX] == '.' || wordRowList[stepY][stepX] == '#' || wordRowList[stepY][stepX] == 'P')
                {
                    AllGameObjects.Add(new NotInteractive(stepCell, wordRowList[stepY][stepX]));
                }
            }

            else
            {
                AllGameObjects.Add(new NotInteractive(stepCell, '!'));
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
