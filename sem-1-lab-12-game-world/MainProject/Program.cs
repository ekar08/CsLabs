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

        if (Health - oldHealth == change)
        {
            return true;
        }
        return false;
    }
}

public abstract class GameObject
{
    public ReplayCell Position { get; }
    public abstract char MapSymbol { get; }
    public abstract string Interact(Player player);

    public GameObject(string pos)
    {
        string[] xy = pos.Split('|');

        Position = new ReplayCell
        {
            X = Convert.ToInt32(xy[0]),
            Y = Convert.ToInt32(xy[1]),
        };
    }
}


public class Monster : GameObject
{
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

    public override char MapSymbol
    {
        get
        {
            return 'M';
        }
    }

    public Monster(string pos) : base(pos)
    {
        
    }
}


// В демо карта и результаты двух ходов заданы прямо в массиве снимков.
// В своей реализации загрузите карту из world.txt и действия из interactions.txt.
// Передайте в ReplayScreen.Run свой сеанс, который выполняет действия и формирует снимки.
sealed class Session : IReplaySession //IReplaySession - интерфейс, который мы реализуем
{
    private string[] wordRowList = LoadFileWorld("world.txt");
    private ReplayCell[] interactionsList = LoadFileInteractions("interactions.txt");
    private int _step = -1;
    public Player player;
    static List<GameObject> ListGameObjects;
    private string statusPlayer; //
    private StringBuilder AllLogs = new StringBuilder();
    public ReplayFrame GetFrame()
    {
        
        ReplayFrame currentFrame = new ReplayFrame(wordRowList,player.Health,_step+1,interactionsList.Length,null,AllLogs.ToString());

        return currentFrame;
    }
    //пока единственный баг, это то, что у меня суднук не объект и что журнал не выводится нормально
    public void Step() //просто делает шаг
    {
        if (_step < interactionsList.Length - 1)
        {
            _step++;
            if (_step != interactionsList.Length)
            {
                currentCell = interactionsList[_step];
            }
            StepCheck();

            string Log="";

            //currentCell == null, только до начала или после конца ходов, именно поэтому мы ничего не пишем в этом случае
            if (currentCell != null)
            {
                Log = $"Ход {_step+1} | ({currentCell.Value.X},{currentCell.Value.Y}) | {statusPlayer}"+Environment.NewLine;
            }
            
            AllLogs.Append(Log);

            if (_step == interactionsList.Length - 1)
            {
                AllLogs.Append($"Итоговое здоровье: {player.Health}");

            }
        }
        
        else
        {
            _step = interactionsList.Length;
            AllLogs.Clear();
            currentCell = null;
        }
    }

    public void StepCheck()
    {
        string[] newWordRowList = wordRowList;
        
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
        
        ListGameObjects = LoadGameObjects(newFile);

        return newFile;
    }

    static List<GameObject> LoadGameObjects(string[] map)
    {
        List<GameObject> AllGameObjects = new List<GameObject>();
        for (int i=0; i<map.Length; i++)
        {
            string row = map[i];

            for (int j=0; j<row.Length; j++)
            {
                if (row[j] == 'M')
                {
                    AllGameObjects.Add(new Monster($"{j}|{i}"));
                }
            }
        }

        return AllGameObjects;
    }
}
