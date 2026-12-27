using Contributions.App.Features.Search;
using Contributions.App.General;

namespace Contributions.Shell.Features.Search;

public sealed class SearchEntry : IEntry
{
    public string Name => "search";

    public void Register(Registry registry) => registry
        .Hears(typeof(SearchFeature), typeof(SearchReducers), typeof(SearchEffects))
        .Brings<IOpenThings, OpenSearches>()
        .Shows<SearchViews>()
        .Decorates<SearchHits>()
        .Fills(PlaceNames.PaneTop, typeof(SearchField));
}
