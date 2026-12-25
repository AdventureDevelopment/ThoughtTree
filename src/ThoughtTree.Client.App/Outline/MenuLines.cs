using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Client.App.Outline;

internal static class MenuLines
{
    public static LogLine OpenMore { get; } = LogLine.Of("menu.open-more");

    public static LogLine CloseMore { get; } = LogLine.Of("menu.close-more");

    public static LogLine OpenItemMenu { get; } = LogLine.Of("menu.open-item-menu");

    public static LogLine CloseItemMenu { get; } = LogLine.Of("menu.close-item-menu");

    public static LogLine HighlightNext { get; } = LogLine.Of("menu.highlight-next");

    public static LogLine HighlightPrevious { get; } = LogLine.Of("menu.highlight-previous");
}
