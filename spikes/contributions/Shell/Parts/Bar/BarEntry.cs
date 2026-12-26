using Contributions.App.General;
using Contributions.App.Parts.Bar;

namespace Contributions.Shell.Parts.Bar;

public sealed class BarEntry : IEntry
{
    public string Name => "bar";

    public void Register(Registry registry) => registry.Brings<CommandBar>().Fills(PlaceNames.PaneTop, typeof(BarPart));
}
