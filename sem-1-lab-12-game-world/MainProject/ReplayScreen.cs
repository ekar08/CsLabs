using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace GameReplay;

public static class ReplayScreen
{
    private const string PanelSeparator = " | ";

    public static void Run(IReplaySession session) //то есть я сюда передаю какой-то интерфейс, который реализует методы интерфейса
    {
        if (Console.IsInputRedirected || Console.IsOutputRedirected)
        {
            Console.WriteLine("Запустите проигрыватель в интерактивном терминале.");
            return;
        }

        Console.OutputEncoding = Encoding.UTF8;

        while (true)
        {
            ReplayFrame frame = session.GetFrame();
            int width = Console.WindowWidth - 1;
            int height = Console.WindowHeight - 1;

            Console.Clear();
            Console.WriteLine(Render(frame, width, height));

            ConsoleKey key = Console.ReadKey(intercept: true).Key;
            if (key == ConsoleKey.Escape)
            {
                return;
            }

            if (key == ConsoleKey.Spacebar && frame.CompletedSteps < frame.TotalSteps+1)
            {
                session.Step();
            }
        }
    }

    //грубо говоря, этот метод - рисует
    internal static string Render(ReplayFrame frame, int width, int height) //что такое internal, пока пофик. важно, что Render - это метод, которому мы передаем текущий фрейм, ширину и высоту окна консоли
    {
        if (width < 20 || height < 5)
        {
            return "Увеличьте окно";
        }

        // это величины двух секций экрана. левая, правая, и общая body высота, как я поняла
        int leftWidth = (width - PanelSeparator.Length) / 2;
        int rightWidth = width - PanelSeparator.Length - leftWidth;
        int bodyHeight = height - 4;
        int visibleColumns = leftWidth / 3;

        //список логов
        var logLines = new List<string>();

        //и вот мы его заполняем
        foreach (string line in frame.LogText.Replace("\r\n", "\n").TrimEnd('\n').Split('\n'))
        {
            if (line.Length == 0)
            {
                logLines.Add(string.Empty);
                continue;
            }

            string remaining = line;
            while (remaining.Length > rightWidth)
            {
                int lastSpace = remaining.LastIndexOf(' ', rightWidth);
                int breakAt = lastSpace > 0 ? lastSpace : rightWidth;
                logLines.Add(remaining[..breakAt]);
                remaining = remaining[breakAt..].TrimStart();
            }

            logLines.Add(remaining);
        }

        if (frame.LogText.Length == 0)
        {
            logLines[0] = "Событий пока нет";
        }

        string[] visibleLog = logLines.TakeLast(bodyHeight).ToArray();
        var screen = new StringBuilder();
        screen.AppendLine(JoinPanels("Карта и игрок", "Журнал событий", leftWidth, rightWidth));
        screen.AppendLine(JoinPanels($"Здоровье: {frame.Health}", "", leftWidth, rightWidth));

        for (int y = 0; y < bodyHeight; y++)
        {
            string mapRow = y < frame.MapRows.Count
                ? FormatMapRow(frame.MapRows[y], y, frame.LastTarget, visibleColumns)
                : string.Empty;
            string logLine = y < visibleLog.Length ? visibleLog[y] : string.Empty;
            screen.AppendLine(JoinPanels(mapRow, logLine, leftWidth, rightWidth));
        }

        string progress = $"Шаг {frame.CompletedSteps} / {frame.TotalSteps}";
        string controls = frame.CompletedSteps < frame.TotalSteps
            ? "Пробел: следующий ход. Esc: выход."
            : "Сценарий завершён. Esc: выход.";
        screen.AppendLine(Clip(progress, width));
        screen.Append(Clip(controls, width));
        return screen.ToString();
    }

    //это дорисовывает [ и ] вокруг клетки, на которую мы встали
    private static string FormatMapRow(string row, int y, ReplayCell? target, int visibleColumns)
    {
        var formattedRow = new StringBuilder();
        for (int x = 0; x < Math.Min(row.Length, visibleColumns); x++)
        {
            if (target == new ReplayCell(x, y))
            {
                formattedRow.Append('[').Append(row[x]).Append(']');
            }
            else
            {
                formattedRow.Append(' ').Append(row[x]).Append(' ');
            }
        }

        return formattedRow.ToString();
    }

    //пока хз
    private static string JoinPanels(string left, string right, int leftWidth, int rightWidth)
    {
        return Clip(left, leftWidth).PadRight(leftWidth) + PanelSeparator + Clip(right, rightWidth);
    }

    //пока хз
    private static string Clip(string text, int width)
    {
        return text.Length > width ? text[..width] : text;
    }
}
