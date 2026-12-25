namespace ThoughtTree.Client.App.Diagnostics;

internal sealed class AppRuns
{
    public const int MostLines = 5_000;

    private DroppedLines dropped;
    private List<AppRun> earlier;

    public AppRuns(IReadOnlyList<AppRun> stored, IIdGenerator ids)
    {
        this.dropped = stored.FirstOrDefault(run => run.Key == DroppedLines.Key) is { } lines ? DroppedLines.From(lines) : new DroppedLines();
        this.earlier = [.. stored.Where(run => run.Key != DroppedLines.Key)];
        this.Current = new AppRun(AppRunKey.After(this.earlier.Select(run => run.Key.Number).DefaultIfEmpty().Max(), ids));
    }

    public AppRun Current { get; }

    public string? LastLineBefore => this.earlier is [.., var last] ? last.Lines.LastOrDefault() : null;

    private IEnumerable<AppRun> All => this.earlier.Prepend(this.dropped.Shown).Append(this.Current);

    public static AppRuns From(IEnumerable<KnownBlock> stored, IIdGenerator ids) => new([.. RunsIn(stored)], ids);

    public bool IsTooLong() => this.All.Sum(run => run.Count) > MostLines;

    public DroppedBlock DropTheOldestBlock(TimeSpan at)
    {
        var run = this.earlier is [var oldest, ..] ? oldest : this.Current;
        var block = run.TakeOutTheOldestBlock() ?? this.TakeOutTheFirstLinesOf(run);
        return new DroppedBlock(run.KeyOf(block), this.dropped.Add(new LogCount(block.Count), at));
    }

    public void Clear()
    {
        this.dropped = new DroppedLines();
        this.earlier = [];
        this.Current.DropAllBlocks();
    }

    public IEnumerable<string> LinesOfEachRun() =>
        this.All.Where(run => run.Count > 0).Select(run => string.Join('\n', run.Lines));

    private static IEnumerable<AppRun> RunsIn(IEnumerable<KnownBlock> stored) =>
        stored.GroupBy(block => block.Place.Run)
            .OrderBy(run => run.Key.Number)
            .ThenBy(run => run.Key.Random, StringComparer.Ordinal)
            .Select(run => AppRun.From(run.Key, run));

    private LogBlock TakeOutTheFirstLinesOf(AppRun run)
    {
        this.earlier.Remove(run);
        return run.Head;
    }
}
