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

/// What Back closes next is the last one.
public sealed record HistoryState(ImmutableList<OpenThing> Entries, Notice Notice)
{
    public static ImmutableList<OpenThing> Following(ImmutableList<OpenThing> entries, IReadOnlyList<OpenThing> open) => [.. entries.Where(open.Contains), .. open.Where(one => !entries.Contains(one))];
}

/// It noticed that something was opened or closed.
public sealed record HistoryFollowed(ImmutableList<OpenThing> Entries) : IEvent;

public sealed class HistoryFeature : Feature<HistoryState>
{
    public override string GetName() => "history";

    protected override HistoryState GetInitialState() => new([], Notice.None);
}

public static class HistoryReducers
{
    [ReducerMethod]
    public static HistoryState On(HistoryState state, HistoryFollowed followed) => new(followed.Entries, followed.Entries.Count > state.Entries.Count ? Notice.None : state.Notice);

    [ReducerMethod(typeof(StartReached))]
    public static HistoryState OnStart(HistoryState state) => state with { Notice = Notice.AtTheStart };
}

/// Compares, after every event, what is open with what was: new things go on top, those that are gone leave from wherever they are. As Decorations does with looks.
public sealed class HistoryEffects(IState<HistoryState> history, IEnumerable<IOpenThings> sources)
{
    private readonly IState<HistoryState> history = history;
    private readonly IReadOnlyList<IOpenThings> sources = [.. sources];

    [EffectMethod(typeof(BackAsked))]
    public Task OnBack(IDispatcher dispatcher)
    {
        dispatcher.Dispatch(this.history.Value.Entries is [.., var last] ? new BackFor(last.Name, last.Pane) : new StartReached());
        return Task.CompletedTask;
    }

    [EffectMethod(typeof(IEvent))]
    public Task OnEvent(IDispatcher dispatcher)
    {
        var entries = this.history.Value.Entries;
        var open = this.sources.SelectMany(source => source.Open).ToList();
        if (open.Count != entries.Count || !open.All(entries.Contains))
        {
            dispatcher.Dispatch(new HistoryFollowed(HistoryState.Following(entries, open)));
        }

        return Task.CompletedTask;
    }
}
