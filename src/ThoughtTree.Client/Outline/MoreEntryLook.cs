using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Outline;

public sealed record MoreEntryLook(string DrawingClass, string Drawing, string TestId)
{
    public static MoreEntryLook Of(MoreEntry entry) => entry switch
    {
        MoreEntry.CollapseAll => new("mark collapsed-mark", Drawings.CollapsedMark, TestIds.CollapseAll),
        MoreEntry.ExpandAll => new("mark expanded-mark", Drawings.ExpandedMark, TestIds.ExpandAll),
        MoreEntry.AppLog => new("mark log-mark", Drawings.LogLines, TestIds.OpenAppLog),
    };
}
