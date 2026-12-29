using ThoughtTree.Client.App.General;

namespace ThoughtTree.Testing.General;

public sealed class PlantedSheet : IAppPart
{
    private readonly CommandName open;
    private readonly SheetName sheet;

    public PlantedSheet(CommandName open, SheetName sheet)
    {
        this.open = open;
        this.sheet = sheet;
    }

    public static CommandName Open { get; } = CommandName.Of("planted.open");

    public static SheetName Sheet { get; } = SheetName.Of("planted");

    public static PlantedSheet OfNobody { get; } = new(Open, Sheet);

    public void Register(PartsRegistry parts) => parts.Offers(new OpenIt(new Wanted(this.open, this.sheet)));

    private sealed class OpenIt : IItemCommand
    {
        private readonly Wanted wanted;

        public OpenIt(Wanted wanted) => this.wanted = wanted;

        public CommandName Name => this.wanted.Name;

        public ItemsHandled Handles => ItemsHandled.One;

        public bool IsAvailableFor(ItemsInQuestion items) => true;

        public IUserCommand CommandFor(ItemsInQuestion items) => this.wanted;
    }

    private sealed record Wanted(CommandName Name, SheetName Sheet) : IUserCommand, ISheetWanted;
}
