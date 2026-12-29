using System.Globalization;
using LambdaTale;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.General;
using ThoughtTree.Client.Outline;
using ThoughtTree.Client.Specs.Support;
using ThoughtTree.Testing.General;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Client.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
public sealed class ShowingTheItemMenuSpecs
{
    private static readonly IReadOnlyList<string> DecidedOrder =
    [
        "Focus", "Open link", "Map",
        "Move to", "Link to", "Copy", "Paste below", "Sort",
        "Tags", "Theme", "Views",
        "History", "Export", "Import",
        "Archive",
    ];

    private static readonly IReadOnlyList<string> OfTheOutline = ["Focus", "Open link", "Import"];

    [Scenario]
    public void D_59_D_167_The_item_menu_shows_everything_the_features_offer_in_the_decided_order()
    {
        ItemMenuWords menu = default!;

        "When the user opens the item menu of an item whose note holds a link"
            .x(async () => menu = await ItemMenuWithAsync());

        "Then all the features offer is there beside the outline's own entries, each a decided one in the decided order"
            .x(() => WrongIn(menu).ShouldBeEmpty());
    }

    [Scenario]
    public void What_a_feature_does_not_offer_for_an_item_is_not_missing_in_its_item_menu()
    {
        ItemMenuWords menu = default!;

        "When the user opens the item menu of an item for which a feature's command is not available"
            .x(async () => menu = await ItemMenuWithAsync(PlantedSheet.NotAvailable, new PlantedLook("open-planted")));

        "Then nothing is missing"
            .x(() => WrongIn(menu).ShouldBeEmpty());
    }

    [Scenario]
    [InlineData("Export", "Focus, Open link, Import", "Export is missing")]
    [InlineData("Export", "Focus, Open link, Export", "Import is missing")]
    [InlineData("", "Focus, Open link, Export, Import", "nobody offers Export")]
    [InlineData("Labels, Export", "Focus, Open link, Labels, Export, Import", "Labels is not decided")]
    [InlineData("Export", "Focus, Open link, Import, Export", "the order is Focus, Open link, Import, Export")]
    [InlineData("Export", "Focus, Open link, Export, Export, Import", "the order is Focus, Open link, Export, Export, Import")]
    public void What_is_wrong_in_an_item_menu_is_named(string offered, string shown, string wrong)
    {
        ItemMenuWords menu = default!;

        $"When the features offer '{offered}' and the item menu shows '{shown}'"
            .x(() => menu = new(shown.Split(", "), offered.Split(", ", StringSplitOptions.RemoveEmptyEntries), []));

        "Then it says what is wrong"
            .x(() => WrongIn(menu).ShouldBe([wrong]));
    }

    [Scenario]
    public void D_59_D_167_Every_registered_command_has_its_place_in_the_decided_order_also_while_the_menu_does_not_offer_it()
    {
        IReadOnlyList<string> entries = [];

        "When every command the features registered is put where the item menu would show it"
            .x(async () => entries = (await ItemMenuWithAsync()).WithEveryRegisteredOne);

        "Then each is a decided one, in the decided order"
            .x(() => entries.ShouldBe(InTheDecidedOrder(entries)));
    }

    [Scenario]
    public void A_registered_command_out_of_order_is_found_although_the_menu_does_not_offer_it_now()
    {
        IReadOnlyList<string> shown = [];

        "When a feature adds a command that nobody decided and that is not available now"
            .x(async () => shown = (await ItemMenuWithAsync(PlantedSheet.NotAvailable, new PlantedLook("open-planted"))).WithEveryRegisteredOne);

        "Then the menu is not the decided one"
            .x(() => shown.ShouldNotBe(InTheDecidedOrder(shown)));
    }

    private static IReadOnlyList<string> WrongIn(ItemMenuWords menu)
    {
        IReadOnlyList<string> expected = [.. OfTheOutline, .. menu.Offered];
        var missing = expected.Except(menu.Shown).Select(entry => $"{entry} is missing");
        var offeredByNobody = menu.Shown.Except(expected).Select(entry => $"nobody offers {entry}");
        var undecided = menu.Shown.Except(DecidedOrder).Select(entry => $"{entry} is not decided");
        var decided = menu.Shown.Where(DecidedOrder.Contains).ToList();
        return [.. missing, .. offeredByNobody, .. undecided, .. decided.SequenceEqual(InTheDecidedOrder(decided)) ? [] : new[] { $"the order is {string.Join(", ", decided)}" }];
    }

    private static IEnumerable<string> InTheDecidedOrder(IReadOnlyList<string> shown) => DecidedOrder.Where(shown.Contains);

    private static async Task<ItemMenuWords> ItemMenuWithAsync(params IReadOnlyList<IAppPart> planted)
    {
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en");
        await using var app = new ComposedApp("Ideas\n> See [the talk](https://example.org/talk)", [.. Features.All, .. planted]);
        await app.StartAsync();
        var screen = app.Services.GetRequiredService<OutlineScreen>();
        screen.SelectFirst();
        var offered = OfferedInTheItemMenu.ByTheFeatures(app.Services, screen);
        screen.OpenItemMenu();
        var looks = app.Services.GetRequiredService<OfferedLooks>();
        var texts = app.Services.GetRequiredService<IStringLocalizerFactory>();
        string WordOf(FeatureText text) => texts.Create(text.Texts)[text.Key].Value.TrimEnd('…');
        string WordOfEntry(ItemMenuEntry entry) => WordOf(ItemMenuEntryLook.Of(entry, looks).Text);
        string WordOfCommand(CommandName name) => WordOf(looks.Of(name).Text);
        var registered = app.Services.GetRequiredService<IItemCommands>().Names.Select(WordOfCommand);
        return new(
            [.. screen.ItemMenu.Entries.Select(WordOfEntry)],
            [.. offered.Select(WordOfCommand)],
            [.. OfferedInTheItemMenu.WithEveryRegisteredOne(screen, WordOfEntry, [.. registered])]);
    }

    private sealed record ItemMenuWords(IReadOnlyList<string> Shown, IReadOnlyList<string> Offered, IReadOnlyList<string> WithEveryRegisteredOne);
}
