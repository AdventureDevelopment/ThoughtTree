using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client;

public static class Features
{
    public static IReadOnlyList<IAppPart> All { get; } =
    [
        new Parts.Sheets.SheetsOverThePage(),
        new Export.ExportFeature(),
    ];
}
