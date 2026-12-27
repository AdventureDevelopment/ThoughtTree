using Contributions.App.Features.MultiSelect;
using Contributions.App.General;

namespace Contributions.Shell.Features.MultiSelect;

public sealed class MultiSelectEntry : IEntry
{
    public string Name => "multi-select";

    public void Register(Registry registry) => registry
        .Hears(typeof(MultiSelectFeature), typeof(MultiSelectReducers), typeof(MultiSelectEffects))
        .Brings<TickingDisplay>()
        .Offers<SelectOffer>()
        .Decorates<TickCircle>()
        .Brings<IPickedItems, TickedItems>()
        .Brings<ISorting, SortingIsOn>()
        .Brings<IFillsPlace, TickingFillsBar>()
        .Fills(PlaceNames.BarInstead, typeof(TickingBar));
}
