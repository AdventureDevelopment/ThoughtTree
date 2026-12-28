using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Export;

public sealed record SaveExport : IUserCommand
{
    public CommandName Name => CommandName.Of("export.save");
}
