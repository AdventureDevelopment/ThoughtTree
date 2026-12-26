using AppStore.Shared.Events;

namespace AppStore.Shared.Tree;

public interface ITreeLog
{
    Task<IReadOnlyList<TreeEvent>> Load();

    Task Append(IReadOnlyList<TreeEvent> events);
}

/// The pretend tree store, equal in both versions. An event is in the tree only after the log has it (ADR-088).
public sealed class TreeStore(ITreeLog log)
{
    private readonly ITreeLog log = log;
    private Task lastWrite = Task.CompletedTask;

    public event Action<TreeEventsArrived>? Arrived;

    public Tree Tree { get; private set; } = Tree.Empty;

    public async Task Load() => this.Tree = Tree.Empty.With(await this.log.Load());

    /// One write after the other: "decide" runs when its turn comes, so it sees what the write before it did.
    public Task Write(Origin origin, Func<Tree, IReadOnlyList<TreeEvent>> decide)
    {
        this.lastWrite = this.WriteAfter(this.lastWrite, origin, decide);
        return this.lastWrite;
    }

    private async Task WriteAfter(Task earlier, Origin origin, Func<Tree, IReadOnlyList<TreeEvent>> decide)
    {
        await earlier.ContinueWith(_ => { }, TaskContinuationOptions.ExecuteSynchronously);
        var events = decide(this.Tree);
        if (events.Count == 0)
        {
            return;
        }

        await this.log.Append(events);
        this.Tree = this.Tree.With(events);
        this.Arrived?.Invoke(new TreeEventsArrived(events, origin, this.Tree));
    }
}
