namespace ThoughtTree.Client.App.Diagnostics;

internal sealed class LogWriter
{
    private static readonly TimeSpan Soon = TimeSpan.FromSeconds(1);

    private readonly ILogStore store;
    private readonly ITimer timer;
    private readonly Dictionary<LogBlockKey, MadeWhenWritten> changed = [];
    private readonly List<LogBlockKey> dropped = [];
    private readonly Action switchedOffElsewhere;
    private EarlierBlocks earlier = EarlierBlocks.Stay;
    private Waiting waiting = Waiting.Nothing;
    private LogSwitches switches;

    public LogWriter(ILogStore store, TimeProvider time, Action write, Action switchedOffElsewhere)
    {
        this.store = store;
        this.switchedOffElsewhere = switchedOffElsewhere;
        this.timer = time.CreateTimer(_ => write(), null, Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
    }

    private delegate StoredBlock MadeWhenWritten();

    private enum Waiting
    {
        Nothing,
        ForTheTimer,
    }

    public LogStorage Storage { get; private set; } = LogStorage.Kept;

    public void Start(StoredLog stored)
    {
        this.Storage = stored.Storage;
        this.dropped.AddRange(stored.Blocks.Select(block => block.Key).Where(key => key.Place() is null));
    }

    public bool HasBlocksToDrop() => this.dropped.Count > 0;

    public void Change(AppRun run, LogBlock block) => this.Change(run.KeyOf(block), () => run.Stored(block));

    public void Change(StoredBlock block) => this.Change(block.Key, () => block);

    public void Drop(LogBlockKey block)
    {
        this.changed.Remove(block);
        this.dropped.Add(block);
    }

    public void DropAll()
    {
        this.changed.Clear();
        this.dropped.Clear();
        this.earlier = EarlierBlocks.Go;
    }

    public void Choose(LogChoice choice)
    {
        this.switches = this.switches.OneMore();
        if (this.Storage is LogStorage.Kept)
        {
            _ = this.ChooseAsync(choice);
        }
    }

    public void WriteSoon()
    {
        if (this.waiting is Waiting.Nothing)
        {
            this.waiting = Waiting.ForTheTimer;
            this.timer.Change(Soon, Timeout.InfiniteTimeSpan);
        }
    }

    public void Write()
    {
        this.waiting = Waiting.Nothing;
        this.timer.Change(Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
        var change = new LogChange(this.earlier, [.. this.changed.Values.Select(block => block())], [.. this.dropped]);
        this.earlier = EarlierBlocks.Stay;
        this.changed.Clear();
        this.dropped.Clear();
        if (this.Storage is LogStorage.Kept)
        {
            _ = this.WriteAsync(change);
        }
    }

    private void Change(LogBlockKey key, MadeWhenWritten block)
    {
        this.dropped.Remove(key);
        this.changed[key] = block;
    }

    private async Task ChooseAsync(LogChoice choice) => this.Storage = await this.store.ChooseAsync(choice);

    private async Task WriteAsync(LogChange change)
    {
        var before = this.switches;
        var written = await this.store.WriteAsync(change);
        this.Storage = written.Storage;
        if (written.Choice is LogChoice.Off && before == this.switches)
        {
            this.switchedOffElsewhere();
        }
    }
}
