using Newtonsoft.Json;

namespace sem_1_lab_05_save_manager;

class Program
{
    public class SaveEntry
    {
        public string Name;
        public string File;
        public DateTime UpdatedAt;
        public bool? isBackup;
        
    }

    public class SaveData
    {
        public string Character;
        public string Map;
        public Position Position;
        public int Health;        
        public List<string> Inventory;
    }

    public struct Position
    {
        public int X;
        public int Y;
    }

    public static string indexPath = "./index.json";
    public static string savesPath = "./saves";
    public static string backupPath = "./backups";

    public static List<SaveEntry> indexList = new List<SaveEntry>();

    static void Main()
    {
        Console.WriteLine(Environment.CurrentDirectory);
        
        Directory.CreateDirectory(savesPath);
        Directory.CreateDirectory(backupPath);

        indexList = LoadIndex();
        SaveIndex(indexPath,indexList);


        int choice;
        //это и есть то самое меню, которое бесконечно выполняется, пока я из него не выйду
        do{
            Console.Write(
                """


                1# Показать список сохранений.
                2# Посмотреть данные сохранения.
                3# Изменить данные персонажа и записать их обратно.
                4# Создать резервную копию.
                5# Восстановить резервную копию.
                6# Удалить сохранение.
                0# Выйти.
                =======================================
                
                Ваш выбор# 
                """);

            choice = Convert.ToInt32(Console.ReadLine());
            
            switch (choice)
            {
                case 1:
                    ShowAllSavesAndBackups();
                    break;

                case 2:
                    PrintSave_I();
                    break;

                case 3:
                    SaveGame_I();
                    break;

                case 4:
                    CreateBackup_I();
                    break;

                case 5:
                    RestoreBackup_I();
                    break;

                case 6:
                    DeleteSave_I();
                    break;
            }

        }
        while(choice!=0);
    }
    
    static void ShowAllSavesAndBackups()
    {
        List<SaveEntry> onlySaves = OnlySaves();
        List<SaveEntry> onlyBackups = OnlyBackups();

        Console.WriteLine("Список сохранений:");
        foreach (SaveEntry save in onlySaves)
        {
            Console.WriteLine(save.Name);
        }

        Console.WriteLine("\nСписок резервных копий:");
        foreach (SaveEntry backup in onlyBackups)
        {
            Console.WriteLine(backup.Name);
        } 
    }

    static List<SaveEntry> OnlySaves()
    {
        List<SaveEntry> allSaveEntry = LoadIndex();
        List<SaveEntry> onlySaves = new List<SaveEntry>();

        foreach (SaveEntry saveEntry in allSaveEntry)
        {
            if (saveEntry.isBackup == false)
            {
                onlySaves.Add(saveEntry);
            }
        }

        return onlySaves;
    }

    static List<SaveEntry> OnlyBackups()
    {
        List<SaveEntry> allSaveEntry = LoadIndex();
        List<SaveEntry> onlyBackups = new List<SaveEntry>();

        foreach (SaveEntry saveEntry in allSaveEntry)
        {
            if (saveEntry.isBackup == true)
            {
                onlyBackups.Add(saveEntry);
            }
        }

        return onlyBackups;
    }

    static List<SaveEntry> LoadIndex()
    {
        try 
        {
            List<SaveEntry> indexSave = JsonConvert.DeserializeObject<List<SaveEntry>>(File.ReadAllText(indexPath));
            
            SaveIndex(indexPath,indexSave);
            return indexSave;
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Файл не найден");
        }
        catch (JsonReaderException)
        {
            Console.WriteLine("JSON некорректен");
        }
        return null;
    }

    static SaveData LoadSave(string savesDirectory, SaveEntry entry)
    {
        try 
        {
            SaveData save = JsonConvert.DeserializeObject<SaveData>(File.ReadAllText($"{savesDirectory}/{entry.File}"));;
            return save;
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Файл не найден");
        }
        catch (JsonReaderException)
        {
            Console.WriteLine("JSON некорректен");
        }
        return null;
    }

    static void PrintSave_I()
    {
        Console.Write("\nВведите имя сохранения: ");
        string nameSave = Console.ReadLine();

        SaveEntry interestEntry = FindByName(indexList,nameSave);

        if (interestEntry != null)
        {
            SaveData interestData = new SaveData();
            if (interestEntry.isBackup == true) //неявное приведение типов
            {
                interestData = LoadSave(backupPath,interestEntry);
            }
            else
            {
                interestData = LoadSave(savesPath,interestEntry);
            }
            
            Console.WriteLine(PrintSave(interestEntry,interestData));
        }
    }

    static string PrintSave(SaveEntry entry, SaveData save)
    {
        string[] inventory_arr = save.Inventory.ToArray();
        string inventory_str = "";

        foreach (string loot in inventory_arr)
        {
            if (inventory_str!="")
                inventory_str+=", ";
            
            inventory_str+=loot;
        }

        string printSave = 
        $"""


        Имя сохранения: {entry.Name}
        Имя персонажа: {save.Character}
        Карта: {save.Map}
        Координаты: x={save.Position.X} ; y={save.Position.Y}
        Здоровье: {save.Health}
        Инвентарь: {inventory_str}
        """;

        return printSave;
    }

    static SaveEntry FindByName(List<SaveEntry> entries, string name)
    {
        string nameL = name.ToLower();
        foreach (SaveEntry entry in entries)
        {
            string userNameL = entry.Name.ToLower();
            if (userNameL == nameL)
            {
                return entry; 
            }  
        }

        Console.WriteLine("Файл не найден");
        return null;
    }

