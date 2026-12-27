using System.Collections.Immutable;
using Contributions.App.General;
using Fluxor;

namespace Contributions.App.Parts.History;

/// The command Back.
public sealed record BackAsked : IEvent;

/// There was nothing left to go back to (D-131).
public sealed record StartReached : IEvent;

public enum Notice
{
    None,
    AtTheStart,
}

public sealed record Opened(OpenedName Name, PaneId Pane);

/// What Back closes next is the last one.
public sealed record HistoryState(ImmutableList<Opened> Entries, Notice Notice)
{
    public HistoryState Without(OpenedName name) => this with { Entries = this.Entries.RemoveAll(entry => entry.Name == name) };
}

public sealed class HistoryFeature : Feature<HistoryState>
{
    public override string GetName() => "history";

    protected override HistoryState GetInitialState() => new([], Notice.None);
}

public static class HistoryReducers
{
    [ReducerMethod]
    public static HistoryState On(HistoryState state, IOpened opened) =>
        state.Entries.Exists(entry => entry.Name == opened.Name) ? state : new(state.Entries.Add(new Opened(opened.Name, opened.Pane)), Notice.None);

    [ReducerMethod]
    public static HistoryState On(HistoryState state, IClosed closed) => state.Without(closed.Name);

    /// Out at once, whether or not somebody closes it: a name nobody answers to must not block the way back.
    [ReducerMethod]
    public static HistoryState On(HistoryState state, BackFor back) => state.Without(back.Name);

    [ReducerMethod(typeof(StartReached))]
    public static HistoryState OnStart(HistoryState state) => state with { Notice = Notice.AtTheStart };
}

public sealed class HistoryEffects(IState<HistoryState> history)
{
    private readonly IState<HistoryState> history = history;

    [EffectMethod(typeof(BackAsked))]
    public Task On(IDispatcher dispatcher)
    {
        dispatcher.Dispatch(this.history.Value.Entries is [.., var last] ? new BackFor(last.Name, last.Pane) : new StartReached());
        return Task.CompletedTask;
    }
}
