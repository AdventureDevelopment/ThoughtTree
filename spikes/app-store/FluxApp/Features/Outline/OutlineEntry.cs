using AppStore.Flux.Features.Outline;
using AppStore.Flux.General;

namespace AppStore.FluxShell.Features.Outline;

public sealed class OutlineEntry : IEntry
{
    public string Name => "outline";

    public void Register(Registry registry) => registry
        .Hears(typeof(RenamingEffects))
        .Fills(PlaceNames.PaneBody, typeof(OutlinePart));
}
