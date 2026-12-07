namespace ThoughtTree.Client.App.Outline;

public static class MoreEntries
{
    public static IReadOnlyList<MoreEntry> All { get; } = Enum.GetValues<MoreEntry>();
}
