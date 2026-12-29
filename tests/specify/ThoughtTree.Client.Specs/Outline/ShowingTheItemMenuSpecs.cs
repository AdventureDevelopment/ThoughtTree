using System.Globalization;
using LambdaTale;
using Microsoft.Extensions.Localization;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.Outline;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
public sealed class ShowingTheItemMenuSpecs
{
    private static readonly IReadOnlyList<string> DecidedOrder =
    [
        "Focus", "Open link", "Map",
        "Move to…", "Link to…", "Copy", "Paste below", "Sort",
        "Tags", "Theme", "Views",
        "History", "Export…", "Import…",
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
    [InlineData("Focus, Export…, Tags, Import…")]
    [InlineData("Focus, Import…, Archive now")]
    [InlineData("Focus, Import…, Import…")]
    public void An_item_menu_in_another_order_or_with_an_entry_nobody_decided_is_found(string entries)
    {
        IReadOnlyList<string> shown = [];

        $"When the item menu shows '{entries}'"
            .x(() => shown = entries.Split(", "));

        "Then it is not the decided one"
            .x(() => shown.ShouldNotBe(InTheDecidedOrder(shown)));
    }

    private static IEnumerable<string> InTheDecidedOrder(IReadOnlyList<string> shown) => DecidedOrder.Where(shown.Contains);

    private static async Task<IReadOnlyList<string>> EntriesOfTheItemMenuAsync()
    {
        CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo("en");
        await using var app = new ComposedApp("Ideas\n> See [the talk](https://example.org/talk)", Features.All);
        await app.StartAsync();
        var screen = app.Services.GetRequiredService<OutlineScreen>();
        screen.SelectFirst();
        screen.OpenItemMenu();
        var looks = app.Services.GetRequiredService<OfferedLooks>();
        var texts = app.Services.GetRequiredService<IStringLocalizerFactory>();
        return [.. screen.ItemMenu.Entries.Select(entry => ItemMenuEntryLook.Of(entry, looks).Text).Select(text => texts.Create(text.Texts)[text.Key].Value)];
    }
}
