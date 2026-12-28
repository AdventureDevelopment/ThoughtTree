using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.General;

public sealed class ItemsInQuestion
{
    internal ItemsInQuestion(params IReadOnlyList<ItemId> items) => this.Items = items;

    internal IReadOnlyList<ItemId> Items { get; }

    internal static ItemsInQuestion Selected(ItemId item) => new(item);

    internal bool AreSeveral() => this.Items.Count > 1;
}
