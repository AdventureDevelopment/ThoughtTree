namespace ThoughtTree.Client.App.Diagnostics;

internal sealed class LogPages
{
    public const int MostLines = 5_000;

    private DroppedLines dropped;
    private List<LogLoading> earlier;

    public LogPages(IReadOnlyList<LogLoading> stored, IIdGenerator ids)
    {
        this.dropped = stored.FirstOrDefault(loading => loading.Key == DroppedLines.Key) is { } lines ? DroppedLines.From(lines) : new DroppedLines();
        this.earlier = [.. stored.Where(loading => loading.Key != DroppedLines.Key)];
        this.Current = new LogLoading(LoadingKey.After(this.earlier.Select(loading => loading.Key.Number).DefaultIfEmpty().Max(), ids));
    }

    public LogLoading Current { get; }

    public string? LastLineBefore => this.earlier is [.., var last] ? last.Lines.LastOrDefault() : null;

    private IEnumerable<LogLoading> All => this.earlier.Prepend(this.dropped.Shown).Append(this.Current);

    public static LogPages From(IReadOnlyList<StoredPage> stored, IIdGenerator ids) =>
        new([.. stored.GroupBy(page => page.Key.Loading()).OrderBy(loading => loading.Key.Number).ThenBy(loading => loading.Key.Random, StringComparer.Ordinal).Select(loading => LogLoading.From(loading.Key, loading))], ids);

    public bool IsTooLong() => this.All.Sum(loading => loading.Count) > MostLines;

    public LogPageKey DropTheOldestPage(TimeSpan at, out StoredPage note)
    {
        var loading = this.earlier.FirstOrDefault() ?? this.Current;
        var page = loading.TakeOutTheOldestPage() ?? loading.Head;
        if (page == loading.Head)
        {
            this.earlier.RemoveAt(0);
        }

        note = this.dropped.Add(page.Count, at);
        return loading.KeyOf(page);
    }

    public ClearedLog Clear()
    {
        var cleared = new ClearedLog(this.dropped, this.earlier, this.Current.TakeOutAllPages());
        this.dropped = new DroppedLines();
        this.earlier = [];
        return cleared;
    }

    public void PutBack(ClearedLog cleared)
    {
        this.dropped = cleared.Dropped;
        this.earlier = [.. cleared.Earlier];
        this.Current.PutBack(cleared.Pages);
    }

    public IEnumerable<string> LinesOfEachLoading() =>
        this.All.Where(loading => loading.Count > 0).Select(loading => string.Join('\n', loading.Lines));
}
