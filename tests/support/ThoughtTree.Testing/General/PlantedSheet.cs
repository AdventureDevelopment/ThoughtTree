using ThoughtTree.Client.App.General;

namespace ThoughtTree.Testing.General;

public sealed class PlantedSheet : IAppPart
{
    public static CommandName Open { get; } = CommandName.Of("planted.open");

    public static SheetName Sheet { get; } = SheetName.Of("planted");

    public void Register(PartsRegistry parts) => parts.Offers(new OpenIt());

    private sealed class OpenIt : IItemCommand
    {
        public CommandName Name => Open;

        public ItemsHandled Handles => ItemsHandled.One;

        public bool IsAvailableFor(ItemsInQuestion items) => true;

        public IUserCommand CommandFor(ItemsInQuestion items) => new Wanted();
    }

    private sealed record Wanted : IUserCommand, ISheetWanted
    {
        public CommandName Name => Open;

        public SheetName Sheet => PlantedSheet.Sheet;
    }
}
