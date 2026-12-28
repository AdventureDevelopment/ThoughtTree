using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Parts.CommandLog;

namespace ThoughtTree.Client.App.Outline;

internal static class OutlineLines
{
    public static LogLine SelectBelow { get; } = LogLine.Of("outline.select-below");

    public static LogLine SelectAbove { get; } = LogLine.Of("outline.select-above");

    public static LogLine SelectFirst { get; } = LogLine.Of("outline.select-first");

    public static LogLine SelectLast { get; } = LogLine.Of("outline.select-last");

    public static LogLine CollapseOrSelectParent { get; } = LogLine.Of("outline.collapse-or-select-parent");

    public static LogLine ExpandOrSelectFirstChild { get; } = LogLine.Of("outline.expand-or-select-first-child");

    public static LogLine CloseSheet { get; } = CommandLines.Of(Parts.Sheets.CloseSheet.CommandName);

    public static LogLine Arrive { get; } = LogLine.Of("page.arrive");

    public static LogLine ShowKeyboard { get; } = LogLine.Of("page.show-keyboard");

    public static LogLine HideKeyboard { get; } = LogLine.Of("page.hide-keyboard");

    private static LogLine CollapseAll { get; } = LogLine.Of("outline.collapse-all");

    private static LogLine ExpandAll { get; } = LogLine.Of("outline.expand-all");

    public static LogLine Of(MoreEntry entry) => entry switch
    {
        MoreEntry.CollapseAll => CollapseAll,
        MoreEntry.ExpandAll => ExpandAll,
        MoreEntry.AppLog => AppLogLines.Open,
    };
}
