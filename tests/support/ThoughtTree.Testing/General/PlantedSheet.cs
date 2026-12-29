using ThoughtTree.Client.App.General;

namespace ThoughtTree.Testing.General;

public sealed class PlantedSheet : IAppPart
{
    private readonly CommandName open;
    private readonly SheetName sheet;

    private readonly Func<ItemsInQuestion, bool> isAvailable;

    public PlantedSheet(CommandName open, SheetName sheet)
        : this(open, sheet, _ => true)
    {
    }

    private PlantedSheet(CommandName open, SheetName sheet, Func<ItemsInQuestion, bool> isAvailable)
    {
        this.isAvailable = isAvailable;
        this.open = open;
        this.sheet = sheet;
    }

    public static CommandName Open { get; } = CommandName.Of("planted.open");

    public static SheetName Sheet { get; } = SheetName.Of("planted");

    public static PlantedSheet NotAvailable { get; } = new(Open, Sheet, _ => false);

    public static PlantedSheet OfNobody { get; } = new(Open, Sheet);

    public void Register(PartsRegistry parts) => parts.Offers(new OpenIt(new Wanted(this.open, this.sheet), this.isAvailable));

    private sealed class OpenIt : IItemCommand
    {
        private readonly Wanted wanted;
        private readonly Func<ItemsInQuestion, bool> isAvailable;

        public OpenIt(Wanted wanted, Func<ItemsInQuestion, bool> isAvailable)
        {
            this.wanted = wanted;
            this.isAvailable = isAvailable;
        }

        public CommandName Name => this.wanted.Name;

        public ItemsHandled Handles => ItemsHandled.One;

        public bool IsAvailableFor(ItemsInQuestion items) => this.isAvailable(items);

        public IUserCommand CommandFor(ItemsInQuestion items) => this.wanted;
    }

    private sealed record Wanted(CommandName Name, SheetName Sheet) : IUserCommand, ISheetWanted;
}
