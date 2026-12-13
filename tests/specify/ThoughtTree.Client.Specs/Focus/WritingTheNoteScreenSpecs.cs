using LambdaTale;
using ThoughtTree.Client.Outline;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Focus;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-064")]
[Collection(SharedBrowser.Name)]
public sealed class WritingTheNoteScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_202_D_75_Done_ends_writing_the_note_and_moves_the_focus_to_Back()
    {
        Phone phone = default!;

        "Given the app open on a phone with Focus on 'Ideas' after the tutorial and 'First thoughts' typed in its note"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.Focus.FocusOnAsync("Ideas");
                await phone.TypeAsync("First thoughts");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps Done"
            .x(async () => await phone.TapControlAsync(OutlineTexts.Done));

        "Then the note keeps 'First thoughts' without the keyboard focus, the bottom bar is back, and ← Back has the focus without a ring"
            .x(async () =>
            {
                await phone.Focus.ShouldShowTheNoteAsync("First thoughts");
                await phone.Focus.ShouldHaveTheKeyboardOnBackWithoutRingAsync();
            });
    }
}
