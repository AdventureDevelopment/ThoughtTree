using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Client.App.Export;

internal static class ExportLines
{
    public static LogLine Open { get; } = LogLine.Of("export.open");

    public static LogLine ChooseFormat { get; } = LogLine.Of("export.choose-format");

    public static LogLine ConfirmWarning { get; } = LogLine.Of("export.confirm-warning");

    public static LogLine ExplainWarning { get; } = LogLine.Of("export.explain-warning");

    public static LogLine Save { get; } = LogLine.Of("export.save");
}
