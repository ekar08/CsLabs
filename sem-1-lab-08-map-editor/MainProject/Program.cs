using System.Net.Http.Headers;
using System.Net.NetworkInformation;
using System.Reflection.Metadata;
using System.Text;
using Newtonsoft.Json;
namespace MainProject;

public class PlayerNotExistException : Exception
{
    public PlayerNotExistException()
    {
    }
}

public class Map
{
    public int _width;
    public int _height;
    public Cell[] _mapCell;
    public Player? _player;
    public DateTime dateTime;

    public Map(int width, int height)
    {
        _width = width;
        _height = height;
        _mapCell = new Cell[_height*_width];
        dateTime = DateTime.Now;
    }

    public void CreateMapCells(string[] mapRows)
    {
        for (int k=0; k < _height * _width; k++)
        {
            for (int i=0; i<_height; i++)
            {
                string currentLine = mapRows[i];
                
                for (int j=0; j<_width; j++)
                {
                    Cell currentCell = new Cell(new Position(j,i), currentLine[j]);
                    _mapCell[i] = currentCell;
                }
            }
        }
        
    }

    public static Map RestoreSnap(int tempChoice)
    {
        Map restoreMap = Program.AllSmapShots[tempChoice-1];
        return restoreMap;
    }

    public string ShowMap()
    {
        char[,] mapString = new char[_height,_width];

        for (int i=0; i<_height*_width; i++)
        {
            Cell currentCell = _mapCell[i];

            mapString[currentCell.Pos.Y,currentCell.Pos.X] = currentCell._type;
        }

        return CharArrayToString(mapString);
    }

    static string CharArrayToString(char[,] map)
    {
        StringBuilder result = new StringBuilder();

        for (int y = 0; y < map.GetLength(0); y++)
        {
            for (int x = 0; x < map.GetLength(1); x++)
            {
                result.Append(map[y, x]);
            }

            result.AppendLine();
        }

        return result.ToString();
    }

    // public void CreateSnapshot(Map tempMap)
    // {
    //     Map CopyMap = new Map()
    //     {
    //         _width = tempMap._width,
    //         _height = tempMap._height,
    //         _scheme = (char[,])tempMap._scheme.Clone(),
    //         _player = tempMap._player,
    //         dateTime = DateTime.Now
    //     };
    //     Program.AllSmapShots.Add(CopyMap);
    // }

      
    // public void ShowMap(Map tempMap)
    // {
    //     Cell[] shem = tempMap._scheme;

    //     try 
    //     {
    //     for (int i=0; i<tempMap._height; i++)
    //     {
    //         for (int j=0;j<tempMap._width; j++)
    //         {
    //             Console.Write(shem[i,j]);
    //         }
    //         Console.WriteLine();
    //     }
    //     }
    //     catch (NullReferenceException)
    //     {
    //         Console.WriteLine("Карта пустая");
    //     }
    // }


    // public Map CreateMap(int tempWidth, int tempHeight)
    // {
    //     Map New_Map = new Map();

    //     New_Map._height = tempHeight;
    //     New_Map._width = tempWidth;

    //     char [,] newShem = new char[tempHeight,tempWidth];

    //     for (int i=0; i<tempHeight; i++)
    //     {

    //         for (int j=0; j<tempWidth; j++)
    //         {
    //             if (i==0 || j == 0 || i==tempHeight-1 || j==tempWidth-1)
    //             {
    //                 newShem[i,j] = '#';
    //             }
    //             else
    //             {
    //                 newShem[i,j] = '.';
    //             }
    //         }
    //     }

    //     New_Map._scheme = newShem;

    //     return New_Map;
    // }
}

public struct Player
{
    public Position Pos;

    // public Player? LoadPlayerPos(Map tempMap)
    // {
    //     bool isExist = false;
    //     Player tempPlayer = new Player();

    //     for (int i=0; i<tempMap._height; i++)
    //     {
    //         for (int j=0;j<tempMap._width; j++)
    //         {
    //             if (tempMap._scheme[i, j] == 'P')
    //             {
    //                 tempPlayer.Pos.X = j+1;
    //                 tempPlayer.Pos.Y = i+1;
    //                 isExist = true;
    //                 break;
    //             }
    //         }
    //     }

