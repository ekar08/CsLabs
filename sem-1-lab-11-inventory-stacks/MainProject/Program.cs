namespace MainProject;

class Stack
{
    public string item { get; }
    public int count { get; private set; }


    public void Deserialisation(string[] tempData)
    {
        DeserialisationCheck(tempData, out int tempCount);
        DeserialisationCreate(tempCount);
    }


    public void DeserialisationCreate(int tempCount)
    {
        this.count = tempCount;
    }


    public void DeserialisationCheck(string[] tempData, out int tempCount)
    {
        try   
        {
            tempCount = Program.TryConvert(tempData[1]);
        }
        catch (FormatException e)
        {
            throw e;
        }
    }
}
class Program
{

    public static List<Stack> AllStacks = new List<Stack>();
    static void Main()
    {
        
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
            if (UserCommand>=0 && UserCommand<=6)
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
            
        }
            
    }

    static void CreateStack(string[] tempData)
    {
        Stack tempStack = new Stack();

        try
        {
            tempStack.Deserialisation(tempData);
        }
            catch (FormatException e)
            {
                throw e;
            }
        
        AllStacks.Add(tempStack);
    }

    public static int TryConvert(string tempData)
    {
        int correctData;
        
        if (int.TryParse(tempData, out int Data) == false)
        {
            throw new FormatException("Не верный формат входных данных");
        }

        correctData = Convert.ToInt32(tempData);
        return correctData;
    }


}
