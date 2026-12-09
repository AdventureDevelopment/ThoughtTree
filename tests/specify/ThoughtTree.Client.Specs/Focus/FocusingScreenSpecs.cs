using LambdaTale;
using ThoughtTree.Client.Outline;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Focus;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-033")]
[Trait("ADR", "ADR-064")]
[Trait("ADR", "ADR-072")]
[Collection(SharedBrowser.Name)]
public sealed class FocusingScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_167_D_202_Focus_in_the_rows_item_menu_shows_the_item_with_its_note_ready_to_write_and_its_branch()
    {
        Phone phone = default!;

        "Given the app open on a phone with 'Ideas' and its child 'Draft' after the tutorial, and 'Ideas' selected"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas", "  Draft");
                await phone.SelectAsync("Ideas");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps the row's ⋯"
            .x(async () => await phone.TapItemMenuAsync());

        "Then the item menu shows with Focus, without a keyboard focus ring"
            .x(async () =>
            {
                await phone.ShouldShowItemMenuWithTheKeyboardOnFocusAsync();
                await phone.ShouldShowNoRingOnTheFocusEntryAsync();
            });

        "When the user chooses Focus and types 'First thoughts'"
            .x(async () =>
            {
                await phone.ChooseInItemMenuAsync(OutlineTexts.Focus);
                await phone.TypeAsync("First thoughts");
            });

        "Then the page shows 'Ideas' as its title, the note being written, and 'Draft' below"
            .x(async () =>
            {
                await phone.ShouldShowFocusOnAsync("Ideas");
                await phone.ShouldWriteTheNoteAsync("First thoughts");
                await phone.ShouldShowAsync("- Draft");
            });
    }

    [Scenario]
    public void D_202_Alt_Enter_on_the_selected_row_opens_Focus_with_the_caret_at_the_end_of_the_note()
    {
        Phone phone = default!;

        "Given the app open on a phone with 'Ideas' after the tutorial, its note 'First', and 'Ideas' selected again"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.FocusOnAsync("Ideas");
                await phone.TypeAsync("First");
                await phone.GoBackInTheBrowserAsync();
                await phone.ShouldSelectAndFocusAsync("Ideas");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses Alt+Enter and types ' thoughts'"
            .x(async () =>
            {
                await phone.PressAsync("Alt+Enter");
                await phone.TypeAsync(" thoughts");
            });

        "Then the note of 'Ideas' reads 'First thoughts'"
            .x(async () =>
            {
                await phone.ShouldShowFocusOnAsync("Ideas");
                await phone.ShouldWriteTheNoteAsync("First thoughts");
            });
    }

    [Scenario]
    public void D_202_Shift_F10_opens_the_item_menu_and_Escape_closes_it()
    {
        Phone phone = default!;

        "Given the app open on a phone with 'Ideas' after the tutorial and 'Ideas' selected"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.SelectAsync("Ideas");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses Shift+F10"
            .x(async () => await phone.PressAsync("Shift+F10"));

        "Then the item menu shows with Focus and its keyboard focus ring"
            .x(async () =>
            {
                await phone.ShouldShowItemMenuWithTheKeyboardOnFocusAsync();
                await phone.ShouldShowARingOnTheFocusEntryAsync();
            });

        "When the user presses Escape"
            .x(async () => await phone.PressAsync("Escape"));

        "Then the item menu is closed and 'Ideas' has the focus again"
            .x(async () =>
            {
                await phone.ShouldShowItemMenuClosedAsync();
                await phone.ShouldSelectAndFocusAsync("Ideas");
            });

        "When the user presses Shift+F10 and Enter"
            .x(async () =>
            {
                await phone.PressAsync("Shift+F10");
                await phone.ShouldShowItemMenuWithTheKeyboardOnFocusAsync();
                await phone.PressAsync("Enter");
            });

        "Then the page shows 'Ideas' with its note being written"
            .x(async () =>
            {
                await phone.ShouldShowFocusOnAsync("Ideas");
                await phone.ShouldWriteTheNoteAsync("");
            });
    }

    [Scenario]
    public void D_202_D_201_Focus_starts_the_title_and_the_note_at_the_outline_s_title_edge_with_the_branch_one_level_in()
    {
        EveryLook screens = default!;

        "Given the app open on phone and tablet, in light and dark, with 'Ideas' and its child 'Draft' after the tutorial"
            .x(async () =>
            {
                screens = await EveryLook.OpenAsync(browser);
                await screens.DoAsync(phone => phone.WriteAsync("Ideas", "  Draft"));
            })
            .Teardown(async () => await screens.CloseAsync());

        "When the user focuses 'Ideas'"
            .x(async () => await screens.DoAsync(phone => phone.FocusOnAsync("Ideas")));

        "Then the title and the note start above the mark of 'Draft', so 'Draft' sits one level in under the title as in the outline"
            .x(async () => await screens.DoAsync(phone => phone.ShouldStartTitleAndNoteAboveTheMarksOfTheBranchAsync()));
    }

    [Scenario]
    public void D_202_D_201_Focus_starts_the_title_and_the_note_at_the_outline_s_title_edge_on_a_phone_in_landscape()
    {
        Phone phone = default!;

        "Given the app open on a phone in landscape with 'Ideas' and its child 'Draft' after the tutorial"
            .x(async () =>
            {
                phone = await Phone.OpenOnAsync(browser, Devices.NarrowPhoneInLandscape, Locales.English);
                await phone.WriteAsync("Ideas", "  Draft");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user focuses 'Ideas'"
            .x(async () => await phone.FocusOnAsync("Ideas"));

        "Then the title and the note start above the mark of 'Draft', so 'Draft' sits one level in under the title as in the outline"
            .x(async () => await phone.ShouldStartTitleAndNoteAboveTheMarksOfTheBranchAsync());
    }

    [Scenario]
    public void D_100_An_erased_title_shows_Untitled()
    {
        Phone phone = default!;

        "Given the app open on a phone with Focus on 'Ideas' after the tutorial"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.FocusOnAsync("Ideas");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user erases the title"
            .x(async () =>
            {
                await phone.TapFocusTitleAsync();
                await phone.PressAsync("ControlOrMeta+A");
                await phone.PressAsync("Backspace");
            });

        "Then the title shows 'Untitled'"
            .x(async () => await phone.ShouldShowUntitledFocusTitleAsync());
    }

    [Scenario]
    public void D_197_D_202_Focus_on_the_tutorial_s_try_it_line_shows_its_note_ready_to_write()
    {
        Phone phone = default!;
        const string tryIt = "Try it: select this thought, then ⋯ › Focus";

        "Given the app open for the first time on a phone set to English"
            .x(async () => phone = await Phone.OpenAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "When the user chooses ⋯ › Focus on the tutorial's line 'Try it: select this thought, then ⋯ › Focus'"
            .x(async () => await phone.FocusOnAsync(tryIt));

        "Then Focus shows its note, ready to write"
            .x(async () => await phone.ShouldWriteTheNoteAsync(
                "This is the note of this thought.\nWrite on here, or go back:\n- Tap ← at the top left\n- Press Esc, twice while you write\n- Use the back button of your phone or browser"));
    }

    [Scenario]
    public void D_202_Alt_Enter_while_editing_a_title_saves_it_and_opens_Focus()
    {
        Phone phone = default!;

        "Given the app open on a phone with 'Ideas' and 'Reading' after the tutorial, 'Ideas' being edited and ' and plans' typed"
            .x(async () => phone = await this.OpenWhileEditingIdeasAsync())
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses Alt+Enter"
            .x(async () => await phone.PressAsync("Alt+Enter"));

        "Then Focus shows 'Ideas and plans'"
            .x(async () => await phone.ShouldShowFocusOnAsync("Ideas and plans"));
    }

    [Scenario]
    public void D_202_Shift_F10_while_editing_a_title_saves_it_and_opens_the_item_menu()
    {
        Phone phone = default!;

        "Given the app open on a phone with 'Ideas' and 'Reading' after the tutorial, 'Ideas' being edited and ' and plans' typed"
            .x(async () => phone = await this.OpenWhileEditingIdeasAsync())
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses Shift+F10"
            .x(async () => await phone.PressAsync("Shift+F10"));

        "Then the item menu of 'Ideas and plans' shows with the keyboard on Focus"
            .x(async () =>
            {
                await phone.ShouldShowItemAsync("Ideas and plans");
                await phone.ShouldShowItemMenuWithTheKeyboardOnFocusAsync();
            });
    }

    [Scenario]
    public void D_202_The_context_menu_key_while_editing_a_title_saves_it_and_opens_the_item_menu()
    {
        Phone phone = default!;

        "Given the app open on a phone with 'Ideas' and 'Reading' after the tutorial, 'Ideas' being edited and ' and plans' typed"
            .x(async () => phone = await this.OpenWhileEditingIdeasAsync())
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses the context menu key"
            .x(async () => await phone.PressAsync("ContextMenu"));

        "Then the item menu of 'Ideas and plans' shows with the keyboard on Focus"
            .x(async () =>
            {
                await phone.ShouldShowItemAsync("Ideas and plans");
                await phone.ShouldShowItemMenuWithTheKeyboardOnFocusAsync();
            });
    }

    [Scenario]
    public void D_202_Tapping_the_item_menu_button_while_editing_a_title_saves_it_and_opens_the_item_menu()
    {
        Phone phone = default!;

        "Given the app open on a phone with 'Ideas' and 'Reading' after the tutorial, 'Ideas' being edited and ' and plans' typed"
            .x(async () => phone = await this.OpenWhileEditingIdeasAsync())
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps ⋯ on the row"
            .x(async () => await phone.TapItemMenuAsync());

        "Then the item menu of 'Ideas and plans' shows"
            .x(async () =>
            {
                await phone.ShouldShowItemAsync("Ideas and plans");
                await phone.ShouldShowItemMenuWithTheKeyboardOnFocusAsync();
            });
    }

    private async Task<Phone> OpenWhileEditingIdeasAsync()
    {
        var phone = await Phone.OpenAsync(browser);
        await phone.WriteAsync("Ideas", "Reading");
        await phone.EditAsync("Ideas");
        await phone.PressAsync("End");
        await phone.TypeAsync(" and plans");
        return phone;
    }
}
