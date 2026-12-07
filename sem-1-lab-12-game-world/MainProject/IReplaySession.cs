using System.Collections.Generic;

namespace GameReplay;

public interface IReplaySession
{
    ReplayFrame GetFrame();

    void Step();
}

public readonly record struct ReplayCell(int X, int Y);

public readonly record struct Chest(int X, int Y, bool isOpen);

public sealed record ReplayFrame(
    IReadOnlyList<string> MapRows, //список доступный только для чтения
    int Health,
    int CompletedSteps,
    int TotalSteps,
    ReplayCell? LastTarget, //координаты клетки, возможно отсутствующие (если хода еще не было)
    string LogText);
