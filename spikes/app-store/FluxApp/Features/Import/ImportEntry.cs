using AppStore.Flux.Features.Import;
using AppStore.Flux.General;
using AppStore.Shared.Features.Import;

namespace AppStore.FluxShell.Features.Import;

public sealed class ImportEntry : IEntry
{
    public string Name => "import";

    public void Register(Registry registry) => registry
        .Hears(typeof(ImportFeature), typeof(ImportReducers), typeof(ImportCommandEffects), typeof(ImportEffects))
        .Offers<ImportOffer>()
        .Says(ImportEffects.Imported)
        .Fills(PlaceNames.PageStatus, typeof(ImportPart))
        .Fills(PlaceNames.Sheet, typeof(ImportQuestion), ImportPreparation.Sheet.Value);
}
