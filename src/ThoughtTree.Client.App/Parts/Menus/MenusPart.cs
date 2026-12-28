using Microsoft.Extensions.DependencyInjection;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Parts.Menus;

internal sealed class MenusPart : IAppPart
{
    public void Register(PartsRegistry parts) => parts.Services.AddSingleton<IItemCommands, ItemCommands>();
}
