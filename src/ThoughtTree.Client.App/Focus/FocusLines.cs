using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Client.App.Focus;

internal static class FocusLines
{
    public static LogLine Open { get; } = LogLine.Of("focus.open");

    public static LogLine GoBack { get; } = LogLine.Of("focus.go-back");

    public static LogLine Write { get; } = LogLine.Of("focus.write");

    public static LogLine CancelTitle { get; } = LogLine.Of("focus.cancel-title");

    public static LogLine PasteIntoNote { get; } = LogLine.Of("note.paste");

    public static LogLine TurnHeadingsIntoItems { get; } = LogLine.Of("note.turn-headings-into-items");

    public static LogLine KeepAsOneNote { get; } = LogLine.Of("note.keep-as-one");
}
