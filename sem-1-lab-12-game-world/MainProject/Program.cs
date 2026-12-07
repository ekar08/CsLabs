using System;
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
        ReplayScreen.Run(new DemoSession());
    }
}

// В демо карта и результаты двух ходов заданы прямо в массиве снимков.
// В своей реализации загрузите карту из world.txt и действия из interactions.txt.
// Передайте в ReplayScreen.Run свой сеанс, который выполняет действия и формирует снимки.
sealed class DemoSession : IReplaySession //IReplaySession - интерфейс, который мы реализуем
{
    

    private int _step;

    // этот метод просто возвращает элемент Frames по индексу _step
    // public ReplayFrame GetFrame()
    // {
        
    // }
    public void Step() //просто делает шаг
    {
        if (_step < Frames.Length - 1)
        {
            _step++;
        }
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
