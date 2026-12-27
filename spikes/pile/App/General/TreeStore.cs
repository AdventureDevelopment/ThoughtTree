using System.Collections.Immutable;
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

/// The pretend tree store. It shows an event at once (spike of the active line: otherwise the next line has nothing to stand under); saved it is only when the log has it (ADR-088). What could not be saved goes along with the next write.
public sealed class TreeStore(ITreeLog log)
{
    private readonly ITreeLog log = log;
    private Task saving = Task.CompletedTask;

    public event Action<TreeEventsArrived>? Arrived;

    public Tree Tree { get; private set; } = Tree.Empty;

    public ImmutableList<TreeEvent> Unsaved { get; private set; } = [];

    public void Load() => this.Show([.. this.log.Load()], Origin.Elsewhere, []);

    public void Receive(params TreeEvent[] events) => this.Show(events, Origin.Elsewhere, events);

    public void Write(IReadOnlyList<TreeEvent> events)
    {
        if (events.Count == 0)
        {
            return;
        }

        this.Unsaved = this.Unsaved.AddRange(events);
        this.Show(events, Origin.Here, events);
        if (this.saving.IsCompleted)
        {
            this.saving = this.Save();
        }
    }

    private async Task Save()
    {
        while (!this.Unsaved.IsEmpty)
        {
            var batch = this.Unsaved;
            try
            {
                await this.log.Append(batch);
            }
            catch (IOException)
            {
                return;
            }

            this.Unsaved = this.Unsaved.RemoveRange(0, batch.Count);
        }
    }

    private void Show(IReadOnlyList<TreeEvent> events, Origin from, IReadOnlyList<TreeEvent> told)
    {
        this.Tree = this.Tree.With(events);
        this.Arrived?.Invoke(new TreeEventsArrived(told, this.Tree, from));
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
