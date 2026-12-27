using System.Collections.Immutable;
using Contributions.App.General;
using Contributions.Domain;
using Fluxor;

namespace Contributions.App.Features.Map;

/// Fixed pretend relations.
public static class Relations
{
    private static readonly IReadOnlyList<(string One, string Other)> All = [("rome", "book"), ("rome", "notebook"), ("rome", "lisbon"), ("book", "travel"), ("travel", "garden"), ("lisbon", "ideas")];

    public static IEnumerable<ItemId> Of(ItemId item) => All.Where(pair => pair.One == item.Value).Select(pair => new ItemId(pair.Other)).Concat(All.Where(pair => pair.Other == item.Value).Select(pair => new ItemId(pair.One)));
}

/// One item in the middle. Going to another one opens a page over this one, so Back finds the one before with what was selected in it.
public sealed record MapPage(OpenedName Name, PaneId Pane, ItemId Middle, ItemId Selected);

public sealed record MapOpened(MapPage Page) : IEvent;

public sealed record MapLeft(OpenedName Name) : IEvent;

public sealed record NodeTapped(PaneId Pane, RowKey Item);

/// OnNodes: the panes whose map gets the keyboard as soon as the pane is active.
public sealed record MapState(ImmutableList<MapPage> Pages, ImmutableHashSet<PaneId> OnNodes)
{
    public MapPage? In(PaneId pane) => this.Pages.FindLast(page => page.Pane == pane);
}

public sealed class MapFeature : Feature<MapState>
{
    public override string GetName() => "map";

    protected override MapState GetInitialState() => new([], []);
}

public static class MapReducers
{
    [ReducerMethod]
    public static MapState On(MapState state, MapOpened opened) => new(state.Pages.Add(opened.Page), state.OnNodes.Add(opened.Page.Pane));

    [ReducerMethod]
    public static MapState On(MapState state, MapLeft left) => state with { Pages = state.Pages.RemoveAll(page => page.Name == left.Name) };

    [ReducerMethod]
    public static MapState On(MapState state, RowFocused focused) => state.In(focused.Pane) is { } page
        ? new(state.Pages.Replace(page, page with { Selected = focused.Row.Item }), state.OnNodes.Add(focused.Pane))
        : state;

    [ReducerMethod]
    public static MapState On(MapState state, KeyboardWentElsewhere went) => state with { OnNodes = went.Pane is { } pane ? state.OnNodes.Remove(pane) : [] };

    [ReducerMethod]
    public static MapState On(MapState state, KeyboardLost lost) => state with { OnNodes = state.OnNodes.Add(lost.Pane) };
}

public sealed class MapEffects(IState<MapState> map, MapDisplay display, INames names)
{
    private readonly IState<MapState> map = map;
    private readonly MapDisplay display = display;
    private readonly INames names = names;

    /// The first tap selects, the second one puts it in the middle (D-168, D-169).
    [EffectMethod]
    public Task On(NodeTapped tapped, IDispatcher dispatcher)
    {
        if (this.map.Value.In(tapped.Pane) is { } page)
        {
            var again = this.display.SelectedIn(tapped.Pane) == tapped.Item.Item && page.Middle != tapped.Item.Item;
            dispatcher.Dispatch(again ? new MapOpened(new MapPage(new OpenedName($"map {this.names.Next()}"), tapped.Pane, tapped.Item.Item, tapped.Item.Item)) : new RowFocused(tapped.Pane, tapped.Item));
        }

        return Task.CompletedTask;
    }

    [EffectMethod]
    public Task On(BackFor back, IDispatcher dispatcher)
    {
        this.Leave(page => page.Name == back.Name, dispatcher);
        return Task.CompletedTask;
    }

    [EffectMethod]
    public Task On(TreeEventsArrived arrived, IDispatcher dispatcher)
    {
        this.Leave(page => !arrived.Tree.Shows(page.Middle), dispatcher);
        return Task.CompletedTask;
    }

    private void Leave(Predicate<MapPage> which, IDispatcher dispatcher) => this.map.Value.Pages.FindAll(which).ForEach(page => dispatcher.Dispatch(new MapLeft(page.Name)));
}

public sealed class MapOffer(INames names, TreeStore tree) : ICommandOffer
{
    private readonly INames names = names;
    private readonly TreeStore tree = tree;

    public string Name => "map";

    public string Text => "Map";

    public Reach Reach => Reach.OneItem;

