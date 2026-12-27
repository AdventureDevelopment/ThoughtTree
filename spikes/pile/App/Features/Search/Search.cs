using System.Collections.Immutable;
using Contributions.App.General;
using Contributions.Domain;
using Fluxor;

namespace Contributions.App.Features.Search;

public sealed record SearchTyped(PaneId Pane, string Words) : IEvent;

public sealed record SearchCleared(PaneId Pane) : IEvent;

public static class SearchInput
{
    public static IEvent Of(PaneId pane, string words) => words.Length == 0 ? new SearchCleared(pane) : new SearchTyped(pane, words);
}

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

    [ReducerMethod]
    public static SearchState On(SearchState state, SearchCleared cleared) => new(state.Words.Remove(cleared.Pane));
}

public sealed class OpenSearches(IState<SearchState> search) : IOpenThings
{
    private readonly IState<SearchState> search = search;

    public IEnumerable<OpenThing> Open => this.search.Value.Words.Keys.Select(pane => new OpenThing(NameIn(pane), pane));

    public static OpenedName NameIn(PaneId pane) => new($"search {pane}");
}

public sealed class SearchEffects(IState<SearchState> search)
{
    private readonly IState<SearchState> search = search;

    [EffectMethod]
    public Task On(BackFor back, IDispatcher dispatcher)
    {
        foreach (var pane in this.search.Value.Words.Keys.Where(pane => OpenSearches.NameIn(pane) == back.Name))
        {
            dispatcher.Dispatch(new SearchCleared(pane));
        }

        return Task.CompletedTask;
    }
}

/// The matches with their ancestors (D-12).
public sealed record MatchesView(string Words) : View
{
    public override ViewRows Of(ViewRows rows, Tree tree) => rows.Filtered($"search {this.Words}", item => Matches.Find(tree.Find(item)!.Title, this.Words) >= 0);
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

/// A match shows the word that was found; what stands above it is faded, being there only for context (D-103).
public sealed class SearchHits(IState<SearchState> search) : IDecorator
{
    private readonly IState<SearchState> search = search;

    public Looks? In(PaneId pane) => this.search.Value.In(pane) is { Length: > 0 } words ? new Hits(words) : null;

    private sealed record Hits(string Words) : Looks
    {
        public override IEnumerable<Decoration> Of(Item item) =>
            Matches.Find(item.Title, this.Words) is >= 0 and var start ? [new Highlight(start, this.Words.Length)] : [new WholeRow(RowLook.Faded)];
    }
}
