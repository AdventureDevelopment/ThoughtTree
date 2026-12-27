using Contributions.App.Features.Focus;
using Contributions.App.General;

namespace Contributions.Shell.Features.Focus;

public sealed class FocusEntry : IEntry
{
    public string Name => "focus";

    public void Register(Registry registry) => registry
        .Hears(typeof(FocusFeature), typeof(FocusReducers), typeof(FocusEffects))
        .Brings<FocusDisplay>()
        .Brings<IOpenThings, FocusDisplay>()
        .Offers<FocusOffer>()
        .Shows<FocusViews>()
        .Fills(PlaceNames.PaneTop, typeof(FocusHeading));
}
