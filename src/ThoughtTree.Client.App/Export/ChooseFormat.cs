using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Export;

public sealed record ChooseFormat(FormatChoice Format) : IUserCommand
{
    public CommandName Name => CommandName.Of("export.choose-format");
}
