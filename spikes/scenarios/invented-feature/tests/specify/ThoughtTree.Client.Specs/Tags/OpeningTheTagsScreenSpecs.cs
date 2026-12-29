using LambdaTale;
using Microsoft.Playwright;
using ThoughtTree.Client.Specs.Support;
using ThoughtTree.Client.Tags;

namespace ThoughtTree.Client.Specs.Tags;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-064")]
[Collection(SharedBrowser.Name)]
public sealed class OpeningTheTagsScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    public void Tapping_Tags_in_the_item_menu_opens_the_sheet()
    {
        Phone phone = default!;

        "Given the item menu of 'Ideas' open on a phone"
            .x(async () =>
            {
                phone = await Phone.OpenWithTreeAsync(browser, "Ideas");
                await phone.SelectAsync("Ideas");
                await phone.PressAsync("Shift+F10");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps Tags"
            .x(async () => await phone.Core.Page.GetByTestId(TagsTestIds.MenuEntry).TapAsync());

        "Then the sheet of the tags is open"
            .x(async () => await Assertions.Expect(phone.Core.Page.GetByTestId(TagsTestIds.Sheet)).ToBeVisibleAsync());
    }
}
