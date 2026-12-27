using System.Collections.Immutable;
using Contributions.App.Core.Writing;
using Contributions.App.General;
using Fluxor;

namespace Contributions.App.Parts.Panes;

/// Per pane the pile of its pages: the last one shows, the first one is always there.
public sealed record PanesState(PaneId Active, ImmutableDictionary<PaneId, ImmutableList<Page>> Piles);

public sealed class PanesFeature : Feature<PanesState>
{
    public static readonly PanesState AtTheStart = new(PaneId.Left, Enum.GetValues<PaneId>().ToImmutableDictionary(pane => pane, pane => ImmutableList.Create(Page.AtTheBottom(pane))));

    public override string GetName() => "panes";

    protected override PanesState GetInitialState() => AtTheStart;
}

public static class PanesReducers
{
    [ReducerMethod]
    public static PanesState On(PanesState state, IActivatesPane happened) => happened.Pane is { } pane && pane != state.Active ? state with { Active = pane } : state;

    [ReducerMethod]
    public static PanesState On(PanesState state, KeyboardWentElsewhere went) => went.Pane is { } pane && pane != state.Active ? state with { Active = pane } : state;

    [ReducerMethod]
    public static PanesState On(PanesState state, PileChanged changed) => state with { Piles = state.Piles.SetItem(changed.Pane, changed.Now) };
}

/// Alone changes the piles. Its own are ahead of the state while events wait, so of two changes in a row the second one knows the first.
public sealed class PanesEffects(LineKeeper keeper, TreeStore tree, INames names)
{
    private readonly LineKeeper keeper = keeper;
    private readonly TreeStore tree = tree;
    private readonly INames names = names;
    private ImmutableDictionary<PaneId, ImmutableList<Page>> piles = PanesFeature.AtTheStart.Piles;

    /// Whoever opens a page leaves the one they were writing on.
    [EffectMethod]
    public Task On(PageWanted wanted, IDispatcher dispatcher)
    {
        this.keeper.End();
        this.Change(wanted.Pane, this.piles[wanted.Pane].Add(new Page(new OpenedName($"{wanted.Shows} {this.names.Next()}"), wanted.Shows, wanted.About)), dispatcher);
        return Task.CompletedTask;
    }

    [EffectMethod]
    public Task On(BackFor back, IDispatcher dispatcher)
    {
        foreach (var (pane, pile) in this.piles.Where(one => one.Value.Skip(1).Any(page => page.Name == back.Name)))
        {
            this.keeper.End();
            this.Change(pane, pile.RemoveAll(page => page.Name == back.Name), dispatcher);
        }

        return Task.CompletedTask;
    }

    [EffectMethod(typeof(TreeEventsArrived))]
    public Task OnTree(IDispatcher dispatcher) => this.LeaveWhatIsGone(dispatcher);

    [EffectMethod(typeof(LinesChanged))]
    public Task OnLines(IDispatcher dispatcher) => this.LeaveWhatIsGone(dispatcher);

    /// A page whose item is gone goes from wherever it lies in the pile, but not while its title is written: it would vanish under the writer.
    private Task LeaveWhatIsGone(IDispatcher dispatcher)
    {
        foreach (var (pane, pile) in this.piles)
        {
            this.Change(pane, pile.RemoveAll(page => page.About is { } item && !this.tree.Tree.Shows(item) && this.keeper.Written?.By != Opener.OfTheTitle(page)), dispatcher);
        }

        return Task.CompletedTask;
    }

    private void Change(PaneId pane, ImmutableList<Page> now, IDispatcher dispatcher)
    {
        var before = this.piles[pane];
        if (now != before)
        {
            this.piles = this.piles.SetItem(pane, now);
            dispatcher.Dispatch(new PileChanged(pane, before, now));
        }
    }
}

/// What each pane is told, and what it shows. Asked after an event, when all states have taken it.
public sealed class PanesDisplay(IState<PanesState> panes, IEnumerable<ILiesOver> over, IState<LinesState> lines, IDispatcher dispatcher) : IPages, IOpenThings
{
    private readonly IState<PanesState> panes = panes;
    private readonly ILiesOver? over = over.SingleOrDefault();
    private readonly IState<LinesState> lines = lines;
    private readonly IDispatcher dispatcher = dispatcher;

    public IEnumerable<OpenThing> Open => this.panes.Value.Piles.SelectMany(pile => pile.Value.Skip(1).Select(page => new OpenThing(page.Name, pile.Key)));

    public Page Top(PaneId pane) => this.panes.Value.Piles[pane][^1];

    public bool Has(OpenedName name) => this.panes.Value.Piles.Values.Any(pile => pile.Exists(page => page.Name == name));

    public string BodyOf(PaneId pane) => this.Top(pane).Shows;

    /// While something lies over the page or somebody writes, no pane has the keyboard.
    public PaneStanding Of(PaneId pane) => pane == this.panes.Value.Active && this.over?.Lies != true && this.lines.Value.Written is null ? PaneStanding.Active : PaneStanding.Waiting;

    public void KeyboardIsLost() => this.dispatcher.Dispatch(new KeyboardLost(this.panes.Value.Active));
}
