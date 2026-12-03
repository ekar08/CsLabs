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
        Console.WriteLine("Hello, World!");
    }
}
