using AppStore.Flux.General;
using AppStore.Flux.Parts.Bar;

namespace AppStore.FluxShell.Parts.Bar;

public sealed class BarEntry : IEntry
{
    public string Name => "bar";

    public void Register(Registry registry) => registry
        .Brings<CommandBar>()
        .Fills(PlaceNames.PageTop, typeof(BarPart))
        .Fills(PlaceNames.PaneBar, typeof(BarPart));
}
