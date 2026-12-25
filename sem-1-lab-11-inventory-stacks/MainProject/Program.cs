namespace MainProject;

class Stack
{
    public string item { get; }
    public int count { get; private set; }
    public int maxValue {get;}

    public Stack(string tempItem, int tempMax)
    {
        item = tempItem;

        if (tempMax <= 0)
        {
            throw new InvalidStackParameterException("Максимальное значение не может быть <= нуля");
        }

        maxValue = tempMax;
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
        else if (!int.TryParse(tempStackInfo[1], out _))
        {
            OneStackErrors.Add("Неверный формат входных данных. Количество предметов представлен не int");
        }
        
        if (OneStackErrors.Count != 0)
        {
            string errorMessage = string.Join("\n", OneStackErrors);
            throw new InvalidStackParameterException(errorMessage);
        }
    }

    public void SetCount(int tempCount)
    {
        if (tempCount < 0)
        {
            throw new InvalidStackParameterException("Количество предметов в стопке не может быть отрицательным.");
        }


        if (tempCount > maxValue)
        {
            throw new InvalidStackParameterException("Количество предметов стопки превысило максимум.");
        }
        
        count = tempCount;
        
        
    }

    public Stack[] SplitWithOverflow(int stackCount)
    {
        Stack[] divideStacks;

        if (stackCount > maxValue)
        {
            int countStack = stackCount / maxValue;
            if (stackCount % maxValue != 0)
            {
                countStack+=1;
            }
            
            divideStacks = new Stack[countStack];

            
            for (int i=0; i<countStack; i++)
            {
                divideStacks[i] = new Stack(item, maxValue);

                int totalCount = stackCount;
                if (stackCount > maxValue)
                {
                    totalCount = maxValue;
                    stackCount -= totalCount;
                }
                divideStacks[i].SetCount(totalCount);
                
            }
        }

        else
        {
            SetCount(stackCount);
            divideStacks = new Stack[1]{this};
        }


        return divideStacks;
    }

    public static Stack[] operator +(Stack a, Stack b)
    {
        if (a.item != b.item)
        {
            throw new DifferenceInItemException($"Нельзя объединить стопки из разных предметов: {a.item} и {b.item}");
        }

        if (a.maxValue != b.maxValue)
        {
            throw new DifferenceInItemException($"Нельзя объединить стопки с разными максимумами: {a.maxValue} и {b.maxValue}");
        }

        int totalCount = checked(a.count+b.count);

        return new Stack(a.item, a.maxValue).SplitWithOverflow(totalCount);
    }

    public static Stack[] operator /(Stack input, int divider)
    {
        if (divider <= 0)
        {
            throw new IndexOutOfRangeException("Нельзя разделить стопку на отрицательное или нулевое количество частей.");
        }

        if (input.count >= divider)
        {
            int[] AllCounts = new int[divider];
            Array.Fill(AllCounts, input.count / divider);
            AllCounts[0] = AllCounts[0] + input.count % divider;
            
            Stack[] NewStacks = new Stack[divider];

            for (int i=0; i<NewStacks.Length; i++)
            {
                NewStacks[i] = new Stack(input.item, input.maxValue) {count = AllCounts[i]};
            }
            return NewStacks;
        }
        else
        {
            throw new DivideException($"Невозможно поделить {input.count} объектов на {divider} частей");
        }
        
    }

    public static bool operator ==(Stack a, Stack b)
    {
        return a.item == b.item && a.count == b.count;
    }

    public static bool operator !=(Stack a, Stack b)
    {
        return !(a==b);
    }

    public static string ComparisonReport(Stack a, Stack b, bool isEqual)
    {
        if (isEqual)
        {
            return "Верно.";
        }
        return "Неверно.";
    }
}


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

public class DoubleStackException : Exception
{
    public DoubleStackException(string message) : base(message)
    {
    }
}

//ошибка деления
public class DivideException : Exception
{
    public DivideException(string message) : base(message)
    {
    }
}

class Program
{
    public static int defaultMaxValue = 999;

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
        int tempMax = defaultMaxValue;
        if (tempStackInfo.Length == 3)
        {
            if (!int.TryParse(tempStackInfo[2], out tempMax))
            {
                throw new InvalidStackParameterException("Максимальное значение представлено не числом");
            }
        }
        Stack tempStack = new Stack(tempStackInfo[0], tempMax);

        tempStack.CheckStructStack(tempStackInfo);

        int tempCount = Convert.ToInt32(tempStackInfo[1]);

