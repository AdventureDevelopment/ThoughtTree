using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Export;
using ThoughtTree.Client.App.Import;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Diagnostics;

internal static class ScreenLines
{
    public static LogLine Expanded { get; } = LogLine.Named(LogWord.Of("app.expanded"));

    public static LogLine Collapsed { get; } = LogLine.Named(LogWord.Of("app.collapsed"));

    private static LogLine Message { get; } = LogLine.Named(LogWord.Of("app.message"));

    private static LogLine Shape { get; } = LogLine.Named(LogWord.Of("tree.shape"));

    public static LogLine Of(ScreenMessage message) => Message.With(LogKeys.Kind, message.Accept(new Kinds()));

    public static LogLine Of(TreeShape shape) => Shape.With(LogKeys.Items, shape.Items).With(LogKeys.Levels, shape.Levels).With(LogKeys.Widest, shape.Widest);

    private sealed class Kinds : IScreenMessageVisitor<LogWord>
    {
        private static readonly LogWord Captured = LogWord.Of(nameof(Captured));

        private static readonly LogWord Moved = LogWord.Of(nameof(Moved));

        private static readonly LogWord Exported = LogWord.Of(nameof(Exported));

        private static readonly LogWord NotSaved = LogWord.Of(nameof(NotSaved));

        private static readonly LogWord Imported = LogWord.Of(nameof(Imported));

        private static readonly LogWord LogCopied = LogWord.Of(nameof(LogCopied));

        public LogWord Visit(CaptureMessage message) => Captured;

        public LogWord Visit(MoveMessage message) => Moved;

        public LogWord Visit(ExportMessage message) => Exported;

        public LogWord Visit(NotSavedMessage message) => NotSaved;

        public LogWord Visit(ImportMessage message) => Imported;

        public LogWord Visit(LogCopiedMessage message) => LogCopied;
    }
}
