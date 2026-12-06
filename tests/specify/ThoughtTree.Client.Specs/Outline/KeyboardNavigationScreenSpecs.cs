using LambdaTale;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-033")]
[Trait("ADR", "ADR-064")]
[Collection(SharedBrowser.Name)]
public sealed class KeyboardNavigationScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    public void ADR_033_Arrow_down_selects_the_next_line_of_the_tree_and_moves_the_focus_to_it()
    {
        Phone phone = default!;

        "Given the app open on a phone with the tutorial and the items 'Ideas' and 'Reading', with 'Ideas' selected"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas", "Reading");
                await phone.TapAsync("Ideas");
                await phone.ShouldSelectAndFocusAsync("Ideas");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses the down arrow"
            .x(async () => await phone.PressAsync("ArrowDown"));

        "Then 'Reading' is the selected item of the tree and holds the focus"
            .x(async () => await phone.ShouldSelectAndFocusAsync("Reading"));
    }

    [Scenario]
    public void D_91_A_line_selected_by_keyboard_shows_only_its_tint_and_no_border()
    {
        Phone phone = default!;

        "Given the app open on a phone with the tutorial and the items 'Ideas' and 'Reading', with 'Ideas' selected"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas", "Reading");
                await phone.TapAsync("Ideas");
                await phone.ShouldSelectAndFocusAsync("Ideas");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses the down arrow"
            .x(async () => await phone.PressAsync("ArrowDown"));

        "Then the line of 'Reading' shows only its tint, with no border around it"
            .x(async () => await phone.SelectedLineShouldShowOnlyItsTintAsync("Reading"));
    }

    [Scenario]
    public void D_94_ADR_033_Escape_gives_the_focus_back_to_the_line_that_was_edited()
    {
        Phone phone = default!;

        "Given the app open on a phone with the tutorial and the item 'Ideas' being edited"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.TapAsync("Ideas");
                await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas|"));
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses Escape"
            .x(async () => await phone.PressAsync("Escape"));

        "Then 'Ideas' is selected and holds the focus"
            .x(async () => await phone.ShouldSelectAndFocusAsync("Ideas"));
    }
}
