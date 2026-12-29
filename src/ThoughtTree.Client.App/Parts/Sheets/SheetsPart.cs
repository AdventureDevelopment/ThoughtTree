using Fluxor;
using Microsoft.Extensions.DependencyInjection;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Parts.Sheets;

internal sealed class SheetsPart : IAppPart
{
    public void Register(PartsRegistry parts) => parts
        .Hears(typeof(OpenSheetsSlice), typeof(ClosingASheet), typeof(ClosingTheSheetOnBack))
        .Services
        .AddSingleton(services => new SheetsDisplay(services.GetRequiredService<IState<OpenSheets>>()))
        .AddSingleton<IOpenThings>(services => services.GetRequiredService<SheetsDisplay>());
}
