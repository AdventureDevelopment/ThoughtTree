using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Outline;

internal interface ILineScope
{
    public bool Allows(Tree tree, Place place);

    public bool AllowsReordering();

    public bool ClosesEmptyLine();

    public bool KeepsTextOnCancel();

    public void Keep(ItemId created);
}
