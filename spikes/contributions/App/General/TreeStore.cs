using Contributions.Domain;
using Fluxor;

namespace Contributions.App.General;

public interface ITreeLog
{
    IReadOnlyList<TreeEvent> Load();

    Task Append(IReadOnlyList<TreeEvent> events);
}

public interface INames
{
    string Next();
}

/// The pretend tree store. An event is in the tree only after the log has it (ADR-088); one write after the other.
public sealed class TreeStore(ITreeLog log)
{
    private readonly ITreeLog log = log;
    private Task lastWrite = Task.CompletedTask;

    public event Action<TreeEventsArrived>? Arrived;

    public Tree Tree { get; private set; } = Tree.Empty;

    public void Load()
    {
        this.Tree = Tree.Empty.With(this.log.Load());
        this.Arrived?.Invoke(new TreeEventsArrived([], this.Tree));
    }

    public Task Write(Func<Tree, IReadOnlyList<TreeEvent>> decide)
    {
        this.lastWrite = this.WriteAfter(this.lastWrite, decide);
        return this.lastWrite;
    }

    private async Task WriteAfter(Task earlier, Func<Tree, IReadOnlyList<TreeEvent>> decide)
    {
        await earlier.ContinueWith(_ => { }, TaskContinuationOptions.ExecuteSynchronously);
        var events = decide(this.Tree);
        if (events.Count == 0)
        {
            return;
        }

        await this.log.Append(events);
        this.Tree = this.Tree.With(events);
        this.Arrived?.Invoke(new TreeEventsArrived(events, this.Tree));
    }
}

/// Hands the tree's events to Fluxor.
public sealed class TreeStart(TreeStore tree) : Middleware
{
    private readonly TreeStore tree = tree;

    public override Task InitializeAsync(IDispatcher dispatcher, IStore store)
    {
        this.tree.Arrived += dispatcher.Dispatch;
        this.tree.Load();
        return Task.CompletedTask;
    }
}
