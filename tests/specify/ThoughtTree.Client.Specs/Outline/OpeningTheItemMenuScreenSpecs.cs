using LambdaTale;
using ThoughtTree.Client.Outline;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-033")]
[Trait("ADR", "ADR-064")]
[Trait("ADR", "ADR-072")]
[Collection(SharedBrowser.Name)]
public sealed class OpeningTheItemMenuScreenSpecs(BrowserFixture browser)
{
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
                await phone.Focus.ShouldShowItemMenuWithTheKeyboardOnFocusAsync();
                await phone.Focus.ShouldShowARingOnTheFocusEntryAsync();
            });

        "When the user presses Escape"
            .x(async () => await phone.PressAsync("Escape"));

        "Then the item menu is closed and 'Ideas' has the focus again"
            .x(async () =>
            {
                await phone.Focus.ShouldShowItemMenuClosedAsync();
                await phone.ShouldSelectAndFocusAsync("Ideas");
            });

        "When the user presses Shift+F10 and Enter"
            .x(async () =>
            {
                await phone.PressAsync("Shift+F10");
                await phone.Focus.ShouldShowItemMenuWithTheKeyboardOnFocusAsync();
                await phone.PressAsync("Enter");
            });

        "Then the page shows 'Ideas' with its note being written"
            .x(async () =>
            {
                await phone.Focus.ShouldShowFocusOnAsync("Ideas");
                await phone.Note.ShouldWriteTheNoteAsync("");
            });
    }

    [Scenario]
    public void D_202_Shift_F10_while_editing_a_title_saves_it_and_opens_the_item_menu()
    {
        Phone phone = default!;

        "Given the app open on a phone with 'Ideas' and 'Reading' after the tutorial, 'Ideas' being edited and ' and plans' typed"
            .x(async () => phone = await EditedIdeas.OpenAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses Shift+F10"
            .x(async () => await phone.PressAsync("Shift+F10"));

        "Then the item menu of 'Ideas and plans' shows with the keyboard on Focus"
            .x(async () =>
            {
                await phone.ShouldShowItemAsync("Ideas and plans");
                await phone.Focus.ShouldShowItemMenuWithTheKeyboardOnFocusAsync();
            });
    }

    [Scenario]
    public void D_202_The_context_menu_key_while_editing_a_title_saves_it_and_opens_the_item_menu()
    {
        Phone phone = default!;

        "Given the app open on a phone with 'Ideas' and 'Reading' after the tutorial, 'Ideas' being edited and ' and plans' typed"
            .x(async () => phone = await EditedIdeas.OpenAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses the context menu key"
            .x(async () => await phone.PressAsync("ContextMenu"));

        "Then the item menu of 'Ideas and plans' shows with the keyboard on Focus"
            .x(async () =>
            {
                await phone.ShouldShowItemAsync("Ideas and plans");
                await phone.Focus.ShouldShowItemMenuWithTheKeyboardOnFocusAsync();
            });
    }

    [Scenario]
    public void D_202_Tapping_the_item_menu_button_while_editing_a_title_saves_it_and_opens_the_item_menu()
    {
        Phone phone = default!;

        "Given the app open on a phone with 'Ideas' and 'Reading' after the tutorial, 'Ideas' being edited and ' and plans' typed"
            .x(async () => phone = await EditedIdeas.OpenAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps ⋯ on the row"
            .x(async () => await phone.Focus.TapItemMenuAsync());

        "Then the item menu of 'Ideas and plans' shows"
            .x(async () =>
            {
                await phone.ShouldShowItemAsync("Ideas and plans");
                await phone.Focus.ShouldShowItemMenuWithTheKeyboardOnFocusAsync();
            });
    }

    [Scenario]
    public void D_70_Open_link_in_the_item_menu_opens_the_note_s_link_in_a_new_tab()
    {
        Phone phone = default!;

        "Given the app open on a phone with 'Ideas' selected, whose note links to a web page"
            .x(async () => phone = await OpenWithALinkInTheNoteOfIdeasAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps ⋯"
            .x(async () => await phone.Focus.TapItemMenuAsync());

        "Then Open link opens the note's link in a new tab"
            .x(async () => await phone.Focus.ShouldOpenInANewTabFromTheItemMenuAsync("https://example.org/talk"));
    }

    [Scenario]
    public void D_70_Arrow_Down_moves_from_Focus_to_Open_link_and_Arrow_Up_back()
    {
        Phone phone = default!;

        "Given the app open on a phone with 'Ideas' selected, whose note links to a web page, and its item menu open"
            .x(async () =>
            {
                phone = await OpenWithALinkInTheNoteOfIdeasAsync(browser);
                await phone.PressAsync("Shift+F10");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses Arrow Down"
            .x(async () => await phone.PressAsync("ArrowDown"));

        "Then Open link has the keyboard"
            .x(async () => await phone.Focus.ShouldFocusItemMenuEntryAsync(OutlineTexts.OpenLink));

        "When the user presses Arrow Up"
            .x(async () => await phone.PressAsync("ArrowUp"));

        "Then Focus has the keyboard again"
            .x(async () => await phone.Focus.ShouldFocusItemMenuEntryAsync(OutlineTexts.Focus));
    }

    [Scenario]
    public void D_202_The_arrow_keys_reach_Export_and_Enter_opens_its_sheet()
    {
        Phone phone = default!;

        "Given the app open on a phone with 'Ideas' selected, whose note links to a web page, and its item menu open"
            .x(async () =>
            {
                phone = await OpenWithALinkInTheNoteOfIdeasAsync(browser);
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
            .x(async () => await phone.Focus.ShouldFocusItemMenuEntryAsync(OutlineTexts.Export));

        "When the user presses Enter"
            .x(async () => await phone.PressAsync("Enter"));

        "Then the export sheet has the keyboard"
            .x(async () => await new PhoneExport(phone).ShouldShowTheSheetWithTheKeyboardAsync());
    }

    private static async Task<Phone> OpenWithALinkInTheNoteOfIdeasAsync(BrowserFixture browser)
    {
        var phone = await Phone.OpenAsync(browser);
        await phone.WriteAsync("Ideas");
        await phone.Focus.FocusOnAsync("Ideas");
        await phone.TypeAsync("Slides: [the talk](https://example.org/talk)");
        await phone.TapControlAsync(OutlineTexts.Back);
        await phone.SelectAsync("Ideas");
        return phone;
    }
}
