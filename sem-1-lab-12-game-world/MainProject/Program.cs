using System;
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

// В демо карта и результаты двух ходов заданы прямо в массиве снимков.
// В своей реализации загрузите карту из world.txt и действия из interactions.txt.
// Передайте в ReplayScreen.Run свой сеанс, который выполняет действия и формирует снимки.
sealed class Session : IReplaySession //IReplaySession - интерфейс, который мы реализуем
{
    
    private string[] wordRowList = LoadFileWorld("world.txt");
    private ReplayCell[] interactionsList = LoadFileInteractions("interactions.txt");
    private int _step = 0;
    private int Health = 30;
    public ReplayFrame GetFrame()
    {
        

        ReplayFrame currentFrame = new ReplayFrame();


        return currentFrame;
    }
    public void Step() //просто делает шаг
    {
        if (_step < LoadFileInteractions("interactions.txt").Length - 1)
        {
            _step++;
            ReplayCell currentCell = interactionsList[_step];

            string[] newWordRowList = wordRowList;

            if (wordRowList[currentCell.Y][currentCell.X] == 'C')
            {
                StringBuilder newWordRow = new StringBuilder(newWordRowList[currentCell.Y]);
                newWordRow[currentCell.X] = 'c';

                newWordRowList[currentCell.Y] = Convert.ToString(newWordRow);
            }

            if (wordRowList[currentCell.Y][currentCell.X] == 'M')
            {
                Health -= 10;
            }

            if (wordRowList[currentCell.Y][currentCell.X] == 'F')
            {
                Health += 5;
                if (Health > 30)
                {
                    Health = 30;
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