        AddToList(tempStack.SplitWithOverflow(tempCount));
    }

    static void AddToList(Stack[] newStacks)
    {
        foreach (Stack stack in newStacks)
        {
            AllStacks.Add(stack);
        }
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
        int command;
        do
        {
            CommandFromUser = Console.ReadLine();
        }
        while(int.TryParse(CommandFromUser, out command)==false);

        return command;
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
            case 3:
                DivideStack_I();
                break;
            case 4:
                CompareStack_I();
                break;
            case 5:
                ShowListStacks();
                break;
        }   
    }
    
    static void CompareStack_I()
    {
        Console.Write("Введите номера ДВУХ стопок, которые хотите проверить\n(через пробел)\n: ");
        string numbersLines = Console.ReadLine();

        try
        {   
            (Stack a, Stack b) = CompareStack_CheckInput(numbersLines);
            int choice = CompareStack_Choice();
                switch (choice)
                {
                    case 1:
                        Console.WriteLine(Stack.ComparisonReport(a,b,a==b));
                        break;
                    case 2:
                        Console.WriteLine(Stack.ComparisonReport(a,b,a!=b));
                        break;
                } 
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }
    
    static (Stack a, Stack b) CompareStack_CheckInput(string numbersLines)
    {
        try
        {
            (Stack a, Stack b) = TwoStack_CheckInput(numbersLines);
            return (a,b);
        }
        catch (DoubleStackException)
        {
            throw new DoubleStackException("Нельзя сравнить стопку саму с собой.");
        }
    }

    static int CompareStack_Choice()
    {
        Console.WriteLine(
            """
            Что вы хотите проверить
            1 - Сходство
            2 - Различие
            """);
        int choice;
        do
        {
            Console.Write(": ");
            choice = strToint();
            if (choice<1 || choice > 2)
            {
                Console.WriteLine("Ввод некорректен. Введите 1 или 2.");
            }
        }
        while (choice<1 || choice>2);

        return choice;
    }

    static void DivideStack_I()
    {
        Console.Write("Введите номер стопки, и на сколько частей хотите ее поделить\n(через пробел)\n: ");
        string numbersLines = Console.ReadLine();

        try
        {
            DivideStack(DivideStack_CheckInput(numbersLines));
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }

    static void DivideStack((Stack a, int b) input)
    {
        Stack[] divideResult = input.a / input.b;
        AllStacks.AddRange(divideResult);
        AllStacks.Remove(input.a);
    }
    
    static (Stack a, int b) DivideStack_CheckInput(string line)
    {
        if (line.Trim() == "")
        {
            throw new InputErrorFormatException("Строка пустая.");
        }

        if (line.Count(' ') == 0)
        {
            throw new FileErrorFormatException("Неверный формат входных данных. Отсутствуют разделители.");
        }

        string[] stackNumberTexts = line.Split(' ');

        if (stackNumberTexts.Length != 2)
        {
            throw new FileErrorFormatException("Неверный формат входных данных. Передано больше двух значений.");
        }

        
        string oneNumberLine = stackNumberTexts[0];
        int numLine;
        if (!int.TryParse(oneNumberLine, out numLine))
        {
            throw new InputErrorFormatException("Неверный формат входных данных. Номер стопки представлен не int.");
        }

        if (numLine > AllStacks.Count() || numLine<=0)
        {
            throw new IndexOutOfRangeException("Обращение к несуществующей стопке.");
        }
        
        string oneDivide = stackNumberTexts[1];
        int numDivide;
        if (!int.TryParse(oneDivide, out numDivide))
        {
            throw new InputErrorFormatException("Неверный формат входных данных. Делитель представлен не int.");
        }


        Stack a = AllStacks[numLine-1];
        return (a,numDivide);
    }

    static void MergeStack_I()
    {
        Console.Write("Введите номера ДВУХ стопок, которые хотите объединить\n(через пробел)\n: ");
        string numbersLines = Console.ReadLine();

        try
        {
            MergeStack(MergeStack_CheckInput(numbersLines));
        }
        catch (OverflowException)
        {
            Console.WriteLine("Переполнение максимально допустимого значения.");
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }

    static void MergeStack((Stack a, Stack b) stacks)
    {
        AddToList(stacks.a + stacks.b);
        AllStacks.Remove(stacks.a);
        AllStacks.Remove(stacks.b);
    }

    static (Stack a, Stack b) MergeStack_CheckInput(string numbersLines)
    {
        try
        {
            (Stack a, Stack b) = TwoStack_CheckInput(numbersLines);
            return (a,b);
        }
        catch (DoubleStackException)
        {
            throw new DoubleStackException("Нельзя сложить стопку саму с собой.");
        }
    }

    static (Stack a, Stack b) TwoStack_CheckInput(string numbersLines)
    {
        if (numbersLines.Trim() == "")
        {
            throw new InputErrorFormatException("Строка пустая.");
        }

        if (numbersLines.Count(' ') == 0)
        {
            throw new FileErrorFormatException("Неверный формат входных данных. Отсутствуют разделители.");
        }

        string[] stackNumberTexts = numbersLines.Split(' ');

        if (stackNumberTexts.Length != 2)
        {
            throw new FileErrorFormatException("Неверный формат входных данных. Передано больше двух стопок");
        }

        for (int i=0; i<stackNumberTexts.Length; i++)
        {
            string oneNumberLine = stackNumberTexts[i];
            int numLine;
            if (!int.TryParse(oneNumberLine, out numLine))
            {
                throw new InputErrorFormatException("Неверный формат входных данных. Номер стопки представлен не int.");
            }

            if (numLine > AllStacks.Count() || numLine<=0)
            {
                throw new IndexOutOfRangeException("Обращение к несуществующей стопке.");
            }
        }
        
        int firstStackIndex = Convert.ToInt32(stackNumberTexts[0]);
        int secondStackIndex = Convert.ToInt32(stackNumberTexts[1]);

        if (firstStackIndex == secondStackIndex)
        {
            throw new DoubleStackException("");
        }

        Stack a = AllStacks[firstStackIndex-1];
        Stack b = AllStacks[secondStackIndex-1];
        return (a,b);
    }
    
    static void NewStack_I()
    {
        Console.Write("Начинаем создание стопки\nВведите Название предмета\n: ");
        string newItem = Console.ReadLine();

        Console.Write("Введите Количество\n: ");
        string newCount = Console.ReadLine();

        Console.Write("Введите Максимальное количество\n: ");
        string newMax = Console.ReadLine();

        string[] newAllData = {newItem,newCount,newMax};

        try
        {
            CreateStack(newAllData);
        }
        catch (Exception e)
        {
            Console.WriteLine(e.Message);
        }
    }

    static void ShowListStacks()
    {
        for  (int i=0; i<AllStacks.Count; i++)
        {
            Stack stack = AllStacks[i];
            Console.WriteLine($"{i+1}. {stack.item}: {stack.count} / {stack.maxValue}");
        }
    }

}
