using LambdaTale;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;
using ThoughtTree.Domain.Outline;
using ThoughtTree.Testing;
using ThoughtTree.Testing.Diagnostics;
using ThoughtTree.Testing.General;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Client.App.Specs.General;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
public sealed class OfferingCommandsSpecs
{
    private static readonly ItemsInQuestion One = new(new ItemId("ideas"));

    private static readonly ItemsInQuestion Two = new(new ItemId("ideas"), new ItemId("reading"));

    [Scenario]
    public void The_commands_of_the_features_are_offered_in_the_order_of_the_features()
    {
        IItemCommands commands = default!;
        IReadOnlyList<string> offered = [];

        "Given an app with a feature that tags items and, after it, one that archives them"
            .x(() => commands = AppWith(new PlantedCommand("planted.tag", ItemsHandled.One), new PlantedCommand("planted.archive", ItemsHandled.One)));

        "When a menu asks what can be done with one item"
            .x(() => offered = Names(commands, One));

        "Then both are offered in this order"
            .x(() => offered.ShouldBe(["planted.tag", "planted.archive"]));
    }

    [Scenario]
    public void For_several_items_a_command_that_handles_one_is_left_out()
    {
        IItemCommands commands = default!;
        IReadOnlyList<string> offered = [];

        "Given an app with a command for one item and one for several"
            .x(() => commands = AppWith(new PlantedCommand("planted.tag", ItemsHandled.One), new PlantedCommand("planted.archive", ItemsHandled.OneOrSeveral)));

        "When a menu asks what can be done with two items"
            .x(() => offered = Names(commands, Two));

        "Then only the command for several is offered"
            .x(() => offered.ShouldBe(["planted.archive"]));
    }

    [Scenario]
    public void A_command_that_is_not_available_now_is_left_out()
    {
        var archive = new PlantedCommand("planted.archive", ItemsHandled.One);
        IItemCommands commands = default!;
        IReadOnlyList<string> offered = [];

        "Given an app with a command that is not available for the item"
            .x(() => commands = AppWith(archive.NotAvailable()));

        "When a menu asks what can be done with the item"
            .x(() => offered = Names(commands, One));

        "Then nothing is offered"
            .x(() => offered.ShouldBeEmpty());
    }

    [Scenario]
    public void D_59_D_167_What_a_feature_offers_stands_before_Import_in_the_item_menu()
    {
        var device = Device.WithAnOfferedEntry();

        "Given 'Ideas' selected, in an app with a feature that offers something"
            .x(() => device.Write("Ideas").SelectItem("Ideas"));

        "When the user opens the item menu"
            .x(() => device.OpenItemMenu());

        "Then what the feature offers stands before Import"
            .x(() => device.MenuEntries.TakeLast(2).ShouldBe([PlantedSheet.Open.Text, "Import"]));
    }

    private static IItemCommands AppWith(params PlantedCommand[] commands)
    {
        var clock = new SpecClock();
        var app = new SpecApp(clock, new TreeStart(IndentedTree.Parse(""), new TitleText("Inbox")), SpecLog.NotKept(clock), new FakeReadableFiles(), [.. commands.Select(command => new PlantedFeature(command))]);
        return app.Get<IItemCommands>();
    }

    private static List<string> Names(IItemCommands commands, ItemsInQuestion items) =>
        commands.AvailableFor(items).Select(command => command.Name.Text).Where(name => name.StartsWith("planted.", StringComparison.Ordinal)).ToList();

    private sealed record Planted(CommandName Name) : IUserCommand;

    private sealed class PlantedFeature : IAppPart
    {
        private readonly PlantedCommand command;

        public PlantedFeature(PlantedCommand command) => this.command = command;

        public void Register(PartsRegistry parts) => parts.Offers(this.command);
    }

    private sealed class PlantedCommand : IItemCommand
    {
        private readonly IReadOnlyList<ItemId> notFor;

        public PlantedCommand(string name, ItemsHandled handles)
            : this(CommandName.Of(name), handles, [])
        {
        }

        private PlantedCommand(CommandName name, ItemsHandled handles, IReadOnlyList<ItemId> notFor)
        {
            this.Name = name;
            this.Handles = handles;
            this.notFor = notFor;
        }

        public CommandName Name { get; }

        public ItemsHandled Handles { get; }

        public PlantedCommand NotAvailable() => new(this.Name, this.Handles, One.Items);

        public bool IsAvailableFor(ItemsInQuestion items) => !items.Items.Any(this.notFor.Contains);

        public IUserCommand CommandFor(ItemsInQuestion items) => new Planted(this.Name);
    }
}
