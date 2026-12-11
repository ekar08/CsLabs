using System;
using System.Text;
using GameReplay;
using Microsoft.VisualBasic;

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
    public bool ChangeHealth(int change)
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

        return Health - oldHealth == change;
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

        if (player.ChangeHealth(-10))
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

        if (player.ChangeHealth(5))
        {
            
            LogText = $"Костёр восстановил 5 здоровья. Здоровье: {player.Health}.";
        }
        else
        {
            LogText = $"У игрока уже полное здоровье.";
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
    public string[] wordRowList = LoadFileWorld("world.txt");
    static ReplayCell[] interactionsList = LoadFileInteractions("interactions.txt");
    private int _step = -1;
    public Player player = new Player();
    public List<GameObject> ListGameObjects = new List<GameObject>();
    private StringBuilder AllLogs = new StringBuilder();
    public ReplayFrame GetFrame()
    {
        ReplayCell? sessionCell = GetReplayCell();
        ReplayFrame currentFrame = new ReplayFrame(wordRowList,player.Health,_step+1,interactionsList.Length,sessionCell,AllLogs.ToString());

        return currentFrame;
    }

    public void Step() 
    {   
        if (_step < interactionsList.Length)
        {
            _step++;

            Session currentSession = new Session();

            
        }
        
    }

    public Session()
    {

        //смотрим в процессе ли хода мы еще или уже нет
        ReplayCell? sessionCell = GetReplayCell();

        //если да - начинаем генерить сессию  
        if (sessionCell != null)
        {
            //создаем объект на котором стоим
            GameObject sessionGameObject = FindGameObject(sessionCell);
            
            //формируем лог
            string sessionLog = $"Ход {_step+1} | ({sessionGameObject.Position.X}, {sessionGameObject.Position.Y}) | {sessionGameObject.Interact(player)}" + Environment.NewLine;

            //меняем карту
            wordRowList = ChangeMap(sessionGameObject);
            //создаем список объектов
            ListGameObjects = LoadGameObjects();

            AllLogs.AppendGameEvent(sessionLog);

            if (_step == interactionsList.Length - 1)
            {
                AllLogs.AppendGameEvent($"Итоговое здоровье: {player.Health}.");
                File.WriteAllText("game.log", AllLogs.ToString());
            }

            
        }
    }

    public string[] ChangeMap(GameObject changeGameObject)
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

        return wordRowList;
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

        string[] file = File.ReadAllLines(ful_path);

        ReplayCell[] allPositions = new ReplayCell[file.Length];

        for (int i=0; i<allPositions.Length; i++)
        {
            string[] allPosInStr = file[i].Split('|');
            allPositions[i] = new ReplayCell{X = Convert.ToInt32(allPosInStr[0]), Y = Convert.ToInt32(allPosInStr[1])};
        }

        return allPositions;

    }

    static string[] LoadFileWorld(string path)
    {
        string ful_path = $"./{path}";

        if (File.Exists(ful_path) == false)
        {
            throw new FileNotFoundException("Файл не найден");
        }

        string[] file = File.ReadAllLines(ful_path);

        //добавить проверку что файл не пустой

        if (file[0].Contains("|") == false)
        {
            throw new WorldNotFormatException("Неверный формат карты");
        }
        
        
        string[] newFile = new string[file.Length-1];
        
        for (int i=0; i<file.Length-1; i++)
        {
            newFile[i] = file[i+1];
        }

        return newFile;
    }

    public List<GameObject> LoadGameObjects()
    {
        List<GameObject> AllGameObjects = new List<GameObject>();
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
