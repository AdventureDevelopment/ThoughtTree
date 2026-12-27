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
    public static PanesState On(PanesState state, IActivatesPane happened) => state.Active == happened.Pane ? state : new(happened.Pane);

    [ReducerMethod]
    public static PanesState On(PanesState state, KeyboardWentElsewhere went) => went.Pane is { } pane && pane != state.Active ? new(pane) : state;
}

/// What each pane is told. Asked after an event, when all states have taken it.
public sealed class PanesDisplay(IState<PanesState> panes, IEnumerable<IHoldsKeyboard> holders, IDispatcher dispatcher)
{
    private readonly IState<PanesState> panes = panes;
    private readonly IReadOnlyList<IHoldsKeyboard> holders = [.. holders];
    private readonly IDispatcher dispatcher = dispatcher;

    /// While something else holds the keyboard, no pane is active.
    public PaneStanding Of(PaneId pane) => pane == this.panes.Value.Active && !this.holders.Any(holder => holder.HoldsIt) ? PaneStanding.Active : PaneStanding.Waiting;

    public void KeyboardIsLost() => this.dispatcher.Dispatch(new KeyboardLost(this.panes.Value.Active));
}
