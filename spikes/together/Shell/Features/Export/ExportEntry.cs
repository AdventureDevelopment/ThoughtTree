using Contributions.App.Features.Export;
using Contributions.App.General;

namespace Contributions.Shell.Features.Export;

public sealed class ExportEntry : IEntry
{
    public string Name => "export";

    public void Register(Registry registry) => registry
        .Hears(typeof(ExportFeature), typeof(ExportReducers))
        .Brings<ExportDisplay>()
        .Offers<ExportOffer>()
        .Fills(PlaceNames.Over(ExportAsked.Export), typeof(ExportSheet));
}
