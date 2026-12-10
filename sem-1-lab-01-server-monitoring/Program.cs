using System.Linq;
using System.IO;
namespace Lab_01;

class Program
{
        static void Main(string[] args)
    {
        string path_to_data = "./data.txt"; //путь к файлу
        File.AppendAllText(path_to_data,"");


        Console.WriteLine("Запись данных...");


        Console.Write("Дата (dd-mm-yyyy): ");
        string w_date = Console.ReadLine();
        File.AppendAllText(path_to_data,w_date+';');
         
        Console.Write("Кол-во зарегестрированных игроков на сервере: ");
        string w_gamers = Console.ReadLine();
        File.AppendAllText(path_to_data,w_gamers+';');

        Console.Write("Кол-во активных игроков на сервере: ");
        string w_activity = Console.ReadLine();
        File.AppendAllText(path_to_data,w_activity+';');

        Console.WriteLine("Координаты последнего уровня: ");
        Console.Write("X: ");
        string w_coordinate_x = Console.ReadLine();
        File.AppendAllText(path_to_data,w_coordinate_x+';');
        Console.Write("Y: ");
        string w_coordinate_y = Console.ReadLine();
        File.AppendAllText(path_to_data,w_coordinate_y+';'+Environment.NewLine);

        
        string[] AllData = File.ReadAllLines(path_to_data); //данные из файла, но в массиве
        

        


        string heading = "| Дата       | Зареганых | Активных |  X  |  Y  |";



        

        if (AllData.Length == 1)
        {
            Console.WriteLine("Для аналитики сервера слишком мало данных, повторите запись позже\n(Еще раз запустите файл и проведите запись)");
        }
        if (AllData.Length == 3)
        {
            Console.WriteLine("Для аналитики сервера слишком много данных, старые данные будут удалены");
            
        }

        if (AllData.Length == 2)
        {
            AllData = File.ReadAllLines(path_to_data);
            string[] data1 = AllData[0].Split(';');
            string[] data2 = AllData[1].Split(';');
            
            Console.WriteLine("Для аналитики сервера данных достаточно\nНачинаем Аналитику!!!\n");
            
            Console.WriteLine(heading);
            Console.WriteLine(
                $"""
                | {data1[0]} |    {data1[1]}     |    {data1[2]}    | {data1[3]} | {data1[4]} |
                | {data2[0]} |    {data2[1]}     |    {data2[2]}    | {data2[3]} | {data2[4]} |
                """);

            int gamersChange = Convert.ToInt32(data2[1])-Convert.ToInt32(data1[1]);
            int activityChange = Convert.ToInt32(data2[2])-Convert.ToInt32(data1[2]);
            int XChange = Convert.ToInt32(data2[3])-Convert.ToInt32(data1[3]);
            int YChange = Convert.ToInt32(data2[4])-Convert.ToInt32(data1[4]);

            Console.WriteLine( "\n--------------------Изменения--------------------");
            Console.WriteLine($"|            |    {gamersChange}     |    {activityChange}    | {XChange} | {YChange} |");
        }



    }
}
