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
                await phone.Focus.ShouldWriteTheNoteAsync("");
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
}
