using ThoughtTree.Domain.Export;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Diagnostics;

internal static class EventLines
{
    public static LogLine ItemCreated { get; } = LogLine.Named(LogWord.Of("item.created"));

    private static LogLine ItemExported { get; } = LogLine.Named(LogWord.Of("item.exported"));

    private static LogLine ItemLifecycleChanged { get; } = LogLine.Named(LogWord.Of("item.lifecycle-changed"));

    private static LogLine ItemMoved { get; } = LogLine.Named(LogWord.Of("item.moved"));

    private static LogLine ItemNoteChanged { get; } = LogLine.Named(LogWord.Of("item.note-changed"));

    private static LogLine ItemTitleChanged { get; } = LogLine.Named(LogWord.Of("item.title-changed"));

    private static LogLine TreeInboxSet { get; } = LogLine.Named(LogWord.Of("tree.inbox-set"));

    private static LogLine TreeLifecycleChanged { get; } = LogLine.Named(LogWord.Of("tree.lifecycle-changed"));

    private static LogLine Unknown { get; } = LogLine.Named(LogWord.Unknown);

    public static LogLine Of(TreeEvent treeEvent) => treeEvent switch
    {
        Domain.Outline.ItemCreated => ItemCreated,
        Domain.Outline.ItemTitleChanged => ItemTitleChanged,
        Domain.Outline.ItemNoteChanged => ItemNoteChanged,
        Domain.Outline.ItemMoved => ItemMoved,
        Domain.Outline.ItemLifecycleChanged => ItemLifecycleChanged,
        Domain.Export.ItemExported => ItemExported,
        Domain.Outline.TreeInboxSet => TreeInboxSet,
        Domain.Outline.TreeLifecycleChanged => TreeLifecycleChanged,
        _ => Unknown,
    };
}
