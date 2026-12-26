using AppStore.Shared.Display;
using AppStore.Shared.States;
using AppStore.Shared.Persist;
using AppStore.Shared.Tree;

namespace AppStore.Shared;

/// The pretend file: how long it takes and how many thoughts are in it.
public interface IPretendFile
{
    Task<int> Read();
}

/// Gives the screen its turn between two parts of long work.
public interface IPace
{
    Task NextTurn();
}

public sealed record Ports(TreeStore Tree, ISliceStorage Storage, IPretendFile File, IPace Pace, IIds Ids)
{
    public const int ImportPart = 500;
}

/// What a user can do; the dumb components and the tests both go through it.
public interface IUserActions
{
    void Tick(PaneId pane, ItemId item);

    void Focus(PaneId pane, ItemId item);

    void BeginWriting(PaneId pane, ItemId item);

    void Type(string text);

    void FinishWriting();

    void DropWriting();

    void ArchiveTicked(PaneId pane);

    void Undo();

    void StartImport();

    void AnswerImport(bool yes);

    void CancelImport();
}

/// The same handle on both versions, for the tests and the measurement.
public interface IRunningApp
{
    IUserActions User { get; }

    TreeStore Tree { get; }

    BoardView View { get; }

    IReadOnlyList<string> Failures { get; }

    Task Start();
}
