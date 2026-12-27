using System.Collections.Immutable;
using Contributions.App.Core;
using Contributions.App.Core.Writing;
using Contributions.App.General;
using Contributions.Domain;
using Fluxor;

namespace Contributions.App.Features.Outline;

public enum Fold
{
    NothingInside,
    Open,
    Collapsed,
}

public sealed record OutlineRow(RowKey Key, int Depth, Fold Fold);

public enum RowStanding
{
    Plain,
    Current,
    Written,
}

public enum RowKeyboard
{
    Elsewhere,
    TabStop,
    HasIt,
}

/// What the outline knows about a row at the moment it is drawn.
public sealed record RowFace(string Title, RowStanding Standing, RowKeyboard Keyboard);

/// What to draw again after an event: the list, or single rows.
public sealed record Redraw(bool List, IReadOnlyCollection<RowKey> Rows);

/// Hands each pane its rows. Asked after an event, when all states have taken it, so it may read several.
public sealed class OutlineDisplay(IState<TreeState> tree, IState<OutlineState> outline, IEnumerable<IViewSource> views, IState<LinesState> lines, IEnumerable<IOpenThings> openThings, IEnumerable<IPages> pages) : IShownItems
{
    private readonly IState<OutlineState> outline = outline;
    private readonly IReadOnlyList<IOpenThings> openThings = [.. openThings];
    private readonly IPages? pages = pages.SingleOrDefault();
    private readonly Dictionary<PaneId, PaneOutline> panes = Enum.GetValues<PaneId>()
        .ToDictionary(pane => pane, pane => new PaneOutline(pane, tree, outline, [.. views], lines));

    public PaneOutline Of(PaneId pane) => this.panes[pane];

    /// Not while another page lies over the rows.
    public bool ShowsIn(PaneId pane) => this.pages.TopOf(pane).Shows == Page.Rows;

    /// Where the list of the pane should stand, on which page; no position as long as the user has it.
    public (OpenedName Page, double? Position) ScrollIn(PaneId pane) => (this.pages.TopOf(pane).Name, this.outline.Value.Places.In(pane)?.Scroll);

    /// What Back can close without another page coming to show: a search, a menu. The pages have their own places.
    public IReadOnlyList<OpenThing> OpenOnThePages() => [.. this.openThings.SelectMany(source => source.Open).Where(one => this.pages?.Has(one.Name) != true)];

    IReadOnlyList<ItemId>? IShownItems.In(PaneId pane) => this.ShowsIn(pane) ? this.panes[pane].ItemsShown() : null;

    /// A view that no pane shows, and whose collapsed items last no longer than it does.
    public bool IsForgotten(Folds folds) => folds.Last is FoldsLast.WhileTheViewShows && this.panes.Values.All(pane => pane.Folds != folds);
}

public sealed class PaneOutline(PaneId pane, IState<TreeState> tree, IState<OutlineState> outline, IReadOnlyList<IViewSource> sources, IState<LinesState> lines)
{
    private readonly PaneId pane = pane;
    private readonly IState<TreeState> tree = tree;
    private readonly IState<OutlineState> outline = outline;
    private readonly IReadOnlyList<IViewSource> sources = sources;
    private readonly IState<LinesState> lines = lines;

    private (Tree Tree, IReadOnlyList<View> Views) viewedFrom = (Tree.Empty, []);
    private ViewRows viewed = ViewRows.WholeTree(Tree.Empty);
    private (Listed? Listed, Tree? Tree) itemsFrom;
    private IReadOnlyList<ItemId> items = [];
    private (ViewRows Viewed, ImmutableHashSet<ItemId> Collapsed, WrittenGap? Gap)? listedFrom;
    private Listed listed = new([], ImmutableDictionary<RowKey, int>.Empty);
    private (Listed Listed, Here Presence) drawn = (new([], ImmutableDictionary<RowKey, int>.Empty), new Here(null, null, false));

    private (Tree Tree, Line? Line, WrittenGap? Gap) gapFrom = (Tree.Empty, null, null);

    /// In the row of this item, or, if the tree does not have it, in a row of its own there.
    private sealed record WrittenGap(ItemId Item, Position? At);

    private sealed record Here(ItemId? Current, ItemId? Written, bool OnRows);

    private sealed record Listed(IReadOnlyList<OutlineRow> Rows, IReadOnlyDictionary<RowKey, int> Places);

    /// The row somebody writes in is not where it belongs, because that does not show.
    public bool TheLineStandsInAtTheEnd { get; private set; }

    public IReadOnlyList<OutlineRow> Rows => this.List().Rows;

    public Folds Folds => this.View().Folds;

    /// The item whose inside is shown, if it is not the whole tree.
    public ItemId? Home => this.View().Home;

    public RowKey? Written => this.lines.Value.Of(OpenerOf(this.pane)) is { } line ? RowKey.Of(line.Item) : null;

