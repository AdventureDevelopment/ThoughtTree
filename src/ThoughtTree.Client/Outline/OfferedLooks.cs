using ThoughtTree.Client.App.General;
using ThoughtTree.Client.General;

namespace ThoughtTree.Client.Outline;

public sealed class OfferedLooks
{
    private readonly Dictionary<CommandName, ItemMenuEntryLook> looks;

    public OfferedLooks(IItemCommands commands, IEnumerable<OfferedLook> looks)
    {
        this.looks = looks.ToDictionary(offered => offered.Command, offered => new ItemMenuEntryLook(offered.Icon, offered.Text, null, offered.TestId));
        if (commands.Names.Where(name => !this.looks.ContainsKey(name)).ToList() is [_, ..] missing)
        {
            throw new InvalidOperationException($"No look for the menu is registered for {string.Join(", ", missing)}.");
        }
    }

    public ItemMenuEntryLook Of(CommandName command) => this.looks[command];
}
