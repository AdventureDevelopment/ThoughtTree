using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.Outline;

public sealed class OfferedLooks
{
    private readonly Dictionary<CommandName, ItemMenuEntryLook> looks;

    public OfferedLooks(IItemCommands commands, IEnumerable<OfferedLook> looks)
    {
        this.looks = looks.ToDictionary(offered => offered.Command, offered => offered.Look);
        if (commands.Names.Where(name => !this.looks.ContainsKey(name)).ToList() is [_, ..] missing)
        {
            throw new InvalidOperationException($"No look for the menu is registered for {string.Join(", ", missing)}.");
        }
    }

    public ItemMenuEntryLook Of(CommandName command) => this.looks[command];
}
