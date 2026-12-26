using System.Collections.Immutable;
using Contributions.App.General;
using Contributions.Domain;
using Fluxor;

namespace Contributions.App.Features.Search;

public sealed record SearchTyped(PaneId Pane, string Words) : IEvent;

public sealed record SearchState(ImmutableDictionary<PaneId, string> Words)
{
    public string In(PaneId pane) => this.Words.GetValueOrDefault(pane, "");
}

public sealed class SearchFeature : Feature<SearchState>
{
    public override string GetName() => "search";

    protected override SearchState GetInitialState() => new(ImmutableDictionary<PaneId, string>.Empty);
}

public static class SearchReducers
{
    [ReducerMethod]
    public static SearchState On(SearchState state, SearchTyped typed) => new(state.Words.SetItem(typed.Pane, typed.Words));
}

/// The matches with their ancestors (D-12), read from the last row up.
public sealed record MatchesView(string Words) : View
{
    public override ViewRows Of(ViewRows rows, Tree tree)
    {
        var kept = new List<ViewRow>();
        var childDepth = 0;
        foreach (var row in rows.Rows.Reverse())
        {
            if (row.Depth < childDepth || Matches.Find(tree.Find(row.Item)!.Title, this.Words) >= 0)
            {
                kept.Add(row);
                childDepth = row.Depth;
            }
        }

        kept.Reverse();
        return rows with { Rows = kept, Folding = Folding.AllOpen };
    }
}

public static class Matches
{
    public static int Find(string title, string words) => title.IndexOf(words, StringComparison.OrdinalIgnoreCase);
}

public sealed class SearchViews(IState<SearchState> search) : IViewSource
{
    private readonly IState<SearchState> search = search;

    public View? For(PaneId pane) => this.search.Value.In(pane) is { Length: > 0 } words ? new MatchesView(words) : null;
}

public sealed class SearchHits(IState<SearchState> search) : IDecorator
{
    private readonly IState<SearchState> search = search;

    public IEnumerable<Decoration> For(PaneId pane, Item item) =>
        this.search.Value.In(pane) is { Length: > 0 } words && Matches.Find(item.Title, words) is >= 0 and var start ? [new Highlight(start, words.Length)] : [];
}

public sealed class SearchLooks
{
    [EffectMethod]
    public Task On(SearchTyped typed, IDispatcher dispatcher)
    {
        dispatcher.Dispatch(new LooksChanged(typed.Pane, null));
        return Task.CompletedTask;
    }
}
