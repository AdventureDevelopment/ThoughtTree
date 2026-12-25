using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Export;
using ThoughtTree.Client.App.Import;

namespace ThoughtTree.Client.App.Outline;

internal static class MessageLines
{
    private static LogLine Show { get; } = LogLine.Of("page.show-message");

    public static LogLine Of(ScreenMessage message) => Show.With(LogKeys.Kind, message.Accept(new Kinds()));

    private sealed class Kinds : IScreenMessageVisitor<LogWord>
    {
        public LogWord Visit(CaptureMessage message) => LogWord.Of("captured");

        public LogWord Visit(MoveMessage message) => LogWord.Of("moved");

        public LogWord Visit(ExportMessage message) => LogWord.Of("exported");

        public LogWord Visit(NotSavedMessage message) => LogWord.Of("not-saved");

        public LogWord Visit(ImportMessage message) => LogWord.Of("imported");

        public LogWord Visit(LogCopiedMessage message) => LogWord.Of("log-copied");
    }
}
