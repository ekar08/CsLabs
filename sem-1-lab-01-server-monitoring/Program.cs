using System.Linq;
using System.IO;
namespace Lab_01;

class Program
{
        static void Main(string[] args)
    {
        string path_to_file = "./data.txt"; //путь к файлу
        File.AppendAllText(path_to_file,"");


        Console.WriteLine("Запись данных...");


        Console.Write("Дата (dd-mm-yyyy): ");
        string w_date = Console.ReadLine();
        File.AppendAllText(path_to_file,w_date+';');
         
        Console.Write("Кол-во зарегестрированных игроков на сервере: ");
        string w_gamers = Console.ReadLine();
        File.AppendAllText(path_to_file,w_gamers+';');

        Console.Write("Кол-во активных игроков на сервере: ");
        string w_activity = Console.ReadLine();
        File.AppendAllText(path_to_file,w_activity+';');

        Console.WriteLine("Координаты последнего уровня: ");
        Console.Write("X: ");
        string w_coordinate_x = Console.ReadLine();
        File.AppendAllText(path_to_file,w_coordinate_x+';');

        Console.Write("Y: ");
        string w_coordinate_y = Console.ReadLine();
        File.AppendAllText(path_to_file,w_coordinate_y+';'+Environment.NewLine);


        string[] AllData = File.ReadAllLines(path_to_file); //данные из файла, но в массиве
        
        string heading = "| Дата       | Зареганых | Активных |  X  |  Y  |";

        if (AllData.Length == 1)
        {
            Console.WriteLine("Для аналитики сервера слишком мало данных, повторите запись позже\n(Еще раз запустите файл и проведите запись)");
        }
        if (AllData.Length == 3)
        {
            Console.WriteLine("Для аналитики сервера слишком много данных, старые данные будут удалены");
            string[] newData = new string[2];
            newData[0] = AllData[1];
            newData[1] = AllData[2];
            File.WriteAllLines(path_to_file,newData);
            AllData = File.ReadAllLines(path_to_file);
        }

        if (AllData.Length == 2)
        {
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
