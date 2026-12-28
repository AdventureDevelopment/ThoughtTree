using LambdaTale;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Export;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-033")]
[Collection(SharedBrowser.Name)]
public sealed class ReachingTheExportByKeyboardScreenSpecs(BrowserFixture browser)
{
    private const string IdeasWithALink = "Ideas\n> Slides: [the talk](https://example.org/talk)";

    [Scenario]
    public void D_202_The_arrow_keys_reach_Export_and_Enter_opens_its_sheet()
    {
        Phone phone = default!;

        "Given the app open on a phone with 'Ideas' selected, whose note links to a web page, and its item menu open"
            .x(async () =>
            {
                phone = await Phone.OpenWithTreeAsync(browser, IdeasWithALink);
                await phone.SelectAsync("Ideas");
                await phone.PressAsync("Shift+F10");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses Arrow Down twice"
            .x(async () =>
            {
                await phone.PressAsync("ArrowDown");
                await phone.PressAsync("ArrowDown");
            });

        "Then Export has the keyboard"
            .x(async () => await new PhoneExport(phone).ShouldHaveTheKeyboardInTheMenuAsync());

        "When the user presses Enter"
            .x(async () => await phone.PressAsync("Enter"));

        "Then the export sheet has the keyboard"
            .x(async () => await new PhoneExport(phone).ShouldShowTheSheetWithTheKeyboardAsync());
    }
}
