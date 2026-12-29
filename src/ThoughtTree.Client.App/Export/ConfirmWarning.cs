using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Export;

public sealed record ConfirmWarning : IUserCommand
{
    public CommandName Name => CommandName.Of("export.confirm-warning");
}