    /// The name under which a line of this pane is opened.
    public static Opener OpenerOf(PaneId pane) => new($"outline {pane}");

    /// The menu of a row makes it the selected one; the row somebody writes in is that already, and to leave it would end the line.
    public IEnumerable<IEvent> MenuOf(RowKey row) => row == this.Written ? [new MenuAsked(this.pane, row)] : [new RowFocused(this.pane, row), new MenuAsked(this.pane, row)];

    /// As the row shows it: in a search, what does not match is not there.
    public bool HasInside(RowKey row) => this.List() is var (rows, places) && places.TryGetValue(row, out var place) && rows[place].Fold is not Fold.NothingInside;

    public IEvent FoldOf(RowKey row) => new FoldTapped(this.Folds, row);

    /// Asked after every event while ticking, so it is cached.
    public IReadOnlyList<ItemId> ItemsShown()
    {
        var from = (this.List(), this.tree.Value.Tree);
        if (!ReferenceEquals(from.Item1, this.itemsFrom.Listed) || !ReferenceEquals(from.Tree, this.itemsFrom.Tree))
        {
            this.itemsFrom = from;
            this.items = [.. from.Item1.Rows.Select(row => row.Key.Item).Where(item => from.Tree.Find(item) is not null)];
        }

        return this.items;
    }

    private Here Presence => new(this.outline.Value.SelectedIn(this.pane), this.Written?.Item, this.outline.Value.OnRows.Contains(this.pane));

    /// The pane's standing is what the panes told; without it nobody here can say who has the keyboard.
    public RowFace Face(RowKey row, PaneStanding standsHere)
    {
        var now = this.Presence;
        var item = this.tree.Value.Tree.Find(row.Item);
        var standing = now.Written == row.Item ? RowStanding.Written : now.Current == row.Item ? RowStanding.Current : RowStanding.Plain;
        var keyboard = this.TabStop(now) != row ? RowKeyboard.Elsewhere
            : standsHere is PaneStanding.Active && now.OnRows && standing is RowStanding.Current ? RowKeyboard.HasIt : RowKeyboard.TabStop;
        return new RowFace(item?.Title ?? "", standing, keyboard);
    }

    /// The row the keyboard goes to from this one with that key.
    public RowKey? RowFor(RowKey row, string key)
    {
        var (rows, places) = this.List();
        int? next = (key, places.GetValueOrDefault(row, -1)) switch
        {
            (_, -1) => null,
            ("ArrowDown", var place) when place + 1 < rows.Count => place + 1,
            ("ArrowUp", > 0 and var place) => place - 1,
            ("Home", _) => 0,
            ("End", _) => rows.Count - 1,
            _ => null,
        };
        return next is { } index ? rows[index].Key : null;
    }

    /// The one row that looks different when the pane is told something else.
    public RowKey? RowThatMayHaveTheKeyboard => this.TabStop(this.Presence);

    /// Where the selection goes when its row is gone: the next one above that is left, otherwise below. Null while it still shows.
    /// A row that went while something else was open is not among those before: then what it stood in.
    public RowKey? Neighbour(RowKey gone, IReadOnlyList<OutlineRow> before)
    {
        var (rows, places) = this.List();
        if (places.ContainsKey(gone) || rows.Count == 0)
        {
            return null;
        }

        if (!before.Any(row => row.Key == gone))
        {
            return this.tree.Value.Tree.Above(gone.Item).Select(RowKey.Of).FirstOrDefault(places.ContainsKey, rows[0].Key);
        }

        var was = before.Index().First(row => row.Item.Key == gone).Index;
        return before.Take(was).Reverse().Concat(before.Skip(was + 1)).Select(row => row.Key).FirstOrDefault(places.ContainsKey, rows[0].Key);
    }

    /// The upper half of a row means before it, the lower half after it, or as the first one inside if what is in it shows.
    public IEvent Dropped(RowKey row, RowKey? over, RowHalf half)
    {
        var now = this.tree.Value.Tree;
        var (rows, places) = this.List();
        if (over is not { } target || now.Find(target.Item) is not { } item || !places.TryGetValue(target, out var place))
        {
            return new DragGivenUp();
        }

        return new ItemDropped(this.pane, row, half is RowHalf.Lower && rows[place].Fold is Fold.Open ? new Position(item.Id, null)
            : new Position(item.Parent, half is RowHalf.Lower ? item.Id : now.Before(item.Id)));
    }

    public Redraw After(IEvent happened)
    {
        var (before, now) = (this.drawn, (Listed: this.List(), this.Presence));
        this.drawn = now;
        var rows = new HashSet<RowKey>();
        if (happened is TreeEventsArrived arrived)
        {
            rows.UnionWith(arrived.Events.Select(one => RowKey.Of(one.Item)));
        }

        if (before.Presence != now.Presence || before.Listed != now.Listed)
        {
            ItemId?[] touched = [before.Presence.Current, now.Presence.Current, before.Presence.Written, now.Presence.Written];
            rows.UnionWith(touched.OfType<ItemId>().Select(RowKey.Of));
            rows.UnionWith(new[] { TabStop(before.Listed, before.Presence), TabStop(now.Listed, now.Presence) }.OfType<RowKey>());
        }

        return new Redraw(before.Listed != now.Listed, rows);
    }

