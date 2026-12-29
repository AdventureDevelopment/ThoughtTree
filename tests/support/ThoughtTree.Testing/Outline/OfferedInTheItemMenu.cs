using Microsoft.Extensions.DependencyInjection;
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

    public static IReadOnlyList<CommandName> On(OutlineScreen screen)
    {
        screen.OpenItemMenu();
        var offered = OfferedIn(screen).Select(command => command.Name).ToList();
        screen.CloseItemMenu();
        return offered;
    }

    public static IReadOnlyList<CommandName> ByTheFeatures(IServiceProvider app, OutlineScreen screen)
    {
        var selected = screen.KeyboardNode ?? throw new InvalidOperationException("No item is selected.");
        var item = ItemsInQuestion.Selected(selected.ToItem());
        return [.. app.GetServices<IItemCommand>().Where(command => command.IsAvailableFor(item)).Select(command => command.Name)];
    }

    public static IEnumerable<TShown> WithEveryRegisteredOne<TShown>(OutlineScreen screen, Func<ItemMenuEntry, TShown> show, IReadOnlyList<TShown> registered)
    {
        var entries = screen.ItemMenu.Entries.ToLookup(entry => entry.Accept(new OfferedCommand()) is not null);
        var beforeTheOffered = screen.ItemMenu.Entries.TakeWhile(entry => entry != ItemMenuEntry.Import && entry.Accept(new OfferedCommand()) is null).ToList();
        return [.. beforeTheOffered.Select(show), .. registered, .. entries[false].Except(beforeTheOffered).Select(show)];
    }

    private static IUserCommand TheOneOffered(OutlineScreen screen, CommandName offered) =>
        OfferedIn(screen).SingleOrDefault(command => command.Name == offered)
        ?? throw new InvalidOperationException($"The item menu does not offer '{offered}'.");

    private static IEnumerable<IUserCommand> OfferedIn(OutlineScreen screen) => screen.ItemMenu.Entries.Select(entry => entry.Accept(new OfferedCommand())).OfType<IUserCommand>();

    private sealed class OfferedCommand : IItemMenuEntryVisitor<IUserCommand?>
    {
        public IUserCommand? VisitFocus() => null;

        public IUserCommand? VisitOpenLink(LinkTarget target) => null;

        public IUserCommand? VisitOffered(IUserCommand command) => command;

        public IUserCommand? VisitImport() => null;
    }
}
