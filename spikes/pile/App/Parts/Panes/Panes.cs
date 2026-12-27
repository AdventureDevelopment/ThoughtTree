using Contributions.App.Core.Writing;
using Contributions.App.General;
using Fluxor;

namespace Contributions.App.Parts.Panes;

public sealed record PanesState(PaneId Active);

public sealed class PanesFeature : Feature<PanesState>
{
    public override string GetName() => "panes";

    protected override PanesState GetInitialState() => new(PaneId.Left);
}

public static class PanesReducers
{
    [ReducerMethod]
    public static PanesState On(PanesState state, IActivatesPane happened) => happened.Pane is { } pane && pane != state.Active ? new(pane) : state;

    [ReducerMethod]
    public static PanesState On(PanesState state, KeyboardWentElsewhere went) => went.Pane is { } pane && pane != state.Active ? new(pane) : state;
}

/// What each pane is told. Asked after an event, when all states have taken it.
public sealed class PanesDisplay(IState<PanesState> panes, IEnumerable<ILiesOver> over, IState<LinesState> lines, IEnumerable<IFillsPlace> fillers, IDispatcher dispatcher)
{
    private readonly IState<PanesState> panes = panes;
    private readonly ILiesOver? over = over.SingleOrDefault();
    private readonly IState<LinesState> lines = lines;
    private readonly IReadOnlyList<IFillsPlace> fillers = [.. fillers];
    private readonly IDispatcher dispatcher = dispatcher;

    public string BodyOf(PaneId pane) => this.fillers.IsFilled(PlaceNames.PaneInstead, pane) ? PlaceNames.PaneInstead : PlaceNames.PaneBody;

    /// While something lies over the page or somebody writes, no pane has the keyboard.
    public PaneStanding Of(PaneId pane) => pane == this.panes.Value.Active && this.over?.Lies != true && this.lines.Value.Written is null ? PaneStanding.Active : PaneStanding.Waiting;

    public void KeyboardIsLost() => this.dispatcher.Dispatch(new KeyboardLost(this.panes.Value.Active));
}
