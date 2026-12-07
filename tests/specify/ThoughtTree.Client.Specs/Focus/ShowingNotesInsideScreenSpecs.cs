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
    public void D_202_D_155_Focus_shows_the_note_of_a_thought_inside_under_its_row_and_a_tap_on_the_note_acts_on_the_row()
    {
        Phone phone = default!;

        "Given the app open on a phone with Focus on 'Ideas', reached back from Focus on its thought 'Draft' with the note 'Sketch it first.', and 'Sketch' selected"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas", "  Draft", "  Sketch");
                await phone.FocusOnAsync("Ideas");
                await phone.FocusOnAsync("Draft");
                await phone.TypeAsync("Sketch it first.");
                await phone.GoBackInTheBrowserAsync();
                await phone.ShouldShowFocusOnAsync("Ideas");
                await phone.SelectAsync("Sketch");
            })
            .Teardown(async () => await phone.CloseAsync());

        "Then 'Draft' shows its note under its row"
            .x(async () => await phone.ShouldShowNoteUnderAsync("Draft", "Sketch it first."));

        "When the user taps the note under 'Draft'"
            .x(async () => await phone.TapNoteUnderAsync("Draft"));

        "Then 'Draft' is selected"
            .x(async () => await phone.ShouldSelectAndFocusAsync("Draft"));
    }
}