    /// D-95: inside an item that shows what is in it, otherwise directly below it; with nothing chosen, at the end of the view.
    public Position NewLineFrom(IReadOnlyList<ItemId> chosen)
    {
        var (rows, places) = this.List();
        var now = this.tree.Value.Tree;
        return chosen is [var item] && places.TryGetValue(RowKey.Of(item), out var place)
            ? rows[place].Fold is Fold.Open ? new Position(item, null) : new Position(now.Find(item)?.Parent, item)
            : now.EndOf(this.View().Home);
    }

    private static RowKey? TabStop(Listed listed, Here presence) =>
        presence.Current is { } item && listed.Places.ContainsKey(RowKey.Of(item)) ? RowKey.Of(item) : listed.Rows.Count > 0 ? listed.Rows[0].Key : null;

    private RowKey? TabStop(Here presence) => TabStop(this.List(), presence);

    private ViewRows View()
    {
        var now = this.tree.Value.Tree;
        var views = this.sources.Select(source => source.For(this.pane)).OfType<View>().ToList();
        if (!ReferenceEquals(now, this.viewedFrom.Tree) || !views.SequenceEqual(this.viewedFrom.Views))
        {
            var fresh = ViewRows.Of(now, views);
            this.viewedFrom = (now, views);
            this.viewed = fresh.Home == this.viewed.Home && fresh.Folds == this.viewed.Folds && fresh.Rows.SequenceEqual(this.viewed.Rows) ? this.viewed : fresh;
        }

        return this.viewed;
    }

    private Listed List()
    {
        var from = (Viewed: this.View(), Collapsed: this.outline.Value.CollapsedIn(this.Folds), Gap: this.GapNow());
        if (this.listedFrom != from)
        {
            this.listedFrom = from;
            this.TheLineStandsInAtTheEnd = false;
            var rows = this.WithTheWrittenLine(this.WithoutTheCollapsed(from.Viewed, from.Collapsed), from.Gap);
            this.listed = rows.SequenceEqual(this.listed.Rows) ? this.listed : new Listed(rows, rows.Index().ToDictionary(row => row.Item.Key, row => row.Index));
        }

        return this.listed;
    }

    private List<OutlineRow> WithoutTheCollapsed(ViewRows view, ImmutableHashSet<ItemId> collapsed)
    {
        var rows = new List<OutlineRow>(view.Rows.Count + 1);
        var hiddenBelow = int.MaxValue;
        for (var index = 0; index < view.Rows.Count; index++)
        {
            var (item, depth) = view.Rows[index];
            if (depth > hiddenBelow)
            {
                continue;
            }

            var hasInside = index + 1 < view.Rows.Count && view.Rows[index + 1].Depth > depth;
            var closed = hasInside && collapsed.Contains(item);
            hiddenBelow = closed ? depth : int.MaxValue;
            rows.Add(new OutlineRow(RowKey.Of(item), depth, closed ? Fold.Collapsed : hasInside ? Fold.Open : Fold.NothingInside));
        }

        return rows;
    }

    /// A typed letter changes the line and not the gap.
    private WrittenGap? GapNow()
    {
        var (now, line) = (this.tree.Value.Tree, this.lines.Value.Of(OpenerOf(this.pane)));
        if (!ReferenceEquals(now, this.gapFrom.Tree) || line?.Item != this.gapFrom.Line?.Item || line?.New != this.gapFrom.Line?.New)
        {
            var gap = line is null ? null : new WrittenGap(line.Item, now.Find(line.Item) is null ? line.PlaceIn(now) : null);
            this.gapFrom = (now, line, gap == this.gapFrom.Gap ? this.gapFrom.Gap : gap);
        }

        return this.gapFrom.Gap;
    }

    private (int Index, int Depth) AtTheEnd(List<OutlineRow> rows)
    {
        this.TheLineStandsInAtTheEnd = true;
        return (rows.Count, 0);
    }

    /// The line somebody writes in is always there: where it was opened, or at the end when that place is not shown.
    private List<OutlineRow> WithTheWrittenLine(List<OutlineRow> rows, WrittenGap? gap)
    {
        if (gap is null || rows.Exists(row => row.Key.Item == gap.Item))
        {
            return rows;
        }

        var (index, depth) = (gap.At is { } at ? Gap.PlaceOf([.. rows.Select(row => new ViewRow(row.Key.Item, row.Depth))], at, this.View().Home) : null) ?? this.AtTheEnd(rows);
        rows.Insert(index, new OutlineRow(RowKey.Of(gap.Item), depth, Fold.NothingInside));
        return rows;
    }
}
