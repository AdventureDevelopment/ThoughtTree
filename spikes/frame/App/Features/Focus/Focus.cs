using System.Collections.Immutable;
using Contributions.App.General;
using Contributions.Domain;
using Fluxor;

namespace Contributions.App.Features.Focus;

public sealed record FocusOpened(PaneId Pane, ItemId Item) : IEvent;

public sealed record FocusLeft(PaneId Pane) : IEvent;

public sealed record FocusState(ImmutableDictionary<PaneId, ItemId> Items);

public sealed class FocusFeature : Feature<FocusState>
{
    public override string GetName() => "focus";

    protected override FocusState GetInitialState() => new(ImmutableDictionary<PaneId, ItemId>.Empty);
}

public static class FocusReducers
{
    [ReducerMethod]
    public static FocusState On(FocusState state, FocusOpened opened) => new(state.Items.SetItem(opened.Pane, opened.Item));

    [ReducerMethod]
    public static FocusState On(FocusState state, FocusLeft left) => new(state.Items.Remove(left.Pane));

    [ReducerMethod]
    public static FocusState On(FocusState state, TreeEventsArrived arrived) =>
        state.Items.Values.All(arrived.Tree.Shows) ? state : new(state.Items.Where(focused => arrived.Tree.Shows(focused.Value)).ToImmutableDictionary());
}

public sealed class FocusOffer : ICommandOffer
{
    public string Name => "focus";

    public string Text => "Focus";

    public Reach Reach => Reach.OneItem;

    public bool IsAvailable(Target target, Tree tree) => target.Items is [var item] && tree.Shows(item);

    public object For(Target target) => new FocusOpened(target.Pane, target.Items[0]);
}

public sealed record BranchView(ItemId Root) : View
{
    public override ViewRows Of(ViewRows rows, Tree tree)
    {
        var branch = rows.Rows.SkipWhile(row => row.Item != this.Root).ToList();
        var inside = branch.Skip(1).TakeWhile(row => row.Depth > branch[0].Depth).Select(row => row with { Depth = row.Depth - branch[0].Depth - 1 });
        return rows with { Rows = [.. inside], Home = this.Root };
    }
}

public sealed class FocusViews(IState<FocusState> focus) : IViewSource
{
    private readonly IState<FocusState> focus = focus;

    public View? For(PaneId pane) => this.focus.Value.Items.TryGetValue(pane, out var item) ? new BranchView(item) : null;
}

/// The heading above the branch; asked after an event, when all states have taken it.
public sealed class FocusDisplay(IState<FocusState> focus, TreeStore tree)
{
    private readonly IState<FocusState> focus = focus;
    private readonly TreeStore tree = tree;

    public string? Heading(PaneId pane) => this.focus.Value.Items.TryGetValue(pane, out var item) ? this.tree.Tree.Find(item)?.Title : null;
}
