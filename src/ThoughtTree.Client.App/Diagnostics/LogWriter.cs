namespace ThoughtTree.Client.App.Diagnostics;

internal sealed class LogWriter
{
    private static readonly TimeSpan Soon = TimeSpan.FromSeconds(1);

    private readonly ILogStore store;
    private readonly ITimer timer;
    private readonly Dictionary<LogPageKey, Func<StoredPage>> changed = [];
    private readonly List<LogPageKey> dropped = [];
    private Waiting waiting = Waiting.Nothing;

    public LogWriter(ILogStore store, TimeProvider time, Action write)
    {
        this.store = store;
        this.timer = time.CreateTimer(_ => write(), null, Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
    }

    private enum Waiting
    {
        Nothing,
        ForTheTimer,
    }

    public LogStorage Storage { get; private set; } = LogStorage.Kept;

    public void Start(StoredLog stored)
    {
        this.Storage = stored.Storage;
        this.dropped.AddRange(stored.Pages.Select(page => page.Key).Where(key => !key.IsReadable()));
    }

    public bool HasPagesToDrop() => this.dropped.Count > 0;

    public void Change(LogLoading loading, LogPage page) => this.changed[loading.KeyOf(page)] = () => loading.Stored(page);

    public void Change(StoredPage page)
    {
        this.dropped.Remove(page.Key);
        this.changed[page.Key] = () => page;
    }

    public void Drop(LogPageKey page)
    {
        this.changed.Remove(page);
        this.dropped.Add(page);
    }

    public void WriteSoon()
    {
        if (this.waiting is Waiting.Nothing)
        {
            this.waiting = Waiting.ForTheTimer;
            this.timer.Change(Soon, Timeout.InfiniteTimeSpan);
        }
    }

    public void Write(LogKeeping keeping)
    {
        this.waiting = Waiting.Nothing;
        this.timer.Change(Timeout.InfiniteTimeSpan, Timeout.InfiniteTimeSpan);
        var change = new LogChange([.. this.changed.Values.Select(page => page())], [.. this.dropped], keeping);
        this.changed.Clear();
        this.dropped.Clear();
        if (this.Storage is LogStorage.Kept)
        {
            _ = this.WriteAsync(change);
        }
    }

    private async Task WriteAsync(LogChange change) => this.Storage = await this.store.WriteAsync(change);
}
