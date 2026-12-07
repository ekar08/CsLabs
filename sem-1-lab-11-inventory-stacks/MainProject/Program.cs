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

public class InputErrorFormatException : Exception
{
    public InputErrorFormatException(string message) : base(message)
    {
    }
}

public class DifferenceInItemException : Exception
{
    public DifferenceInItemException(string message) : base(message)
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
        
        AllStacks.Add(tempStack);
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
            case 2:
                MergeStack_I();
                break;
            case 5:
                ShowListStacks();
                break;
        }   
    }
    
    static void MergeStack_I()
    {
        Console.Write("Введите номера ДВУХ стопок, которые хотите объединить\n(через пробел)\n: ");
        string numbersLines = Console.ReadLine();

        try
        {
            MergeStack(MergeStack_Check(numbersLines));
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }

    static void MergeStack(int[] NumLines)
    {
        Stack OneStack = AllStacks[NumLines[0]-1];
        Stack TwoStack = AllStacks[NumLines[1]-1];

        string newItem = OneStack.item;
        string newCount = $"{OneStack.count + TwoStack.count}";

        string[] newStackData = {newItem,newCount};
        CreateStack(newStackData);
        AllStacks.Remove(OneStack);
        AllStacks.Remove(TwoStack);
    }

    static int[] MergeStack_Check(string numbersLines)
    {
        if (numbersLines.Count(' ') == 0)
        {
            throw new FileErrorFormatException("Неверный формат входных данных. Отсутствуют разделители.");
        }

        string[] AllNumbers_Str = numbersLines.Split(' ');

        if (AllNumbers_Str.Length != 2)
        {
            throw new FileErrorFormatException("Неверный формат входных данных. Передано больше двух стопок");
        }

        //можно представить в виде массива, но мне лень
        List<Stack> ListMerge = new List<Stack>();
        foreach (string oneNumberLine in AllNumbers_Str)
        {
            if (oneNumberLine.Trim() == "")
            {
                throw new InputErrorFormatException("Строка пустая.");
            }
            
            int numLine;
            if (!int.TryParse(oneNumberLine, out numLine))
            {
                throw new InputErrorFormatException("Неверный формат входных данных. Номер стопки представлен не int.");
            }

            if (numLine >= AllStacks.Count() || numLine<=0)
            {
                throw new IndexOutOfRangeException("Обращение к несуществующей стопке.");
            }

            Stack oneStack = AllStacks[numLine-1];
            ListMerge.Add(oneStack);
        }

        
        for (int i=1; i<ListMerge.Count(); i++)
        {
            if (ListMerge[i-1].item != ListMerge[i].item)
            {
                throw new DifferenceInItemException("Нельзя объединить стопки из разных предметов");
            }
        }

        int[] AllNumbsrs_Int = new int[AllNumbers_Str.Length];
        for (int i=0; i<AllNumbsrs_Int.Length; i++)
        {
            AllNumbsrs_Int[i] = Convert.ToInt32(AllNumbers_Str[i]);
        }

        return AllNumbsrs_Int;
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