    static void SaveGame_I()
    {
        Console.Write("\nВведите имя сохранения, которое хотите редактировать: ");
        string nameSave = Console.ReadLine();

        SaveEntry interestEntry = FindByName(indexList, nameSave);
        if (interestEntry != null) 
        {
            SaveGame(savesPath,interestEntry, indexPath, indexList);
        }
    }

    static void SaveGame(string savesDirectory, SaveEntry entry, string indexPath,List<SaveEntry> entries)
    {
        Console.WriteLine($"Давайте изменим сохранение в {entry.Name}");
        SaveData save = LoadSave(savesDirectory,entry);
        SaveData new_save = new SaveData();

        new_save.Character = save.Character;

        Console.Write("Map: ");
        string new_saveMap = Console.ReadLine();
        if (new_saveMap.Trim() == "")
            new_save.Map = save.Map;
        else
            new_save.Map = new_saveMap;

        Console.Write("Position.\nX: ");
        string new_savePosition_X = Console.ReadLine();
        if (new_savePosition_X.Trim() == "")
            new_save.Position.X = save.Position.X;
        else
            new_save.Position.X = Convert.ToInt32(new_savePosition_X);

        Console.Write("Y: ");
        string new_savePosition_Y = Console.ReadLine();
        if (new_savePosition_Y.Trim() == "")
            new_save.Position.Y = save.Position.Y;
        else
            new_save.Position.Y = Convert.ToInt32(new_savePosition_Y);

        Console.Write("Health: ");
        string new_saveHealth = Console.ReadLine();
        if (new_saveHealth.Trim() == "")
            new_save.Health = save.Health;
        else
            new_save.Health = Convert.ToInt32(new_saveHealth);

        Console.Write("Inventory: ");
        List<string> new_inventory = new List<string>();
        string loot;
        do
        {
            loot = Console.ReadLine();
            if (loot!="")
                new_inventory.Add(loot); 
        }
        while (loot!="");
        
        if (new_inventory.Count == 0)
            new_save.Inventory = save.Inventory;
        else
            new_save.Inventory = new_inventory;

        string user_save = JsonConvert.SerializeObject(new_save, Formatting.Indented);
        File.WriteAllText($"{savesDirectory}/{entry.File}", user_save);

        var settings = new JsonSerializerSettings
        {
            DateFormatString = "yyyy-MM-dd'T'HH:mm:ss"
        };
        entry.UpdatedAt = DateTime.Now;
        string user_index = JsonConvert.SerializeObject(entries, Formatting.Indented,settings);
        File.WriteAllText(indexPath, user_index);
    }

    static void SaveIndex(string indexPath, List<SaveEntry> entries)
    {
        foreach (SaveEntry saveEntry in entries)
        {
            if (saveEntry.isBackup == null)
            {
                saveEntry.isBackup = false;
            }
        }
        string user_index = JsonConvert.SerializeObject(entries, Formatting.Indented);

        File.WriteAllText($"{indexPath}", user_index);
    }

    static void CreateBackup_I()
    {
        Console.Write("\nВведите имя сохранения, для которого хотите сделать резервную копию: ");
        string nameSave = Console.ReadLine();

        SaveEntry interestEntry = FindByName(indexList,nameSave);
        if (interestEntry != null)
        {
            CreateBackup(savesPath, backupPath, interestEntry);
        }
    }

    static void CreateBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        //сохраняем новый файл
        SaveData saveData = LoadSave(savesDirectory,entry);
        string json = JsonConvert.SerializeObject(saveData, Formatting.Indented);
        File.WriteAllText($"{backupsDirectory}/{entry.File}", json);

        //сохраняем копию в index.json
        entry.isBackup = true;
        entry.Name += "-copy";
        List<SaveEntry> newList = LoadIndex();
        newList.Add(entry);
        SaveIndex(indexPath, newList);
        
    }

    static void RestoreBackup_I()
    {
        Console.Write("\nВведите имя сохранения, чью резервную копию вы хотите восстановить: ");
        string nameSave = Console.ReadLine();

        List<SaveEntry> onlyBackups = OnlyBackups();

        SaveEntry interestEntry = FindByName(onlyBackups, nameSave);
        if (interestEntry != null)
        {
            RestoreBackup(savesPath, backupPath, interestEntry);
        }
    }

    static void RestoreBackup(string savesDirectory, string backupsDirectory, SaveEntry entry)
    {
        SaveData saveData = LoadSave(backupsDirectory,entry);

        string json = JsonConvert.SerializeObject(saveData, Formatting.Indented);
        File.WriteAllText($"{savesDirectory}/{entry.File}", json);
    }

    static void DeleteSave_I()
    {
        Console.Write("\nВведите имя сохранения, которое хотите удалить: ");
        string nameSave = Console.ReadLine();


        List<SaveEntry> onlySaves = OnlySaves();
        SaveEntry interestEntry = FindByName(onlySaves, nameSave);

        if (interestEntry != null)
        {
            DeleteSave(savesPath, indexPath, indexList, interestEntry);
        }
    }

    static void DeleteSave(string savesDirectory, string indexPath, List<SaveEntry> entries, SaveEntry entry)
    {
        if (File.Exists($"{savesDirectory}/{entry.File}"))
            File.Delete($"{savesDirectory}/{entry.File}");
        else
            Console.WriteLine("Файл не найден");

        entries.RemoveAll(entry_rem => entry_rem.Name == entry.Name);
        SaveIndex(indexPath,indexList);
    }
}
