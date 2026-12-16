using LambdaTale;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Focus;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-033")]
[Trait("ADR", "ADR-064")]
[Collection(SharedBrowser.Name)]
public sealed class FormattingTheNoteScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_152_Ctrl_B_and_Ctrl_I_format_the_selected_words_and_the_toolbar_shows_them_pressed()
    {
        Phone phone = default!;

        "Given the app open on a phone with Focus on 'Ideas' and 'We keep what we connect' typed in its note"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.Focus.FocusOnAsync("Ideas");
                await phone.TypeAsync("We keep what we connect");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user selects 'connect' with Shift and the arrow key and presses Ctrl+B"
            .x(async () =>
            {
                await phone.Focus.SelectBackAsync("connect".Length);
                await phone.PressAsync("Control+b");
            });

        "Then 'connect' stands between bold markers and B shows as pressed"
            .x(async () =>
            {
                await phone.Focus.ShouldWriteTheNoteAsync("We keep what we **connect**");
                await phone.Focus.ShouldShowToolPressedAsync(FormattingCommand.Bold);
            });

        "When the user presses Ctrl+I"
            .x(async () => await phone.PressAsync("Control+i"));

        "Then 'connect' is also italic"
            .x(async () => await phone.Focus.ShouldWriteTheNoteAsync("We keep what we ***connect***"));
    }

    [Scenario]
    public void D_152_Ctrl_K_turns_the_selected_words_into_a_web_link()
    {
        Phone phone = default!;

        "Given the app open on a phone with Focus on 'Ideas' and 'See the talk' typed in its note"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.Focus.FocusOnAsync("Ideas");
                await phone.TypeAsync("See the talk");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user selects 'the talk', presses Ctrl+K and types an address"
            .x(async () =>
            {
                await phone.Focus.SelectBackAsync("the talk".Length);
                await phone.PressAsync("Control+k");
                await phone.TypeAsync("https://example.org");
            });

        "Then the words link to the typed address"
            .x(async () => await phone.Focus.ShouldWriteTheNoteAsync("See [the talk](https://example.org)"));
    }

    [Scenario]
    public void D_152_Ctrl_K_on_a_selected_address_makes_a_link_whose_address_stays_visible_off_the_cursor_line()
    {
        Phone phone = default!;

        "Given the app open on a phone with Focus on 'Ideas' and 'https://example.org' typed in its note"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.Focus.FocusOnAsync("Ideas");
                await phone.TypeAsync("https://example.org");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user selects the address and presses Ctrl+K"
            .x(async () =>
            {
                await phone.Focus.SelectBackAsync("https://example.org".Length);
                await phone.PressAsync("Control+k");
            });

        "Then the address is the link's address"
            .x(async () => await phone.Focus.ShouldWriteTheNoteAsync("[](https://example.org)"));

        "When the user goes to the line's end, presses Enter and types 'Next'"
            .x(async () =>
            {
                await phone.PressAsync("End");
                await phone.PressAsync("Enter");
                await phone.TypeAsync("Next");
            });

        "Then the link line still shows its address"
            .x(async () => await phone.Focus.ShouldShowTheWrittenLinesAsync("https://example.org", "Next"));
    }

    [Scenario]
    public void D_152_Ctrl_close_bracket_and_Ctrl_open_bracket_indent_and_outdent_a_list_line()
    {
        Phone phone = default!;

        "Given the app open on a phone with Focus on 'Ideas' and the list '- Own words' and '- Out loud' typed in its note"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.Focus.FocusOnAsync("Ideas");
                await phone.TypeAsync("- Own words");
                await phone.PressAsync("Enter");
                await phone.TypeAsync("Out loud");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses Ctrl+]"
            .x(async () => await phone.PressAsync("Control+BracketRight"));

        "Then 'Out loud' is nested under 'Own words'"
            .x(async () => await phone.Focus.ShouldWriteTheNoteAsync("- Own words\n  - Out loud"));

        "When the user presses Ctrl+["
            .x(async () => await phone.PressAsync("Control+BracketLeft"));

        "Then 'Out loud' is back on the first level"
            .x(async () => await phone.Focus.ShouldWriteTheNoteAsync("- Own words\n- Out loud"));
    }

    [Scenario]
    public void D_152_Ctrl_Z_undoes_typing_in_the_note_and_Ctrl_Y_and_Ctrl_Shift_Z_redo_it()
    {
        Phone phone = default!;

        "Given the app open on a phone with Focus on 'Ideas', 'First' typed in its note and Ctrl+B pressed after it"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.Focus.FocusOnAsync("Ideas");
                await phone.TypeAsync("First");
                await phone.PressAsync("Control+b");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses Ctrl+Z"
            .x(async () => await phone.PressAsync("Control+z"));

        "Then the bold markers are gone and the note keeps 'First'"
            .x(async () => await phone.Focus.ShouldWriteTheNoteAsync("First"));

        "When the user presses Ctrl+Y"
            .x(async () => await phone.PressAsync("Control+y"));

        "Then the markers are back"
            .x(async () => await phone.Focus.ShouldWriteTheNoteAsync("First****"));

        "When the user presses Ctrl+Z and then Ctrl+Shift+Z"
            .x(async () =>
            {
                await phone.PressAsync("Control+z");
                await phone.PressAsync("Control+Shift+KeyZ");
            });

        "Then the markers are back again and the item 'Ideas' is still there"
            .x(async () =>
            {
                await phone.Focus.ShouldWriteTheNoteAsync("First****");
                await phone.Focus.ShouldShowFocusOnAsync("Ideas");
            });
    }

    [Scenario]
    public void D_196_Tab_moves_the_keyboard_focus_out_of_the_note()
    {
        Phone phone = default!;

        "Given the app open on a phone with Focus on 'Ideas' and 'First' typed in its note"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.Focus.FocusOnAsync("Ideas");
                await phone.TypeAsync("First");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses Tab"
            .x(async () => await phone.PressAsync("Tab"));

        "Then the note keeps 'First' without a tab in it and the keyboard focus has left it"
            .x(async () => await phone.Focus.ShouldShowTheNoteAsync("First"));
    }

    [Scenario]
    public void D_152_Tapping_B_in_the_toolbar_makes_the_selected_words_bold()
    {
        Phone phone = default!;

        "Given the app open on a phone with Focus on 'Ideas', 'Read slowly' in its note and 'slowly' selected"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.Focus.FocusOnAsync("Ideas");
                await phone.TypeAsync("Read slowly");
                await phone.Focus.SelectBackAsync("slowly".Length);
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps B"
            .x(async () => await phone.Focus.TapToolAsync(FormattingCommand.Bold));

        "Then 'slowly' stands between bold markers and the note keeps the keyboard"
            .x(async () => await phone.Focus.ShouldWriteTheNoteAsync("Read **slowly**"));
    }

    [Scenario]
    public void D_152_Decision_8_On_a_phone_the_toolbar_shows_its_second_row_on_demand()
    {
        Phone phone = default!;

        "Given the app open on a phone with Focus on 'Ideas' while writing its note"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.Focus.FocusOnAsync("Ideas");
            })
            .Teardown(async () => await phone.CloseAsync());

        "Then the toolbar shows one row with ▶ More formatting closed, B visible and strikethrough hidden"
            .x(async () => await phone.Focus.ShouldShowTheSecondToolbarRowClosedAsync());

        "When the user taps ▶"
            .x(async () => await phone.Focus.TapMoreFormattingAsync());

        "Then the second row shows with strikethrough, and the button reads as expanded"
            .x(async () => await phone.Focus.ShouldShowTheSecondToolbarRowOpenAsync());
    }

    [Scenario]
    public void D_54_With_the_second_toolbar_row_open_the_capture_button_stays_above_the_toolbar()
    {
        Phone phone = default!;

        "Given the app open on a phone with Focus on 'Ideas' while writing its note with the on-screen keyboard"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.Focus.FocusOnAsync("Ideas");
                await phone.OpenTheOnScreenKeyboardAsync();
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps ▶"
            .x(async () => await phone.Focus.TapMoreFormattingAsync());

        "Then the toolbar shows its second row"
            .x(async () => await phone.Focus.ShouldShowTheSecondToolbarRowOpenAsync());

        "And the capture button sits just above both rows, in their corner, covering none of their buttons"
            .x(async () => await phone.Capture.ShouldSitJustAboveTheNoteToolbarInItsCornerAsync());
    }

    [Scenario]
    public void D_54_D_157_On_a_wide_tablet_the_capture_button_sits_just_above_the_note_toolbar_in_its_corner()
    {
        Phone tablet = default!;

        "Given the app open on a wide tablet with Focus on 'Ideas' while writing its note"
            .x(async () =>
            {
                tablet = await Phone.OpenWideTabletAsync(browser);
                await tablet.WriteAsync("Ideas");
                await tablet.Focus.FocusOnAsync("Ideas");
            })
            .Teardown(async () => await tablet.CloseAsync());

        "When the on-screen keyboard opens"
            .x(async () => await tablet.OpenTheOnScreenKeyboardAsync());

        "Then the capture button sits just above the note toolbar, in its corner, covering none of its buttons"
            .x(async () => await tablet.Capture.ShouldSitJustAboveTheNoteToolbarInItsCornerAsync());
    }

    [Scenario]
    public void Decision_8_On_a_tablet_the_toolbar_shows_one_row_aligned_and_centred_with_the_note_column()
    {
        Phone tablet = default!;

        "Given the app open on a tablet"
            .x(async () =>
            {
                tablet = await Phone.OpenTabletAsync(browser);
                await tablet.WriteAsync("Ideas");
            })
            .Teardown(async () => await tablet.CloseAsync());

        "When the user opens Focus on 'Ideas' and writes its note"
            .x(async () => await tablet.Focus.FocusOnAsync("Ideas"));

        "Then the toolbar shows every button in one row without ▶, as wide as the note column and centred with it"
            .x(async () => await tablet.Focus.ShouldShowTheToolbarInOneRowAlignedWithTheNoteAsync());
    }
}
