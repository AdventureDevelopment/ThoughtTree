using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Domain.Export;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal static class TreeLines
{
    private static readonly LogWord Levels = LogWord.Of(nameof(Levels));

    private static readonly LogWord Widest = LogWord.Of(nameof(Widest));

    private static readonly LogLine Describe = LogLine.Of("log.describe-tree");

    private static readonly Dictionary<Type, LogLine> Events = new()
    {
        [typeof(ItemCreated)] = LogLine.Of("item.create"),
        [typeof(ItemTitleChanged)] = LogLine.Of("item.change-title"),
        [typeof(ItemNoteChanged)] = LogLine.Of("item.change-note"),
        [typeof(ItemMoved)] = LogLine.Of("item.move"),
        [typeof(ItemLifecycleChanged)] = LogLine.Of("item.change-lifecycle"),
        [typeof(ItemExported)] = LogLine.Of("item.export"),
        [typeof(TreeInboxSet)] = LogLine.Of("tree.set-inbox"),
        [typeof(TreeLifecycleChanged)] = LogLine.Of("tree.change-lifecycle"),
    };

    public static LogLine Of(Type kindOfEvent) => Events[kindOfEvent];

    public static LogLine Of(TreeShape shape) =>
        Describe.With(LogKeys.Items, shape.Items.ForTheLog()).With(Levels, shape.Levels).With(Widest, shape.Widest.ForTheLog());
}
