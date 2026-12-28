using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Parts.Message;

internal sealed record ShownMessage(ScreenMessage? Message)
{
    public static ShownMessage None { get; } = new((ScreenMessage?)null);
}
