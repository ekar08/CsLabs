namespace sem_1_lab_04_event_log;

class Program
{
    //превращает записи типа LogEntry обратно в string (для проверки работы)
    static string LogEntryToString(LogEntry log)
    {
        string result = $"{log.Timestamp} = [{log.Level}] = [{log.Category}] = {log.Message}";

        return result;
    }

    struct LogEntry()
    {
        public DateTime Timestamp;
        public string Level;
        public string Category;
        public string Message;
    }

    static void Main()
    {
        string[] serverLog = File.ReadAllLines("./event_server.log");
        LogEntry[] allLogEntries = ParseLog(serverLog);
        Console.WriteLine(GetServerStatus(allLogEntries));
    }


    static LogEntry[] ParseLog(string[] lines)
    {
        LogEntry[] logEntriesArray = new LogEntry[lines.Length];

        for (int j=0; j<lines.Length; j++)
        {
            string log = lines[j];
            LogEntry currentEntry = new LogEntry();

            int firstOpen = log.IndexOf('[');
            int firstClose = log.IndexOf(']');
            int secondOpen = log.IndexOf('[', firstOpen+1);
            int secondClose = log.IndexOf(']', firstClose+1);
            
            currentEntry.Timestamp = Convert.ToDateTime(log.Substring(0, 23));
            currentEntry.Level = log.Substring(firstOpen+1, firstClose-firstOpen-1);
            currentEntry.Category = log.Substring(secondOpen+1, secondClose-secondOpen-1);
            currentEntry.Message = log.Substring(secondClose+2);
            
            logEntriesArray[j] = currentEntry;

        }
        return logEntriesArray;
    }


    static LogEntry[] FilterByDate(LogEntry[] entries, DateTime date)
    {
        List<LogEntry> filterList = new List<LogEntry>();

        foreach (LogEntry log in entries)
        {
            if(log.Timestamp.Date == date.Date)
            {
                filterList.Add(log);
            }
        }
            
        LogEntry[] filterResult = filterList.ToArray();
            
        return filterResult;
    }


    static LogEntry[] FilterByLevel(LogEntry[] entries, string level)
    {
        List<LogEntry> filterList = new List<LogEntry>();

        foreach (LogEntry log in entries)
        {
            if(log.Level == level)
            {
                filterList.Add(log);
            }
                
        }

        LogEntry[] filterResult = filterList.ToArray();
            
        return filterResult;
    }


    static LogEntry[] FilterByCategory(LogEntry[] entries, string category)
    {
        List<LogEntry> filterList = new List<LogEntry>();

        foreach (LogEntry log in entries)
        {
            if(log.Category == category)
            {
                filterList.Add(log);
            }
        }
        LogEntry[] filterResult = filterList.ToArray();
            
        return filterResult;
    }


    static LogEntry[] Search(LogEntry[] entries, string text)
    {
        List<LogEntry> filterList = new List<LogEntry>();
        string textLower = text.ToLower();

        foreach (LogEntry log in entries)
        {
            string message = log.Message.ToLower();
            if (message.Contains(textLower))
            {
                filterList.Add(log);
            }
        }

        LogEntry[] filterResult = filterList.ToArray();
            
        return filterResult;
    }


    static int CountByLevel(LogEntry[] entries, string level)
    {
        LogEntry[] filterLevel = FilterByLevel(entries,level);
        int countLevels = filterLevel.Length;
        return countLevels;
    }

    
    static string GetServerStatus(LogEntry[] entries)
    {
        int errorCount = CountByLevel(entries,"Error");
        int fatalCount = CountByLevel(FilterByCategory(entries,"Server"),"Fatal");

        string serverStatus = "";
        if (fatalCount != 0)
        {
            serverStatus = "КРИТИЧЕСКАЯ ОШИБКА: сервер остановлен";
        }

        else if (errorCount != 0 && fatalCount == 0)
        {
            serverStatus = "Есть ошибки: требуется проверка";
        }
        
        else if (errorCount == 0 && fatalCount == 0)
        {
            serverStatus = "Сервер работает штатно";
        }
  
        return serverStatus;
    }
}
