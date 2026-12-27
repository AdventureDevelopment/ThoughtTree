using System.Collections.Immutable;
using Contributions.App.Core.Writing;
using Contributions.App.General;
using Fluxor;

namespace Contributions.App.Parts.Overlays;

public sealed record Overlay(string Name, string Contents, PaneId Pane);

/// What the user opened over the page, the last one on top, and what came by itself and has not been closed yet.
public sealed record OverlaysState(ImmutableList<Overlay> Opened, ImmutableList<Overlay> Arrived);

public sealed class OverlaysFeature : Feature<OverlaysState>
{
    public override string GetName() => "overlays";

    protected override OverlaysState GetInitialState() => new([], []);
}

public static class OverlaysReducers
{
    [ReducerMethod]
    public static OverlaysState On(OverlaysState state, IOpensOverlay wanted)
    {
        var overlay = new Overlay(wanted.Name.Value, wanted.Contents, wanted.Pane);
        var others = Without(state, overlay.Name);
        return wanted.By is WantedBy.User ? others with { Opened = others.Opened.Add(overlay) } : others with { Arrived = others.Arrived.Add(overlay) };
    }

    [ReducerMethod]
    public static OverlaysState On(OverlaysState state, OverlayClosed closed) => Without(state, closed.Name.Value);

    private static OverlaysState Without(OverlaysState state, string name) => new(state.Opened.RemoveAll(one => one.Name == name), state.Arrived.RemoveAll(one => one.Name == name));
}

/// What shows is worked out: a sheet that came by itself only while nobody writes, so nobody has to start or end the waiting.
public sealed class OverlaysDisplay(IState<OverlaysState> overlays, IState<LinesState> lines) : ILiesOver, IOpenThings
{
    private readonly IState<OverlaysState> overlays = overlays;
    private readonly IState<LinesState> lines = lines;

    public IReadOnlyList<Overlay> Shown => this.lines.Value.Written is not null ? this.overlays.Value.Opened : [.. this.overlays.Value.Opened, .. this.overlays.Value.Arrived.Take(1)];

    public bool Lies => this.Shown.Count > 0;

    public IEnumerable<OpenThing> Open => this.Shown.Select(one => new OpenThing(new OpenedName(one.Name), one.Pane));
}

public sealed class OverlaysEffects(OverlaysDisplay display)
{
    private readonly OverlaysDisplay display = display;

    [EffectMethod]
    public Task On(BackFor back, IDispatcher dispatcher)
    {
        if (this.display.Shown.Any(one => one.Name == back.Name.Value))
        {
            dispatcher.Dispatch(new OverlayClosed(back.Name));
        }

        return Task.CompletedTask;
    }
}
