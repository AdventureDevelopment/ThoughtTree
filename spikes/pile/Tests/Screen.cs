using System.Collections.Immutable;
using Contributions.App.Core.Writing;
using Contributions.App.Features.Capture;
using Contributions.App.Features.Focus;
using Contributions.App.Features.Map;
using Contributions.App.Features.MultiSelect;
using Contributions.App.Features.Outline;
using Contributions.App.Features.Search;
using Contributions.App.General;
using Contributions.App.Harness;
using Contributions.App.Parts.Bar;
using Contributions.App.Parts.History;
using Contributions.App.Parts.Menu;
using Contributions.App.Parts.Overlays;
using Contributions.App.Parts.Panes;
using Contributions.Domain;
using Contributions.Shell;
using Fluxor;
using Microsoft.Extensions.DependencyInjection;

namespace Contributions.Tests;

/// The tree's log as the tests need it: it can fail.
public sealed class Log : ITreeLog
{
    private readonly Memory seed = new(null);

    public List<TreeEvent> Written { get; } = [];

    public bool Fails { get; set; }

    public IReadOnlyList<TreeEvent> Load() => this.seed.Load();

    public Task Append(IReadOnlyList<TreeEvent> events)
    {
        if (this.Fails)
        {
            throw new IOException("no space");
        }

        this.Written.AddRange(events);
        return Task.CompletedTask;
    }
}

public sealed class FakePage : IPageVisibility
{
    public event Action? Hidden;

    public void Hide() => this.Hidden?.Invoke();
}

/// Both panes without a browser: what their rows would show, and what a user can do. A row signs up when it appears and shows only what it was told since.
public sealed class Screen
{
    private const PaneId Pane = PaneId.Left;

    private readonly IServiceProvider services;
    private readonly IDispatcher dispatcher;
    private readonly FakePage page = new();
    private readonly Dictionary<PaneId, (ListPosition Position, double At)> lists = [];
    private readonly Dictionary<(PaneId Pane, RowKey Row), (IReadOnlyList<Decoration> Looks, ISignedUp SignedUp)> drawn = [];

    public Screen(string? without = null, params IEntry[] more)
    {
        SynchronizationContext.SetSynchronizationContext(null);
        this.services = new ServiceCollection()
            .AddSingleton<ITreeLog>(this.Log)
            .AddSingleton<INames>(new Memory(null))
            .AddSingleton<IPageVisibility>(this.page)
            .AddApp([.. AppEntries.Parts.Concat(AppEntries.Features).Where(entry => entry.Name != without), .. more])
            .BuildServiceProvider().CreateScope().ServiceProvider.WithTree();
        this.dispatcher = this.services.GetRequiredService<IDispatcher>();
        this.services.GetRequiredService<IStore>().UnhandledException += (_, failed) => this.Failures.Add(failed.Exception.Message);
        this.services.GetRequiredService<IActionSubscriber>().SubscribeToAction<IEvent>(this, this.Hear);
        this.services.GetRequiredService<IStore>().InitializeAsync();
    }

    public Log Log { get; } = new();

    /// To another app, for example.
    public void GoToTheBackground() => this.page.Hide();

    public List<string> Failures { get; } = [];

    public IEnumerable<IDecorator> Contributors => this.services.GetServices<IDecorator>();

    /// Every time a row was told its looks, the first time included.
    public List<(PaneId Pane, string Item)> Told { get; } = [];

    /// One line per row: indented by depth, ▸ when collapsed, [..] when written in, the highlight in *..*, then the marks.
    public string Rows => string.Join("\n", this.RowsOf(Pane));

    public Tree Tree => this.services.GetRequiredService<TreeStore>().Tree;

    public PaneOutline Outline => this.services.GetRequiredService<OutlineDisplay>().Of(Pane);

    public string? Heading => this.HeadingOf(Pane);

    public string? HeadingOf(PaneId pane) => this.services.GetRequiredService<FocusDisplay>().Heading(pane) is { } head ? head.IsWritten ? $"[{this.Lines.Of(head.Opener)!.Text}]" : head.Title : null;

