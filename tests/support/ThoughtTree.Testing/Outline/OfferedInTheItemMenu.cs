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

        if (screen.ItemMenu.IsOpen())
        {
            screen.Give(TheOneOffered(screen, offered));
        }
    }

    private static IUserCommand TheOneOffered(OutlineScreen screen, CommandName offered) =>
        screen.ItemMenu.Entries.Select(entry => entry.Accept(new OfferedCommand())).OfType<IUserCommand>().SingleOrDefault(command => command.Name == offered)
        ?? throw new InvalidOperationException($"The item menu does not offer '{offered}'.");

    private sealed class OfferedCommand : IItemMenuEntryVisitor<IUserCommand?>
    {
        public IUserCommand? VisitFocus() => null;

        public IUserCommand? VisitOpenLink(LinkTarget target) => null;

        public IUserCommand? VisitOffered(IUserCommand command) => command;

        public IUserCommand? VisitImport() => null;
    }
}
