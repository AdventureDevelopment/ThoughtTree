namespace ThoughtTree.Client.App.General;

internal interface IItemCommand
{
    public CommandName Name { get; }

    public ItemsHandled Handles { get; }

    public bool IsAvailableFor(ItemsInQuestion items);

    public IUserCommand CommandFor(ItemsInQuestion items);
}