    public bool Offers(string command) => this.services.GetRequiredService<CommandBar>().For(Pane).Any(offer => offer.Name == command && offer.Available);

    public void Choose(string command, PaneId pane = Pane) => this.services.GetRequiredService<CommandBar>().Choose(pane, command);

    public IEnumerable<string> InTheBar => this.services.GetRequiredService<CommandBar>().For(Pane).Select(command => command.Name);

    /// What multi-select puts into the bar: how many, and what "All" reads.
    public string Ticking => this.services.GetRequiredService<TickingDisplay>().Of(Pane) is { } ticking ? $"{ticking.Count} {(ticking.AllShownAreTicked ? "None" : "All")}" : "";

    public bool TheBarIsFilled => this.services.GetRequiredService<CommandBar>().IsFilled(Pane);

    public void All() => this.dispatcher.Dispatch(new AllTapped(Pane));

    public void Done() => this.dispatcher.Dispatch(new TickingEnded(Pane));

    public void GoTo(string item, PaneId pane = Pane) => this.dispatcher.Dispatch(new RowFocused(pane, new RowKey(item)));

    public void TapFold(string item) => this.dispatcher.Dispatch(this.Outline.FoldOf(new RowKey(item)));

    public void Search(string words) => this.dispatcher.Dispatch(SearchInput.Of(Pane, words));

    public void LeaveFocus() => this.dispatcher.Dispatch(new BackFor(this.services.GetRequiredService<FocusDisplay>().Heading(Pane)!.Name, Pane));

    public void Back() => this.dispatcher.Dispatch(new BackAsked());

    public IEnumerable<string> History => this.services.GetRequiredService<IState<HistoryState>>().Value.Entries.Select(entry => entry.Name.Value.Split(' ')[0]);

    public Notice Notice => this.services.GetRequiredService<IState<HistoryState>>().Value.Notice;

    public IEnumerable<string> Overlays => this.services.GetRequiredService<OverlaysDisplay>().Shown.Select(one => one.Name);

    public string ExportText => this.services.GetRequiredService<App.Features.Export.ExportDisplay>().Text;

    public ItemMenu Menu => this.services.GetRequiredService<ItemMenu>();

    public void OpenMenu(string item) => this.dispatcher.Dispatch(new MenuAsked(Pane, new RowKey(item)));

    public void CloseOverlay(string name) => this.dispatcher.Dispatch(new OverlayClosed(new OpenedName(name)));

    public string? AtTheFinger => this.services.GetRequiredService<FingerDisplay>().In(Pane);

    public void Lift(string item) => this.dispatcher.Dispatch(new RowLifted(Pane, new RowKey(item)));

    public void Drop(string item, string? over, RowHalf half) => this.dispatcher.Dispatch(this.Outline.Dropped(new RowKey(item), over is null ? null : new RowKey(over), half));

    public void Happens(IEvent happened) => this.dispatcher.Dispatch(happened);

    public string? Selected(PaneId pane = Pane) => this.services.GetServices<ISelectedItem>().Select(one => one.In(pane)).FirstOrDefault(item => item is not null)?.Value;

    /// The titles on the map, the middle first; null while the outline shows.
    public string? Map => this.MapOf(Pane);

    public string? MapOf(PaneId pane) => this.services.GetRequiredService<MapDisplay>().Nodes(pane, PaneStanding.Waiting) is { Count: > 0 } nodes ? string.Join(", ", nodes.Select(node => node.Title + string.Concat(this.MapLooks(pane, node.Item)))) : null;

    /// Who has the keyboard once everything has settled: an overlay, a field, or a row in a pane.
    public string Keyboard => string.Join(" and ", this.Overlays.TakeLast(1).Concat(Enum.GetValues<PaneId>().SelectMany(this.KeyboardIn)).Concat(this.Lines.Open.Select(line => line.By).Distinct().Where(by => this.services.GetRequiredService<LineDisplay>().Of(by)!.HasKeyboard).Select(by => $"{by.Name} field")));

