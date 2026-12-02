namespace MainProject;

class Character
{
    string _name;
    string _charClass;
    int _level;
    int _experience;
    int _health;
    int _maxHealth;
    int _gold;
    int _strong;
    int _defence;

}

class Program
{
    static void Main()
    {
        UserInterface();
    }

    static void UserInterface()
    {
        string AllComands = 
        """
        1 - Показать информацию о персонаже
        2 - Получить урон
        3 - Восстановить здоровье
        4 - Получить опыт
        5 - Получить золото
        6 - Потратить золото
        7 - Повысить уровень
        0 - Выход
        """;

        Console.WriteLine(AllComands);
    }
}
