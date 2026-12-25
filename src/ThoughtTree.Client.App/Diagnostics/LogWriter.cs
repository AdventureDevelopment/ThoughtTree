namespace ThoughtTree.Client.App.Diagnostics;

internal sealed class LogWriter
{
    private static readonly TimeSpan Soon = TimeSpan.FromSeconds(1);

    private readonly ILogStore store;
    private readonly ITimer timer;
    private readonly Dictionary<LogPageKey, MadeWhenWritten> changed = [];
    private readonly List<LogPageKey> dropped = [];
    private readonly Action switchedOffElsewhere;
    private EarlierPages earlier = EarlierPages.Stay;
    private Waiting waiting = Waiting.Nothing;
    private LogSwitches switches;

    public LogWriter(ILogStore store, TimeProvider time, Action write, Action switchedOffElsewhere)
    {
        this.store = store;
        this.switchedOffElsewhere = switchedOffElsewhere;
        this.timer = time.CreateTimer(_ => write(), null, Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
    }

    private delegate StoredPage MadeWhenWritten();

    private enum Waiting
    {
        Nothing,
        ForTheTimer,
    }

    public LogStorage Storage { get; private set; } = LogStorage.Kept;

    public void Start(StoredLog stored)
    {
        this.Storage = stored.Storage;
        this.dropped.AddRange(stored.Pages.Select(page => page.Key).Where(key => key.Place() is null));
    }

    public bool HasPagesToDrop() => this.dropped.Count > 0;

    public void Change(LogLoading loading, LogPage page) => this.Change(loading.KeyOf(page), () => loading.Stored(page));

    public void Change(StoredPage page) => this.Change(page.Key, () => page);

    public void Drop(LogPageKey page)
    {
        this.changed.Remove(page);
        this.dropped.Add(page);
    }

    public void DropAll()
    {
        this.changed.Clear();
        this.dropped.Clear();
        this.earlier = EarlierPages.Go;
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
        var change = new LogChange(this.earlier, [.. this.changed.Values.Select(page => page())], [.. this.dropped]);
        this.earlier = EarlierPages.Stay;
        this.changed.Clear();
        this.dropped.Clear();
        if (this.Storage is LogStorage.Kept)
        {
            _ = this.WriteAsync(change);
        }
    }

    private void Change(LogPageKey key, MadeWhenWritten page)
    {
        this.dropped.Remove(key);
        this.changed[key] = page;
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
