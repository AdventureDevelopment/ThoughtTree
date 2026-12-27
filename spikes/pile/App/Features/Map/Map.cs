using System.Collections.Immutable;
using Contributions.App.Core;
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

public sealed record NodeTapped(PaneId Pane, RowKey Item);

public sealed record MapPlace(ItemId Selected);

/// Which item is in the middle says the page. OnNodes: the panes whose map gets the keyboard as soon as the pane is active.
public sealed record MapState(PerPage<MapPlace> Places, ImmutableHashSet<PaneId> OnNodes);

public sealed class MapFeature : Feature<MapState>
{
    public override string GetName() => "map";

    protected override MapState GetInitialState() => new(PerPage<MapPlace>.Empty, []);
}

public static class MapReducers
{
    [ReducerMethod]
    public static MapState On(MapState state, PageWanted wanted) => wanted.Shows == MapDisplay.Map ? state with { OnNodes = state.OnNodes.Add(wanted.Pane) } : state;

    /// A new map begins with its middle.
    [ReducerMethod]
    public static MapState On(MapState state, PileChanged changed) => state with { Places = state.Places.After(changed, _ => null) };

    /// Also while rows show: only the panes know which page the user is on.
    [ReducerMethod]
    public static MapState On(MapState state, RowFocused focused) => new(state.Places.With(focused.Pane, new MapPlace(focused.Row.Item)), state.OnNodes.Add(focused.Pane));

    [ReducerMethod]
    public static MapState On(MapState state, KeyboardWentElsewhere went) => state with { OnNodes = went.Pane is { } pane ? state.OnNodes.Remove(pane) : [] };

    [ReducerMethod]
    public static MapState On(MapState state, KeyboardLost lost) => state with { OnNodes = state.OnNodes.Add(lost.Pane) };
}

public sealed class MapEffects(MapDisplay display)
{
    private readonly MapDisplay display = display;

    /// The first tap selects, the second one puts it in the middle (D-168, D-169): a page over this one, so Back finds this one as it was.
    [EffectMethod]
    public Task On(NodeTapped tapped, IDispatcher dispatcher)
    {
        var again = this.display.SelectedIn(tapped.Pane) == tapped.Item.Item && this.display.MiddleIn(tapped.Pane) != tapped.Item.Item;
        dispatcher.Dispatch(again ? new PageWanted(tapped.Pane, MapDisplay.Map, tapped.Item.Item) : new RowFocused(tapped.Pane, tapped.Item));
        return Task.CompletedTask;
    }
}

public sealed class MapOffer(TreeStore tree) : ICommandOffer
{
    private readonly TreeStore tree = tree;

    public string Name => "map";

    public string Text => "Map";

    public Reach Reach => Reach.OneItem;

    public bool IsAvailable(Target target, Tree tree) => target.Items.Count == 0 ? tree.Outline().Any() : target.Items is [var item] && tree.Shows(item);

    /// With nothing selected, the first item of the tree.
    public object For(Target target) => new PageWanted(target.Pane, MapDisplay.Map, target.Items is [var item] ? item : this.tree.Tree.Outline().First().Item.Id);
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
public sealed class MapDisplay(IState<MapState> map, IEnumerable<IPages> pages, TreeStore tree, IEnumerable<IViewSource> views) : ISelectedItem, IShownItems
{
    public const string Map = "map";

    private readonly IPages? pages = pages.SingleOrDefault();
    private readonly IState<MapState> map = map;
    private readonly TreeStore tree = tree;
    private readonly IReadOnlyList<IViewSource> views = [.. views];

    public OpenedName? NameIn(PaneId pane) => this.MiddleIn(pane) is null ? null : this.pages.TopOf(pane).Name;

    public ItemId? MiddleIn(PaneId pane) => this.pages.TopOf(pane) is { Shows: Map, About: { } middle } ? middle : null;

    /// The selected one, or the middle once that is gone: worked out, so nobody has to move the selection.
    public ItemId? SelectedIn(PaneId pane) => this.map.Value.Places.In(pane)?.Selected is { } selected && this.ItemsIn(pane)?.Contains(selected) == true ? selected : this.MiddleIn(pane);

    public IReadOnlyList<MapNode> Nodes(PaneId pane, PaneStanding standsHere)
    {
        if (this.ItemsIn(pane) is not { } items)
        {
            return [];
        }

        var selected = this.SelectedIn(pane);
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

    IReadOnlyList<ItemId>? IShownItems.In(PaneId pane) => this.ItemsIn(pane);

    /// The middle stays whatever a filter says: without it there is no map.
    private IReadOnlyList<ItemId>? ItemsIn(PaneId pane)
    {
        if (this.MiddleIn(pane) is not { } middle)
        {
            return null;
        }

        var now = this.tree.Tree;
        var linked = Relations.Of(middle).Where(now.Shows).ToList();
        var asked = this.views.Select(source => source.For(pane)).OfType<View>().ToList();
        if (asked.Count > 0)
        {
            var left = ViewRows.Of(now, asked).Rows.Select(row => row.Item).ToHashSet();
            linked.RemoveAll(item => !left.Contains(item));
        }

        return [middle, .. linked];
    }
}
