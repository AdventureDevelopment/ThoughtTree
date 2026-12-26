using AppStore.Flux.General;
using AppStore.Flux.Harness;

namespace AppStore.FluxShell.Harness;

/// Not part of the app: the button of the other device and the handle for the measurement.
public sealed class HarnessEntry : IEntry
{
    public string Name => "harness";

    public void Register(Registry registry) => registry
        .Brings<FluxHarness>()
        .Fills(PlaceNames.PageTop, typeof(HarnessPart));
}
