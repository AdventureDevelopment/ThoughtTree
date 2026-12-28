using ThoughtTree.Client.App.General;
using ThoughtTree.Client.Export;
using ThoughtTree.Client.Parts.Sheets;

namespace ThoughtTree.Client;

public static class Features
{
    public static IReadOnlyList<IAppPart> All { get; } = [new SheetsOverThePage(), new ExportFeature()];
}
