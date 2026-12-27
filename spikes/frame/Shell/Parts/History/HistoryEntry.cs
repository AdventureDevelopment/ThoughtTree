using Contributions.App.General;
using Contributions.App.Parts.History;
using Contributions.Shell.Adapters;

namespace Contributions.Shell.Parts.History;

public sealed class HistoryEntry : IEntry
{
    public string Name => "history";

    public void Register(Registry registry) => registry
        .Hears(typeof(HistoryFeature), typeof(HistoryReducers), typeof(HistoryEffects))
        .Brings<BrowserHistory>()
        .Fills(PlaceNames.PageTop, typeof(BackPart));
}
