using System.Net.NetworkInformation;
using System.Reflection.Metadata;
using Newtonsoft.Json;
namespace MainProject;

public class Map()
{
    public int _width;
    public int _height;
    public char[,] _scheme;
    public Player _player;
    public Cell _cell;

    public Map LoadMap(string path)
    {   
        string ful_path = $"../../../{path}";

        if (File.Exists(ful_path) == false)
        {
            throw new FileNotFoundException("Файл не найден");
        }

        string[] file = File.ReadAllLines(ful_path);

        if (file[0].Contains("|") == false)
        {
            throw new MapNotFormatException("Неверный формат карты");
        }
        string[] hw = file[0].Split("|");

        Map tempMap = new Map();

        tempMap._width = Convert.ToInt32(hw[0]);
        tempMap._height = Convert.ToInt32(hw[1]);
        tempMap = LoadShemeMap(tempMap,file);
        tempMap._player = tempMap._player.LoadPlayerPos(tempMap);
        
        return tempMap;
    }


    public Map LoadShemeMap(Map tempMap, string[] tempFile)
    {
        char[,] shem = new char[tempMap._height,tempMap._width];


        // возможно было бы лучше выкидывать exception, а то никто и не узнает, что карта обрезана
        for (int i=1; i<tempMap._height+1; i++)
        {
            string current = tempFile[i];
            for (int j=0; j<tempMap._width; j++)
            {
                shem[i-1,j] = current[j];
            }
        }
        tempMap._scheme = shem;
        return tempMap;
    }

      
    public void ShowMap(Map tempMap)
    {
        char[,] shem = tempMap._scheme;

        for (int i=0; i<tempMap._height; i++)
        {
            for (int j=0;j<tempMap._width; j++)
            {
                Console.Write(shem[i,j]);
            }
            Console.WriteLine();
        }
    }

// возможно чтобы сохранять это разделение на бизнес/вывод нужно сделать один метод, который будет предлагать делать ввод, а другой уже с введенными данными работать
    public Map CreateMap()
    {
        Map New_Map = new Map();

        Console.Write("Введите высоту новой карты: ");
        New_Map._height = Convert.ToInt32(Console.ReadLine());
        Console.Write("Введите ширину новой карты: ");
        New_Map._width = Convert.ToInt32(Console.ReadLine());

        char [,] newShem = new char[New_Map._height,New_Map._width];

        for (int i=0; i<New_Map._height; i++)
        {
            string currentString = Console.ReadLine();

            for (int j=0; j<New_Map._width; j++)
            {
                newShem[i,j] = currentString[j];
            }
        }

        New_Map._scheme = newShem;

        return New_Map;
    }
}

public struct Player
{
    public Position Pos;

    public Player LoadPlayerPos(Map tempMap)
    {
        Player tempPlayer = new Player();

        for (int i=0; i<tempMap._height; i++)
        {
            for (int j=0;j<tempMap._width; j++)
            {
                if (tempMap._scheme[i, j] == 'P')
                {
                    tempPlayer.Pos.X = j+1;
                    tempPlayer.Pos.Y = i+1;
                }
            }
        }

        return tempPlayer;
    }

    

// добавить исключение на случай выхода за координаты
    public void MovePlayer(Map tempMap, int tempX, int tempY)
    {
        Player tempPlayer = tempMap._player;
        DeletePlayer(tempMap);

        tempMap._scheme[tempY-1,tempX-1] = 'P';
    }

    public void DeletePlayer(Map tempMap)
    {
        tempMap._scheme[tempMap._player.Pos.Y-1,tempMap._player.Pos.X-1] = '.';
    }
}

public struct Position
{
    public int X;
    public int Y;
}

public class MapNotFormatException : Exception
{
    public MapNotFormatException(string message) : base(message)
    {
    }
}

public struct Cell
{
    public Position Pos;
    public string Type;

    public void ChangeCell(Map tempMap, int tempX, int tempY, char tempType)
    {
        tempMap._scheme[tempY-1,tempX-1] = tempType;
    }
}

class Program
{

    public static Map CurrentMap = new Map();

    static void Main()
    {

        string path_to_file = "map.txt";

        
        try
        {
            CurrentMap = CurrentMap.LoadMap(path_to_file);
        }
        catch (FileNotFoundException e)
        {
            Console.WriteLine(e.Message);
        }
        catch (MapNotFormatException e)
        {
            Console.WriteLine(e.Message);
        }


        UserInterface();
    }
    // тут будет общение интерфейса с пользователем
    static void UserInterface()
    {
        string AllComands = "1 - Показать карту\n2 - Изменить клетку\n3 - Переместить игрока\n4 - Создать снимок карты\n5 - Восстановить снимок\n0 - Выход";

        Console.WriteLine($"\n{AllComands}");
        int command = strToint();
        
        if (command>=0 && command<=5)
        {
            Commands(command);
        }
    }

    // тут обрабатываются команды
    static void Commands(int tempCommand)
    {
        switch (tempCommand)
        {
            case 1:
                CurrentMap.ShowMap(CurrentMap);
                break;
            case 2:
                ChangeCell_I(CurrentMap);
                break;
            case 3:
                MovePlayer_I(CurrentMap);
                break;
        }
    }

    static void MovePlayer_I(Map tempMap)
    {
        Console.Write("Введите новые координаты игрока:\nX:");
        string tempPlayerX = Console.ReadLine();
        Console.Write("Y:");
        string tempPlayerY = Console.ReadLine();

        if (int.TryParse(tempPlayerX, out int tempX)==false || int.TryParse(tempPlayerY, out int tempY)==false)
        {
            Console.WriteLine("Неверный формат ввода");
        }
        else
        {
            try
            {
            tempMap._player.MovePlayer(tempMap, tempX, tempY);
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine($"Невозможно переместить игрока в [{tempX},{tempY}]");
            }
        }
    }

    static void ChangeCell_I(Map tempMap)
    {
        Console.Write("Введите координату:\nX:");
        int tempCellX = strToint();
        Console.Write("Y:");
        int tempCellY = strToint();

        Console.Write("Выберите новый тип клетки:\n1 - Земля\n2 - Стена\n3 - Вода\n4 - Лава");
        char tempType = 'o';

        
        try
        {
            tempMap._cell.ChangeCell(tempMap, tempCellX, tempCellY, tempType);
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine($"Невозможно переместить игрока в [{tempCellX},{tempCellY}]");
        }
        
    }

    // хочу немного автоматизировать эти повторяющиеся ввод/проверка/ввод/принято
    static int strToint()
    {
        string input;
        do
        {
            input = Console.ReadLine();
            //Console.WriteLine("Неверный формат ввода"); немного не работает блин, неужели придется все в if заворачивать Т_т
        }
        while (int.TryParse(input, out int tempoutput) == false);

        int output = Convert.ToInt32(input);
        return output;
    }
}

