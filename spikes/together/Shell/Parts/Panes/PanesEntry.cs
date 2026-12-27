using Contributions.App.General;
using Contributions.App.Parts.Panes;
using Contributions.Shell.Adapters;

namespace Contributions.Shell.Parts.Panes;

public sealed class PanesEntry : IEntry
{
    public string Name => "panes";

    public void Register(Registry registry) => registry
        .Hears(typeof(PanesFeature), typeof(PanesReducers))
        .Brings<PanesDisplay>()
        .Brings<BrowserKeyboard>()
        .Fills(PlaceNames.PageBody, typeof(PanesPart));
}
