using Fluxor;
using Microsoft.Extensions.DependencyInjection;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Parts.Message;

internal sealed class MessagePart : IAppPart
{
    public void Register(PartsRegistry parts) => parts
        .Hears(typeof(ShownMessageSlice))
        .Services.AddSingleton(services => new MessageDisplay(services.GetRequiredService<IState<ShownMessage>>()));
}
