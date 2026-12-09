namespace Lab_00;

class Program
{
    static void Main()
    {
        Console.Write("Регистрация пользователя началась\nВведите логин: ");
        string login = Console.ReadLine();

        Console.Write("Введите ваш возраст: ");
        int age = Convert.ToInt32(Console.ReadLine());

        Console.Write("Введите страну: ");
        string country = Console.ReadLine();

        Console.Write("Введите класс персонажа: ");
        string clas = Console.ReadLine();

        Console.Write("Введите любимую игру: ");
        string favgame = Console.ReadLine();

        Console.Write("Введите ваш уровень: ");
        int level = Convert.ToInt32(Console.ReadLine());

        Console.Write("Введите ваше игровое время (часов в неделю): ");
        int hours = Convert.ToInt32(Console.ReadLine());

        Console.WriteLine(
            $"""

            
            ╔  ▸ карточка игрока ◂
            ╠══════════════════════════════
            ║ ◇ Логин.          {login}
            ║ ◇ Возраст.        {age}
            ║ ◇ Страна.         {country}
            ║ ◇ Класс.          {clas}
            ║ ◇ Любимая игра.   {favgame}
            ║ ◇ Уровень.        {level}
            ║ ◇ Часов в неделю. {hours}
            ╠══════════════════════════════
            ╚  ▸ карточка пользователя успешно создана ◂
            """);
    }
}
