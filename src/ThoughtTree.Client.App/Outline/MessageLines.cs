using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Outline;

internal static class MessageLines
{
    private static LogLine Show { get; } = LogLine.Of("page.show-message");

    public static LogLine Of(ScreenMessage message) => Show.With(LogKeys.Kind, LogWord.Of(message.Name.Text));
}