    //     if (!isExist)
    //     {
    //         return null;
    //     }

    //     return tempPlayer;
    // }

    

// добавить исключение на случай выхода за координаты
    // public void MovePlayer(Map tempMap, int tempX, int tempY)
    // {
    //     try
    //     {
    //         tempMap._player = LoadPlayerPos(tempMap);
    //         DeletePlayer(tempMap);
    //     }
    //     catch (PlayerNotExistException)
    //     {
    //         tempMap._scheme[tempY-1,tempX-1] = 'P';
    //     }
        
    //     /*Cell NewPosPlayer = new Cell();
    //     NewPosPlayer._type = NewPosPlayer.GetTypeCell(tempMap, tempX, tempY);
    //     if (NewPosPlayer._type != '.')
    //     {
    //         дописать проверку, что игрок может встать только на землю
    //     }*/
    // }

    // public void DeletePlayer(Map tempMap)
    // {
    //     if (tempMap._player == null)
    //     {
    //         throw new PlayerNotExistException();
    //     }

    //     tempMap._scheme[tempMap._player.Value.Pos.Y - 1, tempMap._player.Value.Pos.X - 1] = '.';
    // }
}

public struct Position
{
    public int X;
    public int Y;

    public Position(int x, int y)
    {
        X = x;
        Y = y;
    }
}

public class MapNotFormatException : Exception
{
    public MapNotFormatException(string message) : base(message)
    {
    }
}

public class FileErrorFormatException : Exception
{
    public FileErrorFormatException(string message) : base(message)
    {
    }
}

public struct Cell
{
    public Position Pos;
    public char _type;
    
    public Cell(Position position, char symbol)
    {
        Pos = position;
        _type = symbol;
    }

    // public void ChangeCell(Map tempMap, int tempX, int tempY, char tempType)
    // {
    //     tempMap._mapCell[tempY-1,tempX-1] = new Cell(new Position(tempX,tempY), tempType);
    // }
}

class Program
{
    public static List<Map> AllSmapShots = new List<Map>();
    public static Map CurrentMap;

    static void Main()
    {

        string pathToFile = "map.txt";

        
        try
        {
            CheckFileStruct(pathToFile);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }

        UserInterface();
    }
    
    static void CheckFileStruct(string path)
    {
        string fulPath = $"./{path}";

        //существование файла
        if (File.Exists(fulPath) == false)
        {
            throw new FileNotFoundException("Файл не найден.");
        }

        //чтение
        string[] fileLines = File.ReadAllLines(fulPath);

        if (fileLines.Length == 0)
        {
            throw new FileErrorFormatException("Отсутствует карта. Файл пустой.");
        }

        CheckStructMapFromFile(fileLines);
    }
    
    static void CheckStructMapFromFile(string[] fileLines)
    {
        if (fileLines[0].Count('|') != 1)
        {
            throw new FileErrorFormatException("Неверный формат входных данных. Отсутствуют разделители.");
        }

        string[] WidthHeight = fileLines[0].Split('|');
        int width;
        int height;

        if (!(int.TryParse(WidthHeight[0], out width) && int.TryParse(WidthHeight[1], out height)))
        {
            throw new FileErrorFormatException("Высота и ширина представлены не числами.");
        }

        string[] mapRows = new string[fileLines.Length-1];

        if (height != mapRows.Length)
        {
            throw new MapNotFormatException("Высота карты не соответствует заявленной.");
        }

        for (int i=0; i<fileLines.Length-1; i++)
        {
            mapRows[i] = fileLines[i+1];
        }

        for (int i=0; i<height; i++)
        {
            string currentLine = mapRows[i];
            if (currentLine.Length != width)
            {
                throw new MapNotFormatException("Ширина карты не соответствует заявленной.");
            }
        }

        CurrentMap = new Map(width,height);
        CurrentMap.CreateMapCells(mapRows);
    }
    