    public void OpenTitle(string item, PaneId pane = Pane) => this.dispatcher.Dispatch(new TitleTapped(pane, new RowKey(item)));

    public void Type(string text) => this.Press(new Typed(text));

    public void Press(LineKey key) => this.dispatcher.Dispatch(new LineKeyPressed(this.Lines.Written!.By, new(this.Lines.Written.Line.Item.Value), key));

    public LinesState Lines => this.services.GetRequiredService<IState<LinesState>>().Value;

    public void Does(object command) => this.dispatcher.Dispatch(command);

    public ImmutableList<TreeEvent> Unsaved => this.services.GetRequiredService<TreeStore>().Unsaved;

    public IEnumerable<string> CollapsedViews => this.services.GetRequiredService<IState<OutlineState>>().Value.Collapsed.Keys.Select(folds => folds.View);

    public IEnumerable<string> Suggestions => this.Offered.Select(one => one.Name);

    public void TakeSuggestion(string name) => this.Type(this.Offered.Single(one => one.Name == name).Title);

    private IReadOnlyList<Suggestion> Offered => this.services.GetRequiredService<LineDisplay>().Of(this.Lines.Written!.By)!.Suggestions;

    public bool HasCaptureButton => this.services.GetRequiredService<CaptureDisplay>().HasButton;

    /// The lines of the open sheet, as Rows.
    public IEnumerable<string>? Capture => this.services.GetRequiredService<CaptureDisplay>().Rows()?.Select(row => new string(' ', 2 * row.Depth) + (row.Title ?? $"[{this.Lines.Of(CaptureDisplay.Opener)!.Text}]"));

    /// Enter, and nothing in the next line.
    public void Finish()
    {
        this.Press(new Enter());
        if (this.Lines.Written is not null)
        {
            this.Press(new Escape());
        }
    }

    public void Drop() => this.dispatcher.Dispatch(new LineKeyPressed(this.Lines.Written!.By, new(this.Lines.Written.Line.Item.Value), new Escape()));

    public void Tap(string item, Look look)
    {
        var mark = this.LooksOf(Pane, new RowKey(item)).OfType<Mark>().Single(mark => mark.Look == look);
        this.drawn[(Pane, new RowKey(item))].SignedUp.Tap(mark);
    }

    public void Elsewhere(params TreeEvent[] events) => this.services.GetRequiredService<TreeStore>().Receive(events);

    public IEnumerable<string> RowsOf(PaneId pane)
    {
        var outline = this.services.GetRequiredService<OutlineDisplay>().Of(pane);
        return outline.Rows.Select(row =>
        {
            var face = outline.Face(row.Key, PaneStanding.Waiting);
            var looks = this.LooksOf(pane, row.Key);
            var title = face.Standing is RowStanding.Written
                ? $"[{this.Lines.Of(PaneOutline.OpenerOf(pane))!.Text}]"
                : string.Concat(Contributions.Shell.Features.Outline.TitleParts.Of(face.Title, looks).Select(part => part.Found ? $"*{part.Text}*" : part.Text));
            var marks = looks.OfType<Mark>().Select(mark => mark.Look switch { Look.EmptyCircle => " ○", Look.FullCircle => " ●", Look.Star => " ★", _ => $" #{mark.Text}" });
            return new string(' ', 2 * row.Depth) + (row.Fold is Fold.Collapsed ? "▸" : "") + (looks.OfType<WholeRow>().Any() ? $"~{title}" : title) + string.Concat(marks);
        });
    }

    private IEnumerable<string> KeyboardIn(PaneId pane)
    {
        var standing = this.services.GetRequiredService<PanesDisplay>().Of(pane);
        var outline = this.services.GetRequiredService<OutlineDisplay>().Of(pane);
        if (this.services.GetService<MapDisplay>()?.Nodes(pane, standing) is { Count: > 0 } nodes)
        {
            return nodes.Where(node => node.Keyboard is NodeKeyboard.HasIt).Select(node => $"{pane} map {node.Item.Value}");
        }

        return outline.Rows.Where(row => outline.Face(row.Key, standing).Keyboard is RowKeyboard.HasIt).Select(row => $"{pane} {row.Key.Value}");
    }

