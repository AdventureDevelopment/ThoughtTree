using Contributions.App.General;
using Contributions.App.Parts.Menu;

namespace Contributions.Shell.Parts.Menu;

public sealed class MenuEntry : IEntry
{
    public string Name => "menu";

    public void Register(Registry registry) => registry
        .Hears(typeof(MenuFeature), typeof(MenuReducers))
        .Brings<ItemMenu>()
        .Fills(PlaceNames.Over(MenuAsked.Menu), typeof(MenuPart));
}
