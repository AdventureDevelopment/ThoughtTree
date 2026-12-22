using LambdaTale;
using ThoughtTree.Client.Outline;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Focus;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-033")]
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
                await phone.Note.ShouldShowTheNoteAsync("First thoughts");
                await phone.Focus.ShouldHaveTheKeyboardOnBackWithoutRingAsync();
            });
    }

    [Scenario]
    public void D_61_While_writing_the_markers_show_only_on_the_line_with_the_cursor()
    {
        Phone phone = default!;

        "Given the app open on a phone with Focus on 'Ideas'"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.Focus.FocusOnAsync("Ideas");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user types two lines with bold words, the cursor staying on the second"
            .x(async () =>
            {
                await phone.TypeAsync("Keep **this**");
                await phone.PressAsync("Enter");
                await phone.TypeAsync("and **that**");
            });

        "Then the first line shows 'Keep this' without markers and the second its markers faintly"
            .x(async () => await phone.Note.ShouldShowTheWrittenLinesAsync("Keep this", "and **that**"));
    }

    [Scenario]
    public void D_196_Tab_from_the_title_reaches_the_note_and_starts_writing_it()
    {
        Phone phone = default!;

        "Given the app open on a tablet with a hardware keyboard with Focus on 'Ideas' whose note says 'First' and is read, with the keyboard on the title"
            .x(async () =>
            {
                phone = await Phone.OpenTabletWithAHardwareKeyboardAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.Focus.FocusOnAsync("Ideas");
                await phone.TypeAsync("First");
                await phone.PressAsync("Escape");
                await phone.Focus.TapFocusTitleAsync();
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses Tab and types ' thoughts'"
            .x(async () =>
            {
                await phone.PressAsync("Tab");
                await phone.TypeAsync(" thoughts");
            });

        "Then the note is written, shown to screen readers, with ' thoughts' at its end"
            .x(async () =>
            {
                await phone.Note.ShouldWriteTheNoteAsync("First thoughts");
                await phone.Note.ShouldShowTheEditorToScreenReadersAsync();
            });
    }

    [Scenario]
    public void D_152_On_a_phone_the_note_toolbar_never_shows_at_the_top_when_writing_starts()
    {
        Phone phone = default!;

        "Given the app open on a phone with Focus on 'Ideas', its note left, and the note toolbar watched"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.Focus.FocusOnAsync("Ideas");
                await phone.PressAsync("Escape");
                await phone.WaitUntilNoHardwareKeyboardIsAssumedAsync();
                await phone.Note.WatchTheToolbarAsync();
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps into the note and the on-screen keyboard slides in"
            .x(async () => await phone.TapIntoTheNoteAndOpenTheOnScreenKeyboardAsync());

        "Then the note toolbar never showed at the top of the page"
            .x(async () => await phone.Note.ShouldNeverHaveShownTheToolbarAtTheTopAsync());
    }

    [Scenario]
    public void D_152_On_a_phone_the_note_toolbar_never_shows_at_the_top_when_writing_ends()
    {
        Phone phone = default!;

        "Given the app open on a phone with Focus on 'Ideas', writing its note with the on-screen keyboard, and the note toolbar watched"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.Focus.FocusOnAsync("Ideas");
                await phone.OpenTheOnScreenKeyboardAsync();
                await phone.Note.WatchTheToolbarAsync();
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user leaves the note by tapping the empty top of the page while the keyboard is still open"
            .x(async () => await phone.Focus.TapTheEmptyTopOfThePageAsync());

        "Then the note toolbar never showed at the top of the page"
            .x(async () => await phone.Note.ShouldNeverHaveShownTheToolbarAtTheTopAsync());
    }
}
