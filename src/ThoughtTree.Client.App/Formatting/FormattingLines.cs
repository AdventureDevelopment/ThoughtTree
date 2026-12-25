using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Client.App.Formatting;

internal static class FormattingLines
{
    public static LogLine ToggleTools { get; } = LogLine.Of("note.toggle-tools");

    private static LogLine Format { get; } = LogLine.Of("note.format");

    public static LogLine Of(FormattingCommand command) => Format.With(LogKeys.Kind, LogWord.OfCase(command));
}
