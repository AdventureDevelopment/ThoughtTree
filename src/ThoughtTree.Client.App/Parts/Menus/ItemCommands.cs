using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Parts.Menus;

internal sealed class ItemCommands : IItemCommands
{
    private readonly IReadOnlyList<IItemCommand> commands;

    public ItemCommands(IEnumerable<IItemCommand> commands) => this.commands = commands.ToList();

    public IReadOnlyList<CommandName> Names => this.commands.Select(command => command.Name).ToList();

    public IReadOnlyList<IUserCommand> AvailableFor(ItemsInQuestion items) =>
        this.commands.Where(command => Fits(command.Handles, items) && command.IsAvailableFor(items)).Select(command => command.CommandFor(items)).ToList();

    private static bool Fits(ItemsHandled handled, ItemsInQuestion items) => handled switch
    {
        ItemsHandled.One => !items.AreSeveral(),
        ItemsHandled.OneOrSeveral => true,
    };
}
