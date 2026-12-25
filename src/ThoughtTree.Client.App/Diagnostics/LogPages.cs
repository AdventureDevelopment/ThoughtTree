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

    public static LogPages From(IEnumerable<KnownPage> stored, IIdGenerator ids) => new([.. LoadingsIn(stored)], ids);

    public bool IsTooLong() => this.All.Sum(loading => loading.Count) > MostLines;

    public DroppedPage DropTheOldestPage(TimeSpan at)
    {
        var loading = this.earlier is [var oldest, ..] ? oldest : this.Current;
        var page = loading.TakeOutTheOldestPage() ?? this.TakeOutTheFirstLinesOf(loading);
        return new DroppedPage(loading.KeyOf(page), this.dropped.Add(new LogCount(page.Count), at));
    }

    public void Clear()
    {
        this.dropped = new DroppedLines();
        this.earlier = [];
        this.Current.DropAllPages();
    }

    public IEnumerable<string> LinesOfEachLoading() =>
        this.All.Where(loading => loading.Count > 0).Select(loading => string.Join('\n', loading.Lines));

    private static IEnumerable<LogLoading> LoadingsIn(IEnumerable<KnownPage> stored) =>
        stored.GroupBy(page => page.Place.Loading)
            .OrderBy(loading => loading.Key.Number)
            .ThenBy(loading => loading.Key.Random, StringComparer.Ordinal)
            .Select(loading => LogLoading.From(loading.Key, loading));

    private LogPage TakeOutTheFirstLinesOf(LogLoading loading)
    {
        this.earlier.Remove(loading);
        return loading.Head;
    }
}
