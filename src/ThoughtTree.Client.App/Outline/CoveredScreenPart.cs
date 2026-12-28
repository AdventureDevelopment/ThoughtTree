using Microsoft.Extensions.DependencyInjection;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Outline;

internal sealed class CoveredScreenPart : IAppPart
{
    public void Register(PartsRegistry parts) => parts
        .Hears(typeof(UncoveringTheScreen))
        .Services
        .AddSingleton<ISheetOverThePage, SheetOverThePage>()
        .AddSingleton<ICoveredScreen>(services => services.GetRequiredService<OutlineScreen>());
}
