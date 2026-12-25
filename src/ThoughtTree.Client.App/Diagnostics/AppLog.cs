using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Diagnostics;

public sealed class AppLog
{
    internal const string SwitchedOffName = "log.off";

    private const string FirstLine = "thoughttree-app-log 1";

    private const string BetweenLoadings = "\n\n";

    private static readonly LogLine SwitchedOff = LogLine.Named(LogWord.Of(SwitchedOffName));

    private static readonly LogLine SwitchedOn = LogLine.Named(LogWord.Of("log.on"));

    private static readonly LogLine Emptied = LogLine.Named(LogWord.Of("log.cleared"));

    private readonly TimeProvider time;
    private readonly IIdGenerator ids;
    private readonly ILogStore store;
    private readonly LogWriter writer;
    private readonly long startedAt;
    private readonly List<EarlyLine> early = [];
    private TimeSpan openedBeforeTheStart;
    private LogPages pages;
    private WrittenLine? last;
    private Clearing? clearing;

    public AppLog(TimeProvider time, IIdGenerator ids, ILogStore store)
    {
        this.time = time;
        this.ids = ids;
        this.store = store;
        this.writer = new LogWriter(store, time, this.Write);
        this.startedAt = time.GetTimestamp();
        this.pages = new LogPages([], ids);
    }

    public LogKeeping Keeping { get; private set; } = LogKeeping.Starting;

    public LogStorage Storage => this.writer.Storage;

    internal LogClearing Clearable => this.clearing is null ? LogClearing.NothingToBringBack : LogClearing.CanBeTakenBack;

    private TimeSpan Now => this.openedBeforeTheStart + this.time.GetElapsedTime(this.startedAt);

    public bool IsOn() => this.Keeping is LogKeeping.On or LogKeeping.Always;

    public void Add(LogLine line)
    {
        if (this.Place(this.Now, line, 1) is not null)
        {
            this.writer.WriteSoon();
        }
    }

    internal static bool IsAlwaysKeptAt(AppPlace place) => KeepingAt(place, LogKeeping.Off) is LogKeeping.Always;

    internal WrittenLine? AddAtOnce(LogLine line)
    {
        var written = this.Place(this.Now, line, 1);
        this.WriteIfOn();
        return written;
    }

    internal void AddOrJoin(LogLine line, ItemCount times)
    {
        if (this.last is { } written && written.Entry.Repeats(line))
        {
            this.Repeat(written, times);
        }
        else if (this.Place(this.Now, line, times.Value) is not null)
        {
            this.writer.WriteSoon();
        }
    }

    internal void Repeat(WrittenLine written, ItemCount times)
    {
        written.Entry.Repeat(this.Now, times.Value);
        this.writer.Change(this.pages.Current, written.Page);
        this.writer.WriteSoon();
    }

    internal void AddBefore(TimeSpan ago, LogLine line) => this.AddAt(this.Now - ago, line);

    internal void AddAt(TimeSpan at, LogLine line)
    {
        if (this.Place(at, line, 1) is not null)
        {
            this.writer.WriteSoon();
        }
    }

    internal async Task StartAsync(AppPlace place, Func<LogWord, IEnumerable<LogLine>> opening, Func<PageOpening?> opened)
    {
        var stored = await this.store.ReadAsync();
        this.CountFromTheOpening(opened());
        this.writer.Start(stored);
        this.pages = LogPages.From([.. stored.Pages.Where(page => page.Key.IsReadable())], this.ids);
        this.Keeping = KeepingAt(place, stored.Keeping);
        if (this.IsOn())
        {
            this.Open(TimeSpan.Zero, opening(PreviousLoading.EndOf(this.pages.LastLineBefore)));
            foreach (var line in this.early.OrderBy(line => line.At))
            {
                this.Place(line.At, line.Line, 1);
            }

            this.Write();
        }
        else if (this.writer.HasPagesToDrop())
        {
            this.Write();
        }

        this.early.Clear();
    }

    internal void SwitchOn(IEnumerable<LogLine> opening)
    {
        this.Keeping = LogKeeping.On;
        if (this.pages.Current.Head.Count == 0)
        {
            this.Open(this.Now, opening.Prepend(SwitchedOn));
        }
        else
        {
            this.Place(this.Now, SwitchedOn, 1);
        }

        this.Write();
    }

    internal void SwitchOff()
    {
        this.Place(this.Now, SwitchedOff, 1);
        this.Keeping = LogKeeping.Off;
        this.Write();
    }

    internal void Clear()
    {
        var cleared = this.pages.Clear();
        foreach (var key in cleared.KeysIn(this.pages.Current))
        {
            this.writer.Drop(key);
        }

        this.last = null;
        this.clearing = new Clearing(cleared, this.Place(this.Now, Emptied, 1));
        this.Write();
    }

    internal void UndoClearing()
    {
        if (this.clearing is not { } undone)
        {
            return;
        }

        this.pages.PutBack(undone.Cleared);
        foreach (var page in undone.Cleared.StoredIn(this.pages.Current))
        {
            this.writer.Change(page);
        }

        if (undone.Line is { } line)
        {
            line.Page.Remove(line.Entry);
            this.writer.Change(this.pages.Current, line.Page);
        }

        this.clearing = null;
        this.Write();
    }

    internal void ForgetTheCleared() => this.clearing = null;

    internal LogText ToText() => new(string.Join(BetweenLoadings, this.pages.LinesOfEachLoading()) is { Length: > 0 } lines ? $"{FirstLine}\n{lines}" : FirstLine);

    private static LogKeeping KeepingAt(AppPlace place, LogKeeping stored) => place switch
    {
        AppPlace.Preview or AppPlace.TestSite => LogKeeping.Always,
        AppPlace.Unknown => stored,
    };

    private void CountFromTheOpening(PageOpening? opening)
    {
        if (opening is null)
        {
            return;
        }

        this.openedBeforeTheStart = opening.OpenedAgo - this.time.GetElapsedTime(this.startedAt);
        EarlyLine[] sinceTheStart = [.. this.early];
        this.early.Clear();
        this.early.AddRange(OpeningLines.Of(opening, this.openedBeforeTheStart));
        this.early.AddRange(sinceTheStart.Select(line => line with { At = this.openedBeforeTheStart + line.At }));
    }

    private void Open(TimeSpan at, IEnumerable<LogLine> opening)
    {
        var current = this.pages.Current;
        foreach (var line in opening)
        {
            current.Head.Add(new LogEntry(at, line));
        }

        this.writer.Change(current, current.Head);
    }

    private WrittenLine? Place(TimeSpan at, LogLine line, int times)
    {
        switch (this.Keeping)
        {
            case LogKeeping.Starting:
                this.early.Add(new EarlyLine(at, line));
                return null;
            case LogKeeping.Off:
                return null;
            case LogKeeping.On:
            case LogKeeping.Always:
                break;
        }

        var page = this.pages.Current.PageForTheNextLine();
        var entry = new LogEntry(at, line, times);
        page.Add(entry);
        this.writer.Change(this.pages.Current, page);
        this.DropWhatIsTooMuch();
        return this.last = new WrittenLine(entry, page);
    }

    private void DropWhatIsTooMuch()
    {
        while (this.pages.IsTooLong())
        {
            this.writer.Drop(this.pages.DropTheOldestPage(this.Now, out var note));
            this.writer.Change(note);
        }
    }

    private void WriteIfOn()
    {
        if (this.IsOn())
        {
            this.Write();
        }
    }

    private void Write() => this.writer.Write(this.Keeping);

    private sealed record Clearing(ClearedLog Cleared, WrittenLine? Line);
}