    // тут будет общение интерфейса с пользователем
    static void UserInterface()
    {
        string AllComands = 
        """
        _______________________________
        1 - Показать карту
        2 - Изменить клетку
        3 - Переместить игрока
        4 - Создать снимок карты
        5 - Восстановить снимок
        6 - Создать карту произвольного размера
        0 - Выход
        """;

        
        int command;
        do
        {
            Console.Write($"\n{AllComands}\n: ");
            command = strToint();
            if (command>=0 && command<=6)
            {
                Console.WriteLine("\n");
                Commands(command);
                
            }
        }
        while (command!=0);
        
    }

    // тут обрабатываются команды
    static void Commands(int tempCommand)
    {
        switch (tempCommand)
        {
            case 1:
                Console.WriteLine(CurrentMap.ShowMap());
                break;
            case 2:
                ChangeCell_I();
                break;
            case 3:
                MovePlayer_I();
                break;
            case 4:
                //CurrentMap.CreateSnapshot(CurrentMap);
                break;
            case 5:
                RestoreSnap_I();
                break;
            case 6:
                CreateMap_I();
                break;
        }
    }

    static void MovePlayer_I()
    {
        Map tempMap = CurrentMap;

        Console.Write("Введите координаты игрока\nX: ");
        int tempPlayerX = strToint();
        Console.Write("Y: ");
        int tempPlayerY = strToint();

        
        try
        {
            //tempMap._player.MovePlayer(tempMap, tempPlayerX, tempPlayerY);
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine($"Невозможно переместить игрока в [{tempPlayerX},{tempPlayerY}]");
        }
    }

    static void ChangeCell_I()
    {
        Console.Write("Введите координаты клетки\nX: ");
        int tempCellX = strToint();
        Console.Write("Y: ");
        int tempCellY = strToint();

        Position newCellPos = new Position(tempCellX,tempCellY);

        Console.Write(
            """
            Выберите новый тип клетки:
            1 - Земля
            2 - Стена
            3 - Вода
            4 - Лава
            : 
            """);
        int tempTypeInt;
        do
        {
            tempTypeInt = strToint();
        }
        while(tempTypeInt<1 || tempTypeInt>4);
        

        char tempType = '.';
        switch (tempTypeInt)
        {
            case 1:
                tempType = '.';
                break;
            case 2:
                tempType = '#';
                break; 
            case 3:
                tempType = '~';
                break;
            case 4:
                tempType = '^';
                break;   
        }
        

        try
        {
            //ChangeCell(tempMap, tempCellX, tempCellY, tempType);
        }
        catch (IndexOutOfRangeException)
        {
            Console.WriteLine($"Несуществует клетки [{tempCellX},{tempCellY}]");
            //ChangeCell_I(CurrentMap);
        }
        
    }

    // хочу немного автоматизировать эти повторяющиеся ввод/проверка/ввод/принято
    static int strToint()
    {
        string input;
        do
        {
            input = Console.ReadLine();
            //Console.WriteLine("Неверный формат ввода"); немного не работает блин, неужели придется все в if заворачивать Т_т - вылазит даже если правильно ввела
        }
        while (int.TryParse(input, out int tempoutput) == false);

        int output = Convert.ToInt32(input);
        return output;
    }

    static void ShowListSnapshots()
    {
        Console.WriteLine("Список сохранений");
        for (int i=0; i<AllSmapShots.Count; i++)
        {
            Map curSnap = AllSmapShots[i];
            Console.WriteLine($"{i+1}. {curSnap.dateTime}");
        }
    }

    static void RestoreSnap_I()
    {
        Console.WriteLine("Выберите сохранение: ");
        ShowListSnapshots();
        Console.Write(": ");
        int choice = strToint();

        CurrentMap = Map.RestoreSnap(choice);
    }

    static void CreateMap_I()
    {
        Console.Write("Введите высоту новой карты\n: ");
        int tempHeight = strToint();
        Console.Write("Введите ширину новой карты\n: ");
        int tempWidth = strToint();

        //CurrentMap = Map.CreateMap(tempWidth, tempHeight);
    }
}

