using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Parts.Logging;

internal sealed class LoggingPart : IAppPart
{
    public void Register(PartsRegistry parts) => parts.Hears(typeof(UserCommandLog));
}
