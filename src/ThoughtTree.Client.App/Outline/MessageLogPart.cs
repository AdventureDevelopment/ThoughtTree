using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Outline;

internal sealed class MessageLogPart : IAppPart
{
    public void Register(PartsRegistry parts) => parts.Hears(typeof(MessageLog));
}
