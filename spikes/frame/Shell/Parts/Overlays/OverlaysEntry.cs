using Contributions.App.General;
using Contributions.App.Parts.Overlays;

namespace Contributions.Shell.Parts.Overlays;

public sealed class OverlaysEntry : IEntry
{
    public string Name => "overlays";

    public void Register(Registry registry) => registry
        .Hears(typeof(OverlaysFeature), typeof(OverlaysReducers), typeof(OverlaysEffects))
        .Brings<IHoldsKeyboard, OverlaysHoldKeyboard>()
        .Fills(PlaceNames.PageOver, typeof(OverlaysPart));
}
