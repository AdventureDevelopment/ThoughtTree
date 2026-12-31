using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal sealed record WrittenEvents(Type Kind, ItemCount Times)
{
    public static WrittenEvents One(DomainEvent written) => new(written.GetType(), new ItemCount(1));

    public static WrittenEvents Created(ItemCount items) => new(typeof(ItemCreated), items);
}
