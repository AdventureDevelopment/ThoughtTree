namespace ThoughtTree.Client.Export;

public static class ExportTestIds
{
    public const string MenuEntry = "open-export";

    public const string Sheet = "export-sheet";

    public static IReadOnlyList<string> All { get; } = [MenuEntry, Sheet];
}
