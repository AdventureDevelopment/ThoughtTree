using AppStore.Flux.Features.Capture;
using AppStore.Flux.General;

namespace AppStore.FluxShell.Features.Capture;

public sealed class CaptureEntry : IEntry
{
    public string Name => "capture";

    public void Register(Registry registry) => registry
        .Hears(typeof(CaptureEffects))
        .Fills(PlaceNames.PaneEnd, typeof(CapturePart));
}
