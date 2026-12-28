using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Parts.Message;

internal sealed record ShownMessage(ScreenMessage? Message)
{
    public static ShownMessage None { get; } = new((ScreenMessage?)null);
}
