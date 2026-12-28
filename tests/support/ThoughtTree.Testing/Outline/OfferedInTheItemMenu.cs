using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Testing.Outline;

public static class OfferedInTheItemMenu
{
    public static void Choose(OutlineScreen screen, CommandName offered)
    {
        if (!screen.ItemMenu.IsOpen())
        {
            screen.OpenItemMenu();
        }

        foreach (var command in screen.ItemMenu.Entries.Select(entry => entry.Accept(new OfferedCommand())).OfType<IUserCommand>().Where(command => command.Name == offered))
        {
            screen.Give(command);
        }
    }

    private sealed class OfferedCommand : IItemMenuEntryVisitor<IUserCommand?>
    {
        public IUserCommand? VisitFocus() => null;

        public IUserCommand? VisitOpenLink(LinkTarget target) => null;

        public IUserCommand? VisitOffered(IUserCommand command) => command;

        public IUserCommand? VisitImport() => null;
    }
}
