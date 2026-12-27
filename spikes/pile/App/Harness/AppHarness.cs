using System.Diagnostics;
using Contributions.App.Features.MultiSelect;
using Contributions.App.Features.Search;
using Contributions.App.Features.Tags;
using Contributions.App.General;
using Contributions.App.Core.Writing;
using Contributions.App.Features.Outline;
using Contributions.Domain;
using Fluxor;

namespace Contributions.App.Harness;

public sealed record Timing(string Event, double MedianMilliseconds);

/// Not part of the app: storage that answers at once, the other device, and the time per event.
public sealed class Memory(int? items, bool longTitles = false) : ITreeLog, INames
{
    private const string LongEnd = " with a title that goes on and on, so that it needs a second line and often a third one in a narrow pane, which makes its row higher than the others";

    private readonly int? items = items;
    private readonly bool longTitles = longTitles;
    private int last;

    public int? Thoughts { get; init; }

    public IReadOnlyList<TreeEvent> Load() => this.Thoughts is { } thoughts ? ThoughtSeeds.Of(thoughts) : this.items is { } count ? this.Flat(count) : Branches();

    public Task Append(IReadOnlyList<TreeEvent> events) => Task.CompletedTask;

    public string Next() => $"new-{++this.last}";

    private List<TreeEvent> Flat(int count) =>
        [.. Enumerable.Range(1, count).Select(number => Seed($"seed-{number}", $"Thought {number}{(this.longTitles && number % 5 == 0 ? LongEnd : "")}", null, number == 1 ? null : $"seed-{number - 1}"))];

    private static List<TreeEvent> Branches() =>
    [
        Seed("ideas", "Ideas", null, null),
        Seed("book", "Write a book", "ideas", null),
        Seed("chapter", "First chapter", "book", null),
        Seed("garden", "Garden", "ideas", "book"),
        Seed("travel", "Travel", null, "ideas"),
        Seed("rome", "Rome", "travel", null),
        Seed("lisbon", "Lisbon", "travel", "rome"),
        Seed("notebook", "Notebook", null, "travel"),
    ];

    private static Created Seed(string item, string title, string? parent, string? after) =>
        new(new("seed"), new(item), title, new Position(parent is null ? null : new ItemId(parent), after is null ? null : new ItemId(after)));
}

/// As an import that is ready.
public sealed record SheetArrived : IOpensOverlay
{
    public OpenedName Name => new("arrived");

    public PaneId Pane => PaneId.Left;

    public string Contents => "arrived";

    public WantedBy By => WantedBy.Itself;
}

public sealed class AppHarness(TreeStore tree, IDispatcher dispatcher)
{
    private static readonly ActionId Elsewhere = new("elsewhere");

    private readonly TreeStore tree = tree;
    private readonly IDispatcher dispatcher = dispatcher;

    public void ArchiveElsewhere(string item) => this.tree.Receive(new Archived(Elsewhere, new ItemId(item)));

    public void RenameElsewhere(string item, string title) => this.tree.Receive(new Renamed(Elsewhere, new ItemId(item), title));

    /// A jump into a pane that no tap in the browser has prepared, as by a link.
    public void JumpTo(string pane, string item) => this.dispatcher.Dispatch(new RowFocused(Enum.Parse<PaneId>(pane), new RowKey(item)));

    private bool ticking;

    private IEvent ToggleTicking()
    {
        this.ticking = !this.ticking;
        return this.ticking ? new TickingBegan(PaneId.Left) : new TickingEnded(PaneId.Left);
    }

    public Timing[] Run(int runs, int eventsPerRun)
    {
        var count = 0;
        this.dispatcher.Dispatch(new TitleTapped(PaneId.Left, new RowKey("seed-2")));
        var typed = Time("typed letter in a title", runs, eventsPerRun, () => this.dispatcher.Dispatch(new LineKeyPressed(PaneOutline.OpenerOf(PaneId.Left), new RowKey("seed-2"), new Typed($"Title {++count}"))));
        this.dispatcher.Dispatch(new LineKeyPressed(PaneOutline.OpenerOf(PaneId.Left), new RowKey("seed-2"), new Escape()));
        var ticking = Time("ticking begins or ends", runs, eventsPerRun, () => this.dispatcher.Dispatch(this.ToggleTicking()));
        this.dispatcher.Dispatch(this.ToggleTicking());
        var tick = Time("tick", runs, eventsPerRun, () => this.dispatcher.Dispatch(new DecorationTapped(PaneId.Left, new RowKey("seed-3"), TickCircle.Id, "")));
        var all = Time("All or None", runs, eventsPerRun, () => this.dispatcher.Dispatch(new AllTapped(PaneId.Left)));
        this.dispatcher.Dispatch(this.ToggleTicking());
        var tag = Time("a tag added or taken away", runs, eventsPerRun, () => this.dispatcher.Dispatch(new TagItems([new ItemId("seed-3")])));
        return
        [
            tick,
            ticking,
            all,
            typed,
            Time("letter in the search field", runs, eventsPerRun, () => this.dispatcher.Dispatch(new SearchTyped(PaneId.Left, ++count % 2 == 0 ? "Thou" : "Thoug"))),
            tag,
        ];
    }

    /// What is alive on the .NET side.
    public double MegabytesInUse() => GC.GetTotalMemory(forceFullCollection: true) / 1048576.0;

    public void MoveElsewhere(string item, string parent) => this.tree.Receive(new Moved(Elsewhere, new ItemId(item), new Position(new ItemId(parent), null)));

    public void SheetArrives() => this.dispatcher.Dispatch(new SheetArrived());

    public void ArchiveAllButOne()
    {
        var items = this.tree.Tree.Outline().Skip(1).Select(row => row.Item.Id).ToList();
        this.tree.Receive([.. items.Select(item => new Archived(Elsewhere, item))]);
    }

    private static Timing Time(string name, int runs, int eventsPerRun, Action happens)
    {
        for (var warmUp = 0; warmUp < eventsPerRun; warmUp++)
        {
            happens();
        }

        var times = new List<double>();
        for (var run = 0; run < runs; run++)
        {
            var started = Stopwatch.GetTimestamp();
            for (var next = 0; next < eventsPerRun; next++)
            {
                happens();
            }

            times.Add(Stopwatch.GetElapsedTime(started).TotalMilliseconds / eventsPerRun);
        }

        times.Sort();
        return new Timing(name, times[runs / 2]);
    }
}
