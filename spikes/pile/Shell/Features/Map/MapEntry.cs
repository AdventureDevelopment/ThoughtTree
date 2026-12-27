using Contributions.App.Features.Map;
using Contributions.App.General;

namespace Contributions.Shell.Features.Map;

public sealed class MapEntry : IEntry
{
    public string Name => "map";

    public void Register(Registry registry) => registry
        .Hears(typeof(MapFeature), typeof(MapReducers), typeof(MapEffects))
        .Brings<MapDisplay>()
        .Brings<ISelectedItem, MapDisplay>()
        .Brings<IShownItems, MapDisplay>()
        .Offers<MapOffer>()
        .Fills(PlaceNames.Page(MapDisplay.Map), typeof(MapPart));
}
