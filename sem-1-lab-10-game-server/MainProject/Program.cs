using System.Collections.Generic;
using Microsoft.VisualBasic;
namespace MainProject;

class Player
{
    public string login { get; }
    public int level { get; private set; }
    public int health { get; private set; }
    public bool isOnline { get; private set; }
}

class Program
{
    public static List<Player> ListPlayers = new List<Player>();

    public static Dictionary<string, Player> DictionaryPlayers;

    static void Main()
    {
        UserInterface();
    }

    static void UserInterface()
    {
        string AllComands = 
        """
        1 - Подключить игрока
        2 - Отключить игрока
        3 - Показать всех игроков
        4 - Найти игрока
        5 - Изменить характеристики
        6 - Показать информацию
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
                Commands(UserCommand);
                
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
        
    }
    

}
