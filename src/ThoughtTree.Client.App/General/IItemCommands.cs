namespace ThoughtTree.Client.App.General;

public interface IItemCommands
{
    public IReadOnlyList<CommandName> Names { get; }

    public IReadOnlyList<IUserCommand> AvailableFor(ItemsInQuestion items);
}
