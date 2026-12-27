using Contributions.App.Features.Outline;
using Contributions.App.General;

namespace Contributions.Shell.Features.Outline;

public sealed class OutlineEntry : IEntry
{
    public string Name => "outline";

    public void Register(Registry registry) => registry
        .Hears(typeof(OutlineFeature), typeof(OutlineReducers), typeof(OutlineEffects), typeof(ShownRowsEffects))
        .Brings<OutlineDisplay>()
        .Offers<AddHereOffer>()
        .Fills(PlaceNames.PaneBody, typeof(OutlinePart));
}
