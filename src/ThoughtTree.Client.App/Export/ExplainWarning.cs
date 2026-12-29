using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Export;

public sealed record ExplainWarning : IUserCommand
{
    public CommandName Name => CommandName.Of("export.explain-warning");
}
