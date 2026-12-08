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
    ReplayCell position;
    char type;
    public abstract string Interact(Player player);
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
}


// В демо карта и результаты двух ходов заданы прямо в массиве снимков.
// В своей реализации загрузите карту из world.txt и действия из interactions.txt.
// Передайте в ReplayScreen.Run свой сеанс, который выполняет действия и формирует снимки.
sealed class Session : IReplaySession //IReplaySession - интерфейс, который мы реализуем
{
    private string[] wordRowList = LoadFileWorld("world.txt");
    private ReplayCell[] interactionsList = LoadFileInteractions("interactions.txt");
    private int _step = -1;
    private int Health = 30;
    ReplayCell? currentCell = null;
    private string statusPlayer;
    private StringBuilder AllLogs = new StringBuilder();
    public ReplayFrame GetFrame()
    {
        
        ReplayFrame currentFrame = new ReplayFrame(wordRowList,Health,_step+1,interactionsList.Length,currentCell,AllLogs.ToString());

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
                AllLogs.Append($"Итоговое здоровье: {Health}");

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
        if (currentCell !=null)
        {
            if (currentCell.Value.Y>=wordRowList.Length || currentCell.Value.X>=wordRowList[0].Length)
            {
                statusPlayer = "Объект для взаимодействия отсутствует.";
            }     
            
            else
            {
                if (wordRowList[currentCell.Value.Y][currentCell.Value.X] == 'C')
                {
                    statusPlayer = "Сундук открыт.";
                    StringBuilder newWordRow = new StringBuilder(newWordRowList[currentCell.Value.Y]);
                    newWordRow[currentCell.Value.X] = 'c';

                    newWordRowList[currentCell.Value.Y] = Convert.ToString(newWordRow);
                    wordRowList = newWordRowList;
                }

                else if (wordRowList[currentCell.Value.Y][currentCell.Value.X] == 'c')
                {
                    statusPlayer = "Сундук уже открыт.";
                }

                else if (wordRowList[currentCell.Value.Y][currentCell.Value.X] == 'M')
                {
                    Health -= 10;
                    if (Health >= 0)
                    {
                        statusPlayer = $"Монстр нанёс 10 урона. Здоровье: {Health}.";
                    }
                    else
                    {
                        Health = 0;
                        statusPlayer = $"Монстр атаковал. Здоровье: {Health}.";
                    }
                }

                else if (wordRowList[currentCell.Value.Y][currentCell.Value.X] == 'F')
                {
                    Health += 5;
                    statusPlayer = $"Костёр восстановил 5 здоровья. Здоровье: {Health}.";
                    if (Health > 30)
                    {
                        Health = 30;
                        statusPlayer = "У игрока уже полное здоровье.";
                    }
                }

                else
                {
                    statusPlayer = "Объект для взаимодействия отсутствует.";
                }
            }
        }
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
}
