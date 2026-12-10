using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal sealed class OutlineScope : ILineScope
{
    private readonly Action<ItemId> select;

    public OutlineScope(Action<ItemId> select) => this.select = select;

    public bool Allows(Tree tree, Place place) => true;

    public bool AllowsReordering() => true;

    public bool ClosesEmptyLine() => true;

    public bool KeepsTextOnCancel() => false;

    public void Keep(ItemId created) => this.select(created);
}
