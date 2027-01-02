namespace ThoughtTree.Domain.Graph;

public sealed record Place(ItemId? Parent, ItemId? After)
{
    public delegate Place? Move(Tree tree, Place place, ItemId movingItem);

    public static Place Of(Tree tree, ItemId item) =>
        new(tree.ParentOf(item), tree.AboveInboxLast(item));

    public static Place FirstChildOf(ItemId item) => new(item, null);

    public static Place EndOf(Tree tree, ItemId? parent) =>
        new(parent, tree.ChildrenOf(parent).Where(child => !tree.IsInbox(child)).Select(child => (ItemId?)child).LastOrDefault());

    public static Place Below(Tree tree, ItemId item) => tree.IsInbox(item) ? FirstChildOf(item) : new(tree.ParentOf(item), item);
}
