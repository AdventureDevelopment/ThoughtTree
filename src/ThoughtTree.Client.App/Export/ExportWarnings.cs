namespace ThoughtTree.Client.App.Export;

internal static class ExportWarnings
{
    public static bool AllowsTheExport(this ExportWarning warning) => warning switch
    {
        ExportWarning.FullUnread => false,
        ExportWarning.FullRead or ExportWarning.Brief or ExportWarning.BriefExplained => true,
    };
}
