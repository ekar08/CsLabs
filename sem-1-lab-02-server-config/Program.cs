using System.ComponentModel;
using System.Linq.Expressions;
using System.Reflection.Metadata;
using System.Text;

namespace sem_1_lab_02_server_config;

class Program
{
    public static string orig_password = "";
    public static void Main()
    {
        Console.Write("Начинаем анализ сервера для запуска...\nВведите пароль администратора для продолжения действий (придумайте): ");
        orig_password = Console.ReadLine();

        Console.Write("\nРежимы игры:\n#1 Сам за себя\n#2 Командный бой\n#3 Дуэль\nВыберите режим игры: ");
        string tmp_game_mode = Console.ReadLine();

        Console.Write("\nКол-во игроков, желающих зайти на сервер: ");
        string tmp_count_pl = Console.ReadLine();
        int count_pl = Convert.ToInt32(tmp_count_pl);

        string result = "";
        
        if (tmp_game_mode == "1")
        {
            result = Solo_mode(count_pl);
        } 
        if (tmp_game_mode == "2")
        {
            result = Team_mode(count_pl);
        }
        if (tmp_game_mode == "3")
        {
            result = Duel_mode(count_pl);
        }  

        Console.WriteLine(result);
    }

    public static bool Admin_Pass(out string admin_result)
    {
        Console.Write("\nВведите пароль для подтверждения: ");
        string user_password = Console.ReadLine();

        if (user_password == orig_password)
        {
            admin_result = "\n###Пароль верный.";
            return true;
        }
            
        admin_result = "\n###Пароль неверный. Сервер не запущен";
        return false;
    }

    public static bool CheckPlayersMinMax(int tempCount, int maxCount, int minCount, out string result)
    {
        if (tempCount < minCount)
        {
            result = "Слишком мало игроков, подождите еще\n###Запуск невозможен";
            return false;
        }

        if (tempCount > maxCount)
        {
            result = "\nСлишком много игроков,часть из них уйдет в ожидание след раунда";
            return true;
        }

        result = "";
        return true;
    }

    public static void Output(string log)
    {
        Console.WriteLine(log);
    }

    public static string Solo_mode(int buff_count_pl)
    {
        string result_solo;
        int max_pl = 50;
        int min_pl_solo = 3;
        
        if (buff_count_pl<min_pl_solo)
        {
            result_solo = "Слишком мало игроков, подождите еще\n###Запуск невозможен";
        }
        
        else if (buff_count_pl>max_pl)
        {
            Console.Write("\nСлишком много игроков,часть из них уйдет в ожидание след раунда");
            //Много игроков
            if (Admin_Pass(out result_solo))
            {
                Console.WriteLine(result_solo);
            }
            
        }
        else
        {
            result_solo = "\n###Сервер готов к запуску";
        }
        return result_solo;
    }

    public static string Team_mode(int buff_count_pl)
    {
        StringBuilder result_team = new StringBuilder();
        int max_pl = 50;
        int min_pl = 3;
        
        if (CheckPlayersMinMax(buff_count_pl, max_pl, min_pl, out string minmax))
        {
            string admin="";
            if (minmax != "")
            {
                if (Admin_Pass(out admin))
                {
                    result_team.Append(admin+" Продолжаем конфиурацию сервера");
                }
                else
                {
                    return admin;
                }
            }
            
            Console.Write("Игроков в команде: ");
            int pl_in_team;
            do
            {
                pl_in_team = Convert.ToInt32(Console.ReadLine());
                if (pl_in_team < min_pl)
                {
                    Console.WriteLine($"Слишком мало игроков в команде.\nДолжно быть как минимум {min_pl}");
                }
            }
            while (pl_in_team<3);

            if (buff_count_pl % pl_in_team != 0)
            {
                Console.WriteLine("Не все игроки распределены по командам.");

                if (Admin_Pass(out admin))
                {
                    result_team.Append(admin+$" {buff_count_pl - buff_count_pl % pl_in_team} уйдет в ожидание следующего раунда.");
                    return result_team.ToString();
                }
                return admin;
            }
        }
        return minmax;
    }

    public static string Duel_mode(int buff_count_pl)
    {
        string result_duel;
        int max_pl = 50;

        if (buff_count_pl<2)
        {
            result_duel = "Слишком мало игроков, подождите еще\n###Запуск невозможен";
        }
        else if (buff_count_pl>max_pl || buff_count_pl%2!=0)
        {
            Console.Write("\nСлишком много игроков,часть из них уйдет в ожидание след раунда");
            
            //result_duel = Admin_Pass();
        }
        else
        {
            result_duel = "###Сервер готов к запуску";
        }
        return "";//result_duel;
    }
}
