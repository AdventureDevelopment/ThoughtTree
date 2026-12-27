using System.Collections.Immutable;
using Contributions.App.General;
using Contributions.Domain;
using Fluxor;

namespace Contributions.App.Features.Star;

/// On this device only, so that one decoration comes from a feature's own state.
public sealed record StarState(ImmutableHashSet<ItemId> Items);

public sealed record StarToggled(IReadOnlyList<ItemId> Items) : IEvent;

public sealed class StarFeature : Feature<StarState>
{
    public override string GetName() => "star";

    protected override StarState GetInitialState() => new([]);
}

public static class StarReducers
{
    [ReducerMethod]
    public static StarState On(StarState state, StarToggled toggled) => new(toggled.Items.All(state.Items.Contains) ? state.Items.Except(toggled.Items) : state.Items.Union(toggled.Items));

    [ReducerMethod]
    public static StarState On(StarState state, DecorationTapped tapped) => tapped.By == Stars.Id ? new(state.Items.Remove(tapped.Row.Item)) : state;
}

public sealed class StarOffer : ICommandOffer
{
    public string Name => "star";

    public string Text => "Star";

    public bool IsAvailable(Target target, Tree tree) => target.Items.Any(tree.Shows);

    public object For(Target target) => new StarToggled(target.Items);
}

public sealed class Stars(IState<StarState> stars) : IDecorator
{
    public static readonly DecoratorId Id = new("star");

    private readonly IState<StarState> stars = stars;

    public IEnumerable<Decoration> For(PaneId pane, Item item) =>
        this.stars.Value.Items.Contains(item.Id) ? [new Mark(Id, Spot.BeforeTitle, Look.Star, "", $"Take the star off {item.Title}")] : [];
}

/// The star shows in every pane, and "new for these items" names one, so it is said once for each.
public sealed class StarLooks
{
    [EffectMethod]
    public Task On(StarToggled toggled, IDispatcher dispatcher) => Say([.. toggled.Items.Select(RowKey.Of)], dispatcher);

    [EffectMethod]
    public Task On(DecorationTapped tapped, IDispatcher dispatcher) => tapped.By == Stars.Id ? Say([tapped.Row], dispatcher) : Task.CompletedTask;

    private static Task Say(IReadOnlyCollection<RowKey> rows, IDispatcher dispatcher)
    {
        foreach (var pane in Enum.GetValues<PaneId>())
        {
            dispatcher.Dispatch(new LooksChanged(pane, rows));
        }

        return Task.CompletedTask;
    }
}

public sealed class StarEntry : IEntry
{
    public string Name => "star";

    public void Register(Registry registry) => registry
        .Hears(typeof(StarFeature), typeof(StarReducers), typeof(StarLooks))
        .Offers<StarOffer>()
        .Decorates<Stars>();
}
