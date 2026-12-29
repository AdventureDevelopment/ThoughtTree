using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Tags;

internal sealed record TaggedItem(ItemId? Item)
{
    public static TaggedItem None { get; } = new((ItemId?)null);
}
