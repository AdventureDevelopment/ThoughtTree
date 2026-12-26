using System.Collections.Immutable;
using LineSpike.Domain;

namespace LineSpike.App.General;

public interface ITreeLog
{
    IReadOnlyList<TreeEvent> Load();

    Task Append(IReadOnlyList<TreeEvent> events);
}

public interface INames
{
    ItemId Next();
}

/// The tree shows an event at once; it counts as saved only when the log has it (ADR-088). What could not be saved waits and goes along with the next write.
public sealed class TreeStore(ITreeLog log)
{
    private readonly ITreeLog log = log;
    private Task saving = Task.CompletedTask;

    public event Action<TreeChanged>? Changed;

    public Tree Tree { get; private set; } = Tree.Empty;

    public ImmutableList<TreeEvent> Unsaved { get; private set; } = [];

    public void Load() => this.Show(this.log.Load());

    public void Receive(params TreeEvent[] events) => this.Show(events);

    public void Write(IReadOnlyList<TreeEvent> events)
    {
        if (events.Count == 0)
        {
            return;
        }

        this.Unsaved = this.Unsaved.AddRange(events);
        this.Show(events);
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
            this.Show([]);
        }
    }

    private void Show(IEnumerable<TreeEvent> events)
    {
        this.Tree = this.Tree.With(events);
        this.Changed?.Invoke(new TreeChanged(this.Tree));
    }
}
