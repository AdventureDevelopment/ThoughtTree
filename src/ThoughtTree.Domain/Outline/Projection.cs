using ThoughtTree.Domain.Export;

namespace ThoughtTree.Domain.Outline;

public static class Projection
{
    public static Tree Replay(IEnumerable<DomainEvent> events)
    {
        var ordered = events
            .DistinctBy(domainEvent => domainEvent.EventId)
            .Order(EventKey.AgreedOrder)
            .ToList();

        var builder = Tree.Empty.ToBuilder();
        foreach (var domainEvent in ordered)
        {
            Apply(builder, domainEvent);
        }

        return builder.ToImmutable();
    }

    internal static void Apply(TreeBuilder builder, DomainEvent domainEvent)
    {
        if (domainEvent is ItemEvent { ItemId: var id } and not ItemCreated && !builder.Contains(id))
        {
            builder.AddAnomaly(AnomalyKind.UnknownItem, domainEvent, id);
            return;
        }

        switch (domainEvent)
        {
            case ItemCreated created when builder.Contains(created.ItemId):
                builder.AddAnomaly(AnomalyKind.DuplicateCreate, domainEvent, created.ItemId);
                break;
            case ItemCreated created:
                CreateWithFallbackPlace(builder, created);
                break;
            case ItemTitleChanged { Title: { } title } titleChanged:
                builder.SetItem(builder[titleChanged.ItemId].WithTitle(title));
                break;
            case ItemTitleChanged:
                break;
            case ItemNoteChanged { Note: { } note } noteChanged:
                builder.SetItem(builder[noteChanged.ItemId].WithNote(note));
                break;
            case ItemNoteChanged:
                break;
            case ItemMoved moved:
                MoveUnlessImpossible(builder, moved);
                break;
            case ItemLifecycleChanged lifecycleChanged:
                builder.SetItem(builder[lifecycleChanged.ItemId].WithLifecycle(lifecycleChanged.Lifecycle));
                break;
            case TreeLifecycleChanged lifecycleChanged:
                builder.SetLifecycle(lifecycleChanged.Lifecycle);
                break;
            case TreeInboxSet inboxSet:
                builder.MarkInbox(inboxSet.ItemId);
                break;
            case ItemExported:
                break;
            default:
                builder.AddAnomaly(AnomalyKind.UnknownEventType, domainEvent, null);
                break;
        }
    }

    private static void CreateWithFallbackPlace(TreeBuilder builder, ItemCreated created)
    {
        var parent = created.ParentId;
        if (builder.IsUnknownParent(parent))
        {
            builder.AddAnomaly(AnomalyKind.UnknownParent, created, created.ItemId);
            parent = null;
        }

        var after = created.AfterItemId;
        if (builder.IsUnusableAfter(after, created.ItemId))
        {
            builder.AddAnomaly(AnomalyKind.UnknownAfter, created, created.ItemId);
            after = null;
        }

        builder.SetItem(new Item(created.ItemId, created.Title ?? default, created.Note ?? default).WithParent(parent));
        builder.InsertChild(parent, created.ItemId, after);
    }

    private static void MoveUnlessImpossible(TreeBuilder builder, ItemMoved moved)
    {
        if (builder.IsUnknownParent(moved.ParentId))
        {
            builder.AddAnomaly(AnomalyKind.UnknownParent, moved, moved.ItemId);
            return;
        }

        if (builder.IsUnusableAfter(moved.AfterItemId, moved.ItemId))
        {
            builder.AddAnomaly(AnomalyKind.UnknownAfter, moved, moved.ItemId);
            return;
        }

        if (moved.ParentId is { } target && builder.IsSameOrDescendant(target, moved.ItemId))
        {
            builder.AddAnomaly(AnomalyKind.Cycle, moved, moved.ItemId);
            return;
        }

        var item = builder[moved.ItemId].WithParent(moved.ParentId);
        builder.RemoveChild(moved.ItemId);
        builder.SetItem(item);
        builder.InsertChild(moved.ParentId, moved.ItemId, moved.AfterItemId);
    }
}
