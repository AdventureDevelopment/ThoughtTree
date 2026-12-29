using Microsoft.Extensions.DependencyInjection;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Outline;

internal sealed class ScreenLogPart : IAppPart
{
    public void Register(PartsRegistry parts) => parts.Hears(typeof(MessageLog), typeof(TreeLog)).Services.AddSingleton<TreeLines>();
}
