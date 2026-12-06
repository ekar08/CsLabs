namespace MainProject;

class Stack
{
    public string item { get; }
    public int count { get; private set; }

        public Stack(string tempItem)
    {
        item = tempItem;
    }

    public void CheckStructStack(string[] tempStackInfo)
    {
        List<string> OneStackErrors = new List<string>();

        if (tempStackInfo[0].Trim() == "")
        {
            OneStackErrors.Add("Отсутствует Название предмета");
        }

        tempStackInfo[0] = tempStackInfo[0].Trim();

        if (tempStackInfo[1].Trim() == "")
        {
            OneStackErrors.Add("Отсутствует Количество предметов");
        }


        if (!int.TryParse(tempStackInfo[1], out _))
        {
            OneStackErrors.Add("Неверный формат входных данных. Количество предметов представлен не int");
        }
        
        if (OneStackErrors.Count != 0)
        {
            string errorMessage = string.Join("\n", OneStackErrors);
            throw new InvalidStackParameterException(errorMessage);
        }
    }

    public void Deserialisation(int tempCount)
    {
        this.count = tempCount;
    }

}

//неправильный формат входных данных
public class InvalidStackParameterException : Exception
{
    public InvalidStackParameterException(string message) : base(message)
    {
    }
}

public class FileErrorFormatException : Exception
{
    public FileErrorFormatException(string message) : base(message)
    {
    }
}


class Program
{

    public static List<Stack> AllStacks = new List<Stack>();
    static void Main()
    {
        string path = "stacks.txt";

        try
        {
            CheckFileStruct(path);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
        UserInterface();
    }


    static void CheckFileStruct(string path)
    {
        string ful_path = $"./{path}";

        //существование файла
        if (File.Exists(ful_path) == false)
        {
            throw new FileNotFoundException("Файл не найден.");
        }

        //чтение
        string[] file = File.ReadAllLines(ful_path);

        if (file.Length == 0)
        {
            throw new FileErrorFormatException("Отсутствуют записи об игроках. Файл пустой.");
        }

        CheckStructStackFromFile(file);
    }
    
    static void CheckStructStackFromFile(string[] file)
    {   
        List<string> AllStacksErrors = new List<string>();

        for (int i=0; i<file.Length; i++)
        {
            string oneStack = file[i];
            if (oneStack.Count('|') != 1)
            {
                throw new FileErrorFormatException("Неверный формат входных данных. Отсутствуют разделители.");
            }

            string[] oneStackInfo = oneStack.Split('|');

            try
            {
                CreateStack(oneStackInfo);
            }
            catch (InvalidStackParameterException e)
            {
                string[] OneStackErrors = e.Message.Split("\n");
                OneStackErrors[0] = $"Строка {i+1}. "+OneStackErrors[0];
                string errorMessage = string.Join($"\nСтрока {i+1}. ", OneStackErrors);
                AllStacksErrors.Add(errorMessage);
            }
        }
        if (AllStacksErrors.Count != 0)
        {
            string errorMessage = string.Join("\n", AllStacksErrors);
            throw new InvalidStackParameterException(errorMessage);
        }
    }

    static void CreateStack(string[] tempStackInfo)
    {
        Stack tempStack = new Stack(tempStackInfo[0]);

        tempStack.CheckStructStack(tempStackInfo);

        int tempCount = Convert.ToInt32(tempStackInfo[1]);

        tempStack.Deserialisation(tempCount);
        
        AddToListAndDictionary(tempStack);
    }


    static void AddToListAndDictionary(Stack tempPlayer)
    {
        AllStacks.Add(tempPlayer);
    }


    static void UserInterface()
    {
        string AllComands = 
        """
        1 - Создать стопку
        2 - Объединить стопки
        3 - Разделить стопку
        4 - Сравнить стопки
        5 - Показать все стопки
        0 - Выход

        """;
        
        int UserCommand;
        do
        { 
            Console.Write($"\n------------\n{AllComands}\n\n: ");
            UserCommand = strToint();
            if (UserCommand>=0 && UserCommand<=5)
            {
                Console.WriteLine("\n");
                try
                {
                    Commands(UserCommand);
                }
                    catch (FormatException e)
                    {
                        Console.WriteLine(e.Message);
                    }
            }
        }
        while (UserCommand!=0);
    }  

    static int strToint()
    {
        string CommandFromUser;
        //добавить сюда обработку переполнения int, а то щас непонятно, почему надо много раз вводить здовровье
        do
        {
            CommandFromUser = Console.ReadLine();
        }
        while(int.TryParse(CommandFromUser, out int command)==false);

        int Command = Convert.ToInt32(CommandFromUser);
        return Command;
    }

    static void Commands(int tempCommand)
    {
        switch (tempCommand)
        {   
            case 1:
                NewStack_I();
                break;
            case 5:
                ShowListStacks();
                break;
        }   
    }

    static void NewStack_I()
    {
        Console.Write("Начинаем создание стопки\nВведите Название предмета\n: ");
        string newItem = Console.ReadLine();

        Console.Write("Введите Количество\n: ");
        string newCount = Console.ReadLine();

        string[] newAllData = {newItem,newCount};

        try
        {
            CreateStack(newAllData);
        }
        catch (InvalidStackParameterException e)
        {
            Console.WriteLine(e.Message);
        }
    }

    static void ShowListStacks()
    {
        for  (int i=0; i<AllStacks.Count; i++)
        {
            Stack stack = AllStacks[i];
            Console.WriteLine($"{i+1}. {stack.item}: {stack.count}");
        }
    }

}
