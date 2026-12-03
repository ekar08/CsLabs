using System.Collections.Generic;
using Microsoft.VisualBasic;
namespace MainProject;

class Player
{
    string login { get; }
    int level { get; private set; }
    int health { get; private set; }
    bool isOnline { get; private set; }
}

class Program
{
    public static List<Player> ListPlayers = new List<Player>();

    public static var DictionaryPlayers = new Dictionary<string, Player>();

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

    static void ConnectPlayer()
    {
        
    }

}
