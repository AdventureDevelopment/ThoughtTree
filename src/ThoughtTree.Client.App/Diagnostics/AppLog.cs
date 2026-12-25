namespace ThoughtTree.Client.App.Diagnostics;

public sealed class AppLog
{
    private const string FirstLine = "thoughttree-app-log 2";

    private const string BetweenLoadings = "\n\n";

    private readonly IIdGenerator ids;
    private readonly ILogStore store;
    private readonly AppBuild build;
    private readonly PageClock clock;
    private readonly LogWriter writer;
    private readonly List<EarlyLine> early = [];
    private LogPages pages;
    private WrittenLine? last;
    private LogChoice? choice;

    public AppLog(TimeProvider time, IIdGenerator ids, ILogStore store, AppBuild build)
    {
        this.ids = ids;
        this.store = store;
        this.build = build;
        this.clock = new PageClock(time);
        this.writer = new LogWriter(store, time, this.Write, this.TakeOverTheSwitchOff);
        this.pages = new LogPages([], ids);
    }

    internal event Action? SwitchedOffElsewhere;

    public LogKeeping Keeping => this.choice is { } chosen ? this.KeepingAsChosen(chosen) : LogKeeping.Starting;

    public LogStorage Storage => this.writer.Storage;

    public bool IsOn() => this.Keeping is LogKeeping.On or LogKeeping.Always;

    internal void Tell(LogLine line) => this.Add(LogActor.App, line);

    internal void TellCounted(LogLine line, LogCount times)
    {
        if (this.last is { } written && written.Entry.Repeats(LogActor.App, line))
        {
            this.Repeat(written, times);
        }
        else
        {
            this.PlaceAndWriteSoon(this.clock.Now, LogActor.App, line, times);
        }
    }

    internal void TellBefore(TimeSpan ago, LogLine line) => this.TellAt(this.clock.Now - ago, line);

    internal void TellAt(TimeSpan at, LogLine line) => this.PlaceAndWriteSoon(at, LogActor.App, line, LogCount.One);

    internal void Add(LogActor actor, LogLine line) => this.PlaceAndWriteSoon(this.clock.Now, actor, line, LogCount.One);

    internal WrittenLine? AddNow(LogActor actor, LogLine line)
    {
        var written = this.Place(this.clock.Now, actor, line, LogCount.One);
        if (this.IsOn())
        {
            this.Write();
        }

        return written;
    }

    internal void Repeat(WrittenLine written, LogCount times)
    {
        written.Entry.Repeat(this.clock.Now, times);
        this.writer.Change(this.pages.Current, written.Page);
        this.writer.WriteSoon();
    }

    internal void CountFrom(PageOpening opening)
    {
        this.clock.CountFrom(opening);
        var openedBefore = this.clock.OpenedBeforeTheStart;
        EarlyLine[] sinceTheStart = [.. this.early];
        this.early.Clear();
        this.early.AddRange(OpeningLines.Of(opening, openedBefore));
        this.early.AddRange(sinceTheStart.Select(line => line with { At = openedBefore + line.At }));
    }

    internal async Task StartAsync(Func<LogWord, IEnumerable<LogLine>> firstLines, Func<PageOpening?> readOpening)
    {
        var stored = await this.store.ReadAsync();
        if (readOpening() is { } opening)
        {
            this.CountFrom(opening);
        }

        this.writer.Start(stored);
        this.pages = LogPages.From([.. stored.Pages.Where(page => page.Key.IsReadable())], this.ids);
        this.choice = stored.Choice;
        if (this.IsOn())
        {
            this.Open(TimeSpan.Zero, firstLines(PreviousLoading.EndOf(this.pages.LastLineBefore)));
            foreach (var line in this.early.OrderBy(line => line.At))
            {
                this.Place(line.At, line.Actor, line.Line, line.Times);
            }

            this.Write();
        }
        else if (this.writer.HasPagesToDrop())
        {
            this.Write();
        }

        this.early.Clear();
    }

    internal void SwitchOn(CausedLine switching, IEnumerable<LogLine> firstLines)
    {
        this.Choose(LogChoice.On);
        if (this.pages.Current.Head.Count == 0)
        {
            this.pages.Current.Head.Add(new LogEntry(this.clock.Now, switching.Actor, switching.Line, LogCount.One));
            this.Open(this.clock.Now, firstLines);
        }
        else
        {
            this.Place(this.clock.Now, switching.Actor, switching.Line, LogCount.One);
        }

        this.Write();
    }

    internal void SwitchOff(CausedLine switching)
    {
        this.Place(this.clock.Now, switching.Actor, switching.Line, LogCount.One);
        this.Write();
        this.Choose(LogChoice.Off);
    }

    internal void Clear(CausedLine clearing)
    {
        this.pages.Clear();
        this.writer.DropAll();
        this.writer.Change(this.pages.Current, this.pages.Current.Head);
        this.last = null;
        this.Place(this.clock.Now, clearing.Actor, clearing.Line, LogCount.One);
        this.Write();
    }

    internal LogText ToText() => new(string.Join(BetweenLoadings, this.pages.LinesOfEachLoading()) is { Length: > 0 } lines ? $"{FirstLine}\n{lines}" : FirstLine);

    private void Open(TimeSpan at, IEnumerable<LogLine> firstLines)
    {
        var current = this.pages.Current;
        foreach (var line in firstLines)
        {
            current.Head.Add(new LogEntry(at, LogActor.App, line, LogCount.One));
        }

        this.writer.Change(current, current.Head);
    }

    private void PlaceAndWriteSoon(TimeSpan at, LogActor actor, LogLine line, LogCount times)
    {
        if (this.Place(at, actor, line, times) is not null)
        {
            this.writer.WriteSoon();
        }
    }

    private WrittenLine? Place(TimeSpan at, LogActor actor, LogLine line, LogCount times)
    {
        switch (this.Keeping)
        {
            case LogKeeping.Starting:
                this.early.Add(new EarlyLine(at, actor, line, times));
                return null;
            case LogKeeping.Off:
                return null;
            case LogKeeping.On:
            case LogKeeping.Always:
                break;
        }

        var page = this.pages.Current.PageForTheNextLine();
        var entry = new LogEntry(at, actor, line, times);
        page.Add(entry);
        this.writer.Change(this.pages.Current, page);
        this.DropWhatIsTooMuch();
        return this.last = new WrittenLine(entry, page);
    }

    private void DropWhatIsTooMuch()
    {
        while (this.pages.IsTooLong())
        {
            this.writer.Drop(this.pages.DropTheOldestPage(this.clock.Now, out var note));
            this.writer.Change(note);
        }
    }

    private void Write() => this.writer.Write();

    private LogKeeping KeepingAsChosen(LogChoice chosen) => chosen switch
    {
        LogChoice.On => this.build.IsAlwaysLogged() ? LogKeeping.Always : LogKeeping.On,
        LogChoice.Off => this.build.IsAlwaysLogged() ? LogKeeping.Always : LogKeeping.Off,
    };

    private void Choose(LogChoice chosen)
    {
        this.choice = chosen;
        this.writer.Choose(chosen);
    }

    private void TakeOverTheSwitchOff()
    {
        if (this.Keeping is LogKeeping.On)
        {
            this.choice = LogChoice.Off;
            this.SwitchedOffElsewhere?.Invoke();
        }
    }
}
