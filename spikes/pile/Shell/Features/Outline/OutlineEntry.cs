using Contributions.App.Features.Outline;
using Contributions.App.General;
using Contributions.Shell.Adapters;

namespace Contributions.Shell.Features.Outline;

public sealed class OutlineEntry : IEntry
{
    public string Name => "outline";

    public void Register(Registry registry) => registry
        .Hears(typeof(OutlineFeature), typeof(OutlineReducers), typeof(OutlineEffects), typeof(ShownRowsEffects))
        .Brings<OutlineDisplay>()
        .Brings<IShownItems, OutlineDisplay>()
        .Brings<FingerDisplay>()
        .Brings<ListScroll>()
        .Brings<ListDragging>()
        .Brings<ISelectedItem, SelectedItem>()
        .Offers<AddHereOffer>()
        .Fills(PlaceNames.Page(Page.Rows), typeof(OutlinePart));
}