    private IReadOnlyList<Decoration> LooksOf(PaneId pane, RowKey row) => this.drawn.TryGetValue((pane, row), out var one) ? Spots.Shown(one.Looks) : [];

    private IEnumerable<string> MapLooks(PaneId pane, RowKey item) => Spots.Shown([.. this.Contributors.Select(one => one.In(pane)).OfType<Looks>().SelectMany(looks => looks.Of(this.Tree.Find(new(item.Value))!))])
        .Select(look => look switch { Mark { Look: Look.EmptyCircle } => "○", Mark { Look: Look.FullCircle } => "●", Mark { Look: Look.Star } => "★", Mark mark => $"#{mark.Text}", WholeRow => "~", _ => "" });

    /// The pages of a pane from below, without the first one.
    public IEnumerable<string> PileOf(PaneId pane = Pane) => this.services.GetRequiredService<IState<PanesState>>().Value.Piles[pane].Skip(1).Select(page => $"{page.Shows} {page.About!.Value.Value}");

    /// The names of all pages, by pane, from below, and the same as History has them.
    public (IReadOnlyList<OpenedName> Pile, IReadOnlyList<OpenedName> InHistory) PagesIn(PaneId pane)
    {
        var names = this.services.GetRequiredService<IState<PanesState>>().Value.Piles[pane].Skip(1).Select(page => page.Name).ToList();
        return (names, [.. this.services.GetRequiredService<IState<HistoryState>>().Value.Entries.Select(entry => entry.Name).Where(names.Contains)]);
    }

    public IReadOnlyList<OpenThing> HistoryEntries => this.services.GetRequiredService<IState<HistoryState>>().Value.Entries;

    /// The user scrolls the list of a pane; nobody is told.
    public void Scroll(double to, PaneId pane = Pane) => this.lists[pane] = this.lists[pane] with { At = to };

    /// Null while no list is drawn.
    public double? ScrolledTo(PaneId pane = Pane) => this.lists.TryGetValue(pane, out var list) ? list.At : null;

    /// As the component does it: the list that is drawn hears the event first, then lists come and go.
    private void Hear(IEvent happened)
    {
        this.Draw();
        if (this.services.GetService<OutlineDisplay>() is not { } outline)
        {
            return;
        }

        foreach (var pane in Enum.GetValues<PaneId>())
        {
            if (this.lists.TryGetValue(pane, out var list) && list.Position.Read(happened, () => list.At) is { } read)
            {
                this.dispatcher.Dispatch(read);
            }

            if (!outline.ShowsIn(pane))
            {
                this.lists.Remove(pane);
                continue;
            }

            var isThere = this.lists.TryGetValue(pane, out var drawn);
            var (position, at) = isThere ? drawn : (new ListPosition(outline, pane), 0);
            this.lists[pane] = (position, (isThere ? position.GoesTo(happened) : position.GoesTo()) ?? at);
        }
    }

    private void Draw()
    {
        if (this.services.GetService<OutlineDisplay>() is not { } outline || this.services.GetService<IDecorations>() is not { } decorations)
        {
            return;
        }

        var there = Enum.GetValues<PaneId>().SelectMany(pane => outline.Of(pane).Rows.Select(row => (Pane: pane, Row: row.Key))).ToHashSet();
        foreach (var gone in this.drawn.Keys.Where(place => !there.Contains(place)).ToList())
        {
            this.drawn[gone].SignedUp.Dispose();
            this.drawn.Remove(gone);
        }

        foreach (var place in there.Where(place => !this.drawn.ContainsKey(place)))
        {
            IReadOnlyList<Decoration> first = [];
            var signedUp = decorations.SignUp(place.Pane, place.Row, looks =>
            {
                first = looks;
                this.Told.Add((place.Pane, place.Row.Value));
                if (this.drawn.TryGetValue(place, out var known))
                {
                    this.drawn[place] = known with { Looks = looks };
                }
            });
            this.drawn[place] = (first, signedUp);
        }
    }
}
