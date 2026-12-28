using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Parts.CommandLog;

internal sealed class CommandLogPart : IAppPart
{
    public void Register(PartsRegistry parts) => parts.Hears(typeof(UserCommandLog));
}
