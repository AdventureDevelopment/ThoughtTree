using LambdaTale;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Focus;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-064")]
[Trait("ADR", "ADR-072")]
[Collection(SharedBrowser.Name)]
public sealed class ShowingNotesInsideScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_202_D_155_Focus_shows_the_note_of_an_item_inside_under_its_row()
    {
        Phone phone = default!;

        "Given the app open on a phone with Focus on 'Ideas', reached back from Focus on its item 'Draft' with the note 'Sketch it first.', and 'Sketch' selected"
            .x(async () => phone = await this.OpenFocusWithTheNoteOfDraftAsync())
            .Teardown(async () => await phone.CloseAsync());

        "Then 'Draft' shows its note under its row"
            .x(async () => await phone.Rows.ShouldShowNoteUnderAsync("Draft", "Sketch it first."));
    }

    [Scenario]
    public void D_202_D_155_A_tap_on_the_note_of_an_item_inside_acts_on_its_row()
    {
        Phone phone = default!;

        "Given the app open on a phone with Focus on 'Ideas', reached back from Focus on its item 'Draft' with the note 'Sketch it first.', and 'Sketch' selected"
            .x(async () => phone = await this.OpenFocusWithTheNoteOfDraftAsync())
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps the note under 'Draft'"
            .x(async () => await phone.Rows.TapNoteUnderAsync("Draft"));

        "Then 'Draft' is selected"
            .x(async () => await phone.ShouldSelectAndFocusAsync("Draft"));
    }

    [Scenario]
    public void D_202_D_152_A_press_on_an_item_inside_reaches_it_when_the_note_toolbar_is_about_to_appear()
    {
        Phone phone = default!;

        "Given the app open on a phone with Focus on 'Ideas', its note left, and 'Draft' inside"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas", "  Draft");
                await phone.Focus.FocusOnAsync("Ideas");
                await phone.PressAsync("Escape");
                await phone.WaitUntilNoHardwareKeyboardIsAssumedAsync();
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user, having just tapped into the note, presses 'Draft' until the toolbar would appear, and lets go"
            .x(async () => await phone.TapIntoTheNoteAndPressPastTheKeyboardSettleTimeAsync("Draft"));

        "Then 'Draft' is selected"
            .x(async () => await phone.ShouldSelectAndFocusAsync("Draft"));
    }

    [Scenario]
    public void D_202_The_note_of_an_item_inside_reads_formatted_under_its_row()
    {
        Phone phone = default!;

        "Given the app open on a phone with 'Ideas' and its item 'Draft', and Focus on 'Draft' with a note with italics and a link"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas", "  Draft");
                await phone.Focus.FocusOnAsync("Ideas");
                await phone.Focus.FocusOnAsync("Draft");
                await phone.TypeAsync("Close the *book*, see [the talk](https://example.org/talk).");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user goes back to Focus on 'Ideas'"
            .x(async () => await phone.GoBackInTheBrowserAsync());

        "Then 'Draft' shows the link as its text in the link style, with no link to follow"
            .x(async () => await phone.Rows.ShouldShowTheLinkAsItsTextUnderAsync("Draft", "the talk"));

        "And the rest of the note formatted"
            .x(async () => await phone.Rows.ShouldShowNoteWithElementsUnderAsync("Draft", "p", "em", "span"));
    }

    private async Task<Phone> OpenFocusWithTheNoteOfDraftAsync()
    {
        var phone = await Phone.OpenAsync(browser);
        await phone.WriteAsync("Ideas", "  Draft", "  Sketch");
        await phone.Focus.FocusOnAsync("Ideas");
        await phone.Focus.FocusOnAsync("Draft");
        await phone.TypeAsync("Sketch it first.");
        await phone.GoBackInTheBrowserAsync();
        await phone.Focus.ShouldShowFocusOnAsync("Ideas");
        await phone.SelectAsync("Sketch");
        return phone;
    }
}
