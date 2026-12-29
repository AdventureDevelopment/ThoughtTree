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

    [Scenario]
    public void D_59_D_167_The_item_menu_shows_its_entries_in_the_decided_order()
    {
        IReadOnlyList<string> shown = [];

        "When the user opens the item menu of an item whose note holds a link"
            .x(async () => shown = await EntriesOfTheItemMenuAsync());

        "Then each entry is a decided one, in the decided order"
            .x(() => shown.ShouldBe(InTheDecidedOrder(shown)));
    }

    [Scenario]
    public void D_59_D_167_Every_registered_command_has_its_place_in_the_decided_order_also_while_the_menu_does_not_offer_it()
    {
        IReadOnlyList<string> entries = [];

        "When every command the features registered is put where the item menu would show it"
            .x(async () => entries = await EntriesWithEveryRegisteredOneAsync());

        "Then each is a decided one, in the decided order"
            .x(() => entries.ShouldBe(InTheDecidedOrder(entries)));
    }

    [Scenario]
    public void A_registered_command_out_of_order_is_found_although_the_menu_does_not_offer_it_now()
    {
        IReadOnlyList<string> shown = [];

        "When a feature adds a command after Export that nobody decided and that is not available now"
            .x(async () => shown = await EntriesWithEveryRegisteredOneAsync(PlantedSheet.NotAvailable, new PlantedLook("open-planted")));

        "Then the menu is not the decided one"
            .x(() => shown.ShouldNotBe(InTheDecidedOrder(shown)));
    }

    [Scenario]
    [InlineData("Focus, Export, Tags, Import")]
    [InlineData("Focus, Import, Archive now")]
    [InlineData("Focus, Import, Import")]
    public void An_item_menu_in_another_order_or_with_an_entry_nobody_decided_is_found(string entries)
    {
        IReadOnlyList<string> shown = [];

        $"When the item menu shows '{entries}'"
            .x(() => shown = entries.Split(", "));

        "Then it is not the decided one"
            .x(() => shown.ShouldNotBe(InTheDecidedOrder(shown)));
    }

    private static IEnumerable<string> InTheDecidedOrder(IReadOnlyList<string> shown) => DecidedOrder.Where(shown.Contains);

    private static Task<IReadOnlyList<string>> EntriesOfTheItemMenuAsync() => WordsOfAsync((screen, look, _) => screen.ItemMenu.Entries.Select(look));

    private static Task<IReadOnlyList<string>> EntriesWithEveryRegisteredOneAsync(params IReadOnlyList<IAppPart> planted) =>
        WordsOfAsync((screen, look, registered) => OfferedInTheItemMenu.WithEveryRegisteredOne(screen, look, registered), planted);

    private static async Task<IReadOnlyList<string>> WordsOfAsync(Func<OutlineScreen, Func<ItemMenuEntry, FeatureText>, IReadOnlyList<FeatureText>, IEnumerable<FeatureText>> entries, params IReadOnlyList<IAppPart> planted)
    {
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en");
        await using var app = new ComposedApp("Ideas\n> See [the talk](https://example.org/talk)", [.. Features.All, .. planted]);
        await app.StartAsync();
        var screen = app.Services.GetRequiredService<OutlineScreen>();
        screen.SelectFirst();
        screen.OpenItemMenu();
        var looks = app.Services.GetRequiredService<OfferedLooks>();
        var texts = app.Services.GetRequiredService<IStringLocalizerFactory>();
        var registered = app.Services.GetRequiredService<IItemCommands>().Names.Select(name => looks.Of(name).Text);
        return [.. entries(screen, entry => ItemMenuEntryLook.Of(entry, looks).Text, [.. registered]).Select(text => texts.Create(text.Texts)[text.Key].Value.TrimEnd('…'))];
    }
}
