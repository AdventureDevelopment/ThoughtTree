using ThoughtTree.Client.App.General;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Export;

internal sealed record OpenExport(ItemId Item) : IUserCommand
{
    public CommandName Name => CommandName.Of("export.open");
}
