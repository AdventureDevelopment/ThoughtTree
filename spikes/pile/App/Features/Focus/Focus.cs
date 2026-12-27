using System.Collections.Immutable;
using Contributions.App.Core.Writing;
using Contributions.App.General;
using Contributions.Domain;
using Fluxor;

namespace Contributions.App.Features.Focus;

public sealed record FocusOpened(OpenedName Name, PaneId Pane, ItemId Item) : IEvent;

public sealed record FocusLeft(OpenedName Name) : IEvent;

public sealed record HeadingTapped(PaneId Pane) : IActivatesPane
{
    PaneId? IActivatesPane.Pane => this.Pane;
}

/// One Focus can be opened inside another; the last one of a pane shows.
public sealed record FocusState(ImmutableList<FocusOpened> Open)
{
    public FocusOpened? In(PaneId pane) => this.Open.FindLast(one => one.Pane == pane);
}

public sealed class FocusFeature : Feature<FocusState>
{
    public override string GetName() => "focus";

    protected override FocusState GetInitialState() => new([]);
}

public static class FocusReducers
{
    [ReducerMethod]
    public static FocusState On(FocusState state, FocusOpened opened) => new(state.Open.Add(opened));

    [ReducerMethod]
    public static FocusState On(FocusState state, FocusLeft left) => new(state.Open.RemoveAll(one => one.Name == left.Name));
}

public sealed class FocusEffects(IState<FocusState> focus, IState<LinesState> lines, TreeStore tree)
{
    private static readonly LineRules Rules = new(EnterMeans.End, EscapeMeans.Forget, Moving.Fixed, null, BackspaceAtTheTop.DoesNothing);

    private readonly IState<FocusState> focus = focus;
    private readonly IState<LinesState> lines = lines;
    private readonly TreeStore tree = tree;

    /// Whoever opens a Focus leaves the page they were writing on.
    [EffectMethod(typeof(FocusOpened))]
    public Task OnOpened(IDispatcher dispatcher)
    {
        dispatcher.Dispatch(new EndWriting());
        return Task.CompletedTask;
    }

    [EffectMethod]
    public Task On(HeadingTapped tapped, IDispatcher dispatcher)
    {
        if (this.focus.Value.In(tapped.Pane) is { } one && this.tree.Tree.Find(one.Item) is { } item)
        {
            dispatcher.Dispatch(new OpenLine(new OpenedLine(FocusDisplay.OpenerOf(one), Line.Renaming(item, Rules)), Opening.Instead));
        }

        return Task.CompletedTask;
    }

    [EffectMethod]
    public Task On(BackFor back, IDispatcher dispatcher)
    {
        if (this.focus.Value.Open.Exists(one => one.Name == back.Name))
        {
            dispatcher.Dispatch(new EndWriting());
        }

        this.Leave(one => one.Name == back.Name, dispatcher);
        return Task.CompletedTask;
    }

    /// A focused item that is gone is left, but not while its title is written: the page would vanish under the writer.
    [EffectMethod(typeof(TreeEventsArrived))]
    public Task OnTree(IDispatcher dispatcher) => this.LeaveWhatIsGone(dispatcher);

    [EffectMethod(typeof(LinesChanged))]
    public Task OnLines(IDispatcher dispatcher) => this.LeaveWhatIsGone(dispatcher);

    private Task LeaveWhatIsGone(IDispatcher dispatcher)
    {
        this.Leave(one => !this.tree.Tree.Shows(one.Item) && this.lines.Value.Of(FocusDisplay.OpenerOf(one)) is null, dispatcher);
        return Task.CompletedTask;
    }

    private void Leave(Predicate<FocusOpened> which, IDispatcher dispatcher)
    {
        foreach (var one in this.focus.Value.Open.FindAll(which))
        {
            dispatcher.Dispatch(new FocusLeft(one.Name));
        }
    }
}

public sealed class FocusOffer(INames names) : ICommandOffer
{
    private readonly INames names = names;

    public string Name => "focus";

    public string Text => "Focus";

    public Reach Reach => Reach.OneItem;

    public bool IsAvailable(Target target, Tree tree) => target.Items is [var item] && tree.Shows(item);

    public object For(Target target) => new FocusOpened(new OpenedName($"focus {this.names.Next()}"), target.Pane, target.Items[0]);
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

    public View? For(PaneId pane) => this.focus.Value.In(pane) is { } one ? new BranchView(one.Item) : null;
}

public sealed record FocusHead(OpenedName Name, string Title, Opener Opener, bool IsWritten, string Note);

/// The heading above the branch; asked after an event, when all states have taken it.
public sealed class FocusDisplay(IState<FocusState> focus, IState<LinesState> lines, TreeStore tree) : IOpenThings
{
    private readonly IState<FocusState> focus = focus;
    private readonly IState<LinesState> lines = lines;
    private readonly TreeStore tree = tree;

    public IEnumerable<OpenThing> Open => this.focus.Value.Open.Select(one => new OpenThing(one.Name, one.Pane));

    public static Opener OpenerOf(FocusOpened one) => new(one.Name.Value);

    public FocusHead? Heading(PaneId pane) => this.focus.Value.In(pane) is { } one && this.tree.Tree.Find(one.Item) is { } item
        ? new FocusHead(one.Name, item.Title, OpenerOf(one), this.lines.Value.Of(OpenerOf(one)) is not null, item.Note)
        : null;
}
