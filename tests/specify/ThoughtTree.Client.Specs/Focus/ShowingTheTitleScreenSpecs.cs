using LambdaTale;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Focus;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-033")]
[Trait("ADR", "ADR-064")]
[Collection(SharedBrowser.Name)]
public sealed class ShowingTheTitleScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_70_D_202_Focus_shows_its_title_formatted_a_tap_shows_its_markers_and_leaving_formats_it_again()
    {
        Phone phone = default!;

        "Given the app open on a phone with the item 'Read **slowly**'"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Read **slowly**");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user opens Focus on it"
            .x(async () => await OpenFocusOnTheBoldTitleAsync(phone));

        "Then the title shows 'slowly' bold, hidden from screen readers, which read the title field"
            .x(async () => await phone.Focus.ShouldShowTheTitleFormattedAsync("strong"));

        "When the user taps the title"
            .x(async () => await phone.Focus.TapFocusTitleAsync());

        "Then the title field shows 'Read **slowly**' with its markers"
            .x(async () =>
            {
                await phone.Focus.ShouldHideTheFormattedTitleAsync();
                await phone.ShouldFocusTitleFieldAsync("Read **slowly**");
            });

        "When the user presses Tab to leave the title"
            .x(async () => await phone.PressAsync("Tab"));

        "Then the title shows formatted again"
            .x(async () => await phone.Focus.ShouldShowTheTitleFormattedAsync("strong"));
    }

    [Scenario]
    public void D_196_D_202_Shift_Tab_from_the_note_reaches_the_title_field_with_its_markers()
    {
        Phone phone = default!;

        "Given the app open on a phone with Focus on 'Read **slowly**', writing its note"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Read **slowly**");
                await OpenFocusOnTheBoldTitleAsync(phone);
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses Shift+Tab"
            .x(async () => await phone.PressAsync("Shift+Tab"));

        "Then the title field has the keyboard and shows 'Read **slowly**' with its markers"
            .x(async () =>
            {
                await phone.Focus.ShouldHideTheFormattedTitleAsync();
                await phone.ShouldFocusTitleFieldAsync("Read **slowly**");
            });
    }

    [Scenario]
    public void D_202_A_title_that_wraps_only_with_its_markers_is_one_line_high_while_formatted()
    {
        Phone phone = default!;

        "Given the app open on a narrow phone with the item '**Keep** **what** **you** **read**'"
            .x(async () =>
            {
                phone = await Phone.OpenNarrowAsync(browser);
                await phone.WriteAsync("**Keep** **what** **you** **read**");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user opens Focus on it"
            .x(async () =>
            {
                await phone.SelectAsync("Keep what you read");
                await phone.Focus.TapItemMenuAsync();
                await phone.Focus.ChooseFocusInItemMenuAsync();
            });

        "Then the formatted title is one line high"
            .x(async () => await phone.Focus.ShouldShowTheTitleOnLinesAsync(1));

        "When the user taps the title"
            .x(async () => await phone.Focus.TapFocusTitleAsync());

        "Then the title field with its markers takes its own two lines"
            .x(async () => await phone.Focus.ShouldShowTheTitleOnLinesAsync(2));
    }

    private static async Task OpenFocusOnTheBoldTitleAsync(Phone phone)
    {
        await phone.SelectAsync("Read slowly");
        await phone.Focus.TapItemMenuAsync();
        await phone.Focus.ChooseFocusInItemMenuAsync();
    }
}
