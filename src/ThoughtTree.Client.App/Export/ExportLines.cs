using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Client.App.Export;

internal static class ExportLines
{
    public static LogLine Save { get; } = LogLine.Of("export.save");
}
