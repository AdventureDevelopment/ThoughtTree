using ThoughtTree.Client.General;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.Outline;

public sealed record MoreEntryLook(string DrawingClass, string Drawing, string TextKey, string TestId)
{
    public static MoreEntryLook Of(MoreEntry entry) => entry switch
    {
        MoreEntry.CollapseAll => new("mark collapsed-mark", Drawings.CollapsedMark, OutlineTexts.CollapseAll, TestIds.CollapseAll),
        MoreEntry.ExpandAll => new("mark expanded-mark", Drawings.ExpandedMark, OutlineTexts.ExpandAll, TestIds.ExpandAll),
        MoreEntry.AppLog => new("mark log-mark", Drawings.LogLines, OutlineTexts.AppLog, TestIds.OpenAppLog),
    };
}
