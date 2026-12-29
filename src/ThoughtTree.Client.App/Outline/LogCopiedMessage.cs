using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Outline;

public sealed record LogCopiedMessage : ScreenMessage
{
    public override MessageName Name => MessageName.Of("log-copied");
}