    public bool IsAvailable(Target target, Tree tree) => target.Items.Count == 0 ? tree.Outline().Any() : target.Items is [var item] && tree.Shows(item);

    /// With nothing selected, the first item of the tree.
    public object For(Target target)
    {
        var middle = target.Items is [var item] ? item : this.tree.Tree.Outline().First().Item.Id;
        return new MapOpened(new MapPage(new OpenedName($"map {this.names.Next()}"), target.Pane, middle, middle));
    }
}

public enum NodeStanding
{
    Plain,
    Selected,
}

public enum NodeKeyboard
{
    Elsewhere,
    TabStop,
    HasIt,
}

/// A point on the map: where an item appears, in percent.
public sealed record MapNode(RowKey Item, string Title, int X, int Y, NodeStanding Standing, NodeKeyboard Keyboard);

/// Worked out from the item in the middle, the relations and what the views of the pane leave in. The first node is the middle; asked after an event.
public sealed class MapDisplay(IState<MapState> map, TreeStore tree, IEnumerable<IViewSource> views) : IOpenThings, ISelectedItem, IShownItems, IFillsPlace
{
    private readonly IState<MapState> map = map;
    private readonly TreeStore tree = tree;
    private readonly IReadOnlyList<IViewSource> views = [.. views];

    public IEnumerable<OpenThing> Open => this.map.Value.Pages.Select(page => new OpenThing(page.Name, page.Pane));

    public OpenedName? NameIn(PaneId pane) => this.map.Value.In(pane)?.Name;

    /// The selected one, or the middle once that is gone: worked out, so nobody has to move the selection.
    public ItemId? SelectedIn(PaneId pane) => this.map.Value.In(pane) is not { } page ? null : this.ItemsOf(page).Contains(page.Selected) ? page.Selected : page.Middle;

    public IReadOnlyList<MapNode> Nodes(PaneId pane, PaneStanding standsHere)
    {
        if (this.map.Value.In(pane) is not { } page)
        {
            return [];
        }

        var (items, selected) = (this.ItemsOf(page), this.SelectedIn(pane));
        var has = standsHere is PaneStanding.Active && this.map.Value.OnNodes.Contains(pane);
        return
        [
            .. items.Index().Select(node =>
            {
                var (index, item) = node;
                var angle = 2 * Math.PI * (index - 1) / Math.Max(1, items.Count - 1);
                var (x, y) = index == 0 ? (50, 50) : ((int)(50 + (35 * Math.Sin(angle))), (int)(50 - (35 * Math.Cos(angle))));
                var isSelected = item == selected;
                return new MapNode(RowKey.Of(item), this.tree.Tree.Find(item)!.Title, x, y, isSelected ? NodeStanding.Selected : NodeStanding.Plain, !isSelected ? NodeKeyboard.Elsewhere : has ? NodeKeyboard.HasIt : NodeKeyboard.TabStop);
            }),
        ];
    }

    public RowKey? NextTo(PaneId pane, RowKey item, string key)
    {
        var nodes = this.Nodes(pane, PaneStanding.Waiting);
        int? step = key switch { "ArrowRight" or "ArrowDown" => 1, "ArrowLeft" or "ArrowUp" => -1, _ => null };
        return step is { } by && nodes.Index().FirstOrDefault(node => node.Item.Item == item) is { Item: not null, Index: var at } ? nodes[(at + by + nodes.Count) % nodes.Count].Item : null;
    }

    ItemId? ISelectedItem.In(PaneId pane) => this.SelectedIn(pane);

    IReadOnlyList<ItemId>? IShownItems.In(PaneId pane) => this.map.Value.In(pane) is { } page ? this.ItemsOf(page) : null;

    string IFillsPlace.Place => PlaceNames.PaneInstead;

    bool IFillsPlace.In(PaneId pane) => this.map.Value.In(pane) is not null;

    /// The middle stays whatever a filter says: without it there is no map.
    private IReadOnlyList<ItemId> ItemsOf(MapPage page)
    {
        var now = this.tree.Tree;
        var linked = Relations.Of(page.Middle).Where(now.Shows).ToList();
        var asked = this.views.Select(source => source.For(page.Pane)).OfType<View>().ToList();
        if (asked.Count > 0)
        {
            var left = asked.Aggregate(ViewRows.WholeTree(now), (rows, view) => view.Of(rows, now)).Rows.Select(row => row.Item).ToHashSet();
            linked.RemoveAll(item => !left.Contains(item));
        }

        return [page.Middle, .. linked];
    }
}
