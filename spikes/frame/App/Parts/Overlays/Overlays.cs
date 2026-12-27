using System.Collections.Immutable;
using Contributions.App.General;
using Fluxor;

namespace Contributions.App.Parts.Overlays;

public sealed record Overlay(string Name, string Contents, PaneId Pane);

/// What is open over the page, the last one on top.
public sealed record OverlaysState(ImmutableList<Overlay> Open);

public sealed class OverlaysFeature : Feature<OverlaysState>
{
    public override string GetName() => "overlays";

    protected override OverlaysState GetInitialState() => new([]);
}

public static class OverlaysReducers
{
    [ReducerMethod]
    public static OverlaysState On(OverlaysState state, IOpensOverlay wanted) =>
        new(state.Open.RemoveAll(one => one.Name == wanted.Name.Value).Add(new Overlay(wanted.Name.Value, wanted.Contents, wanted.Pane)));

    [ReducerMethod]
    public static OverlaysState On(OverlaysState state, OverlayClosed closed) => new(state.Open.RemoveAll(one => one.Name == closed.Name.Value));
}

public sealed class OverlaysEffects(IState<OverlaysState> overlays)
{
    private readonly IState<OverlaysState> overlays = overlays;

    [EffectMethod]
    public Task On(BackFor back, IDispatcher dispatcher)
    {
        if (this.overlays.Value.Open.Exists(one => one.Name == back.Name.Value))
        {
            dispatcher.Dispatch(new OverlayClosed(back.Name));
        }

        return Task.CompletedTask;
    }
}

public sealed class OverlaysHoldKeyboard(IState<OverlaysState> overlays) : IHoldsKeyboard
{
    private readonly IState<OverlaysState> overlays = overlays;

    public bool HoldsIt => !this.overlays.Value.Open.IsEmpty;
}
