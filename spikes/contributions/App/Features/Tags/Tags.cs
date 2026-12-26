using System.Collections.Immutable;
using Contributions.App.General;
using Contributions.Domain;
using Fluxor;

namespace Contributions.App.Features.Tags;

/// One tag only: asking for a name is not what the spike is about.
public sealed record TagItems(IReadOnlyList<ItemId> Items) : ITreeCommand
{
    public const string Tag = "later";

    public IReadOnlyList<TreeEvent> Decide(Tree tree, ActionId action)
    {
        var items = this.Items.Select(tree.Find).OfType<Item>().ToList();
        return items.All(item => item.Tags.Contains(Tag))
            ? [.. items.Select(item => new Untagged(action, item.Id, Tag))]
            : [.. items.Where(item => !item.Tags.Contains(Tag)).Select(item => new Tagged(action, item.Id, Tag))];
    }
}

public sealed class TagOffer : ICommandOffer
{
    public string Name => "tag";

    public string Text => $"Tag “{TagItems.Tag}”";

    public bool IsAvailable(Target target, Tree tree) => target.Items.Any(tree.Shows);

    public object For(Target target) => new TagItems(target.Items);
}

public sealed class TagChips(IState<TagFilterState> filter) : IDecorator
{
    public static readonly DecoratorId Id = new("tags");

    private readonly IState<TagFilterState> filter = filter;

    public IEnumerable<Decoration> For(PaneId pane, Item item)
    {
        var context = this.filter.Value.Tags.TryGetValue(pane, out var filtered) && !item.Tags.Contains(filtered);
        return [.. item.Tags.Select(tag => new Mark(Id, Spot.AfterTitle, Look.Chip, tag, $"Tag {tag}: show all with it")), .. context ? new[] { new WholeRow(RowLook.Faded) } : []];
    }
}

public sealed class TagLooks
{
    [EffectMethod]
    public Task On(DecorationTapped tapped, IDispatcher dispatcher)
    {
        if (tapped.By == TagChips.Id)
        {
            dispatcher.Dispatch(new LooksChanged(tapped.Pane, null));
        }

        return Task.CompletedTask;
    }
}

public sealed record TagFilterState(ImmutableDictionary<PaneId, string> Tags);

public sealed class TagFilterFeature : Feature<TagFilterState>
{
    public override string GetName() => "tag-filter";

    protected override TagFilterState GetInitialState() => new(ImmutableDictionary<PaneId, string>.Empty);
}

public static class TagReducers
{
    [ReducerMethod]
    public static TagFilterState On(TagFilterState state, DecorationTapped tapped) => tapped.By != TagChips.Id ? state
        : state.Tags.GetValueOrDefault(tapped.Pane) == tapped.Text ? new(state.Tags.Remove(tapped.Pane))
        : new(state.Tags.SetItem(tapped.Pane, tapped.Text));
}

/// A tap on a chip filters like search, a second one ends it (D-14).
public sealed record TaggedView(string Tag) : View
{
    public override ViewRows Of(ViewRows rows, Tree tree) => rows.OnlyWithAncestors(item => tree.Find(item)!.Tags.Contains(this.Tag));
}

public sealed class TagViews(IState<TagFilterState> filter) : IViewSource
{
    private readonly IState<TagFilterState> filter = filter;

    public View? For(PaneId pane) => this.filter.Value.Tags.TryGetValue(pane, out var tag) ? new TaggedView(tag) : null;
}

public sealed class TagsEntry : IEntry
{
    public string Name => "tags";

    public void Register(Registry registry) => registry
        .Hears(typeof(TagFilterFeature), typeof(TagReducers), typeof(TagLooks))
        .Offers<TagOffer>()
        .Shows<TagViews>()
        .Decorates<TagChips>();
}
