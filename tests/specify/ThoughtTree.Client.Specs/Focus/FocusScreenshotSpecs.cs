using LambdaTale;
using ThoughtTree.Client.Outline;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Focus;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-064")]
[Trait("ADR", "ADR-094")]
[Collection(SharedBrowser.Name)]
public sealed class FocusScreenshotSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_202_The_item_menu_is_saved_as_screenshots_on_phone_and_tablet_in_light_and_dark()
    {
        EveryLook screens = default!;

        "Given the app open on phone and tablet, in light and dark, with 'Ideas' and its child 'Draft' after the tutorial, and 'Ideas' selected"
            .x(async () =>
            {
                screens = await EveryLook.OpenAsync(browser);
                await screens.DoAsync(phone => phone.WriteAsync("Ideas", "  Draft"));
                await screens.DoAsync(phone => phone.SelectAsync("Ideas"));
            })
            .Teardown(async () => await screens.CloseAsync());

        "When the user taps the row's ⋯"
            .x(async () => await screens.DoAsync(phone => phone.TapItemMenuAsync()));

        "Then each item menu shows Focus"
            .x(async () => await screens.DoAsync(phone => phone.ShouldShowItemMenuWithFocusFocusedAsync()));

        "And each screen is saved as a screenshot"
            .x(async () => await screens.SaveScreenshotsAsync("item-menu"));
    }

    [Scenario]
    public void D_202_Focus_with_its_note_is_saved_as_screenshots_on_phone_and_tablet_in_light_and_dark()
    {
        EveryLook screens = default!;

        "Given the app open on phone and tablet, in light and dark, with 'Ideas' and its children 'Draft' and 'Sketch' after the tutorial"
            .x(async () =>
            {
                screens = await EveryLook.OpenAsync(browser);
                await screens.DoAsync(phone => phone.WriteAsync("Ideas", "  Draft", "  Sketch"));
            })
            .Teardown(async () => await screens.CloseAsync());

        "When the user focuses 'Ideas' and writes two lines in its note"
            .x(async () => await screens.DoAsync(async phone =>
            {
                await phone.FocusOnAsync("Ideas");
                await phone.TypeAsync("We keep what we connect to something we know.");
                await phone.PressAsync("Enter");
                await phone.TypeAsync("Maybe writing a line about it is already a connection.");
            }));

        "Then each page shows the note being written"
            .x(async () => await screens.DoAsync(phone => phone.ShouldWriteTheNoteAsync(
                "We keep what we connect to something we know.\nMaybe writing a line about it is already a connection.")));

        "And each screen is saved as a screenshot"
            .x(async () => await screens.SaveScreenshotsAsync("focus-writing"));
    }
}
