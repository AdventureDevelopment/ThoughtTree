using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Parts.Sheets;

public sealed record CloseSheet(SheetName Sheet) : IUserCommand
{
    public static CommandName CommandName { get; } = CommandName.Of("page.close-sheet");

    public CommandName Name => CommandName;
}
