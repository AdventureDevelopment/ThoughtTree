using LambdaTale;
using ThoughtTree.Client.Outline;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-033")]
[Trait("ADR", "ADR-064")]
[Collection(SharedBrowser.Name)]
public sealed class KeyboardNavigationScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    public void ADR_033_After_the_start_the_first_Tab_gives_the_focus_to_the_first_line_of_the_tree()
    {
        Phone phone = default!;

        "Given the app just started on a phone with the tutorial"
            .x(async () => phone = await Phone.OpenAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses Tab"
            .x(async () => await phone.PressAsync("Tab"));

        "Then the first line of the tree holds the focus"
            .x(async () => await phone.ShouldFocusLineAsync(Texts.TutorialFirstLine));
    }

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
                await phone.WaitUntilSelectedAsync("Ideas");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses the down arrow"
            .x(async () => await phone.PressAsync("ArrowDown"));

        "Then 'Reading' is the selected item of the tree and holds the focus"
            .x(async () => await phone.ShouldSelectAndFocusAsync("Reading"));
    }

    [Scenario]
    public void ADR_033_Arrow_up_selects_the_line_above_and_moves_the_focus_to_it()
    {
        Phone phone = default!;

        "Given the app open on a phone with the tutorial and the items 'Ideas' and 'Reading', with 'Reading' selected"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas", "Reading");
                await phone.WaitUntilSelectedAsync("Reading");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses the up arrow"
            .x(async () => await phone.PressAsync("ArrowUp"));

        "Then 'Ideas' is the selected item of the tree and holds the focus"
            .x(async () => await phone.ShouldSelectAndFocusAsync("Ideas"));
    }

    [Scenario]
    public void ADR_033_Arrow_right_on_an_open_line_selects_its_first_child()
    {
        Phone phone = default!;

        "Given the app open on a phone with the tutorial and the item 'Ideas' with the child 'Draft', with 'Ideas' selected"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas", "  Draft");
                await phone.TapAsync("Ideas");
                await phone.WaitUntilSelectedAsync("Ideas");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses the right arrow"
            .x(async () => await phone.PressAsync("ArrowRight"));

        "Then 'Draft' is the selected item of the tree and holds the focus"
            .x(async () => await phone.ShouldSelectAndFocusAsync("Draft"));
    }

    [Scenario]
    public void ADR_033_Arrow_left_on_a_line_without_children_selects_its_parent()
    {
        Phone phone = default!;

        "Given the app open on a phone with the tutorial and the item 'Ideas' with the child 'Draft', with 'Draft' selected"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas", "  Draft");
                await phone.WaitUntilSelectedAsync("Draft");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses the left arrow"
            .x(async () => await phone.PressAsync("ArrowLeft"));

        "Then 'Ideas' is the selected item of the tree and holds the focus"
            .x(async () => await phone.ShouldSelectAndFocusAsync("Ideas"));
    }

    [Scenario]
    public void D_91_Enter_on_a_selected_line_opens_its_title_for_editing_with_the_caret_at_the_end()
    {
        Phone phone = default!;

        "Given the app open on a phone with the tutorial and the items 'Ideas' and 'Reading', with 'Ideas' selected"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas", "Reading");
                await phone.TapAsync("Ideas");
                await phone.WaitUntilSelectedAsync("Ideas");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses Enter and types ' later'"
            .x(async () =>
            {
                await phone.PressAsync("Enter");
                await phone.ShouldFocusTitleFieldAsync("Ideas");
                await phone.TypeAsync(" later");
            });

        "Then 'Ideas later' is being edited and no new line was added"
            .x(async () => await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas later|\n- Reading")));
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
                await phone.WaitUntilSelectedAsync("Ideas");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses the down arrow"
            .x(async () => await phone.PressAsync("ArrowDown"));

        "Then the line of 'Reading' shows only its tint, with no border around it"
            .x(async () => await phone.ShouldMarkSelectedLineOnlyByItsTintAsync("Reading"));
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

    [Scenario]
    public void D_196_D_94_Shift_Tab_from_the_title_field_saves_the_line_and_gives_the_focus_to_it()
    {
        Phone phone = default!;

        "Given the app open on a phone with the tutorial and the item 'Ideas' being edited as 'Ideas and plans'"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.TapAsync("Ideas");
                await phone.TypeAsync(" and plans");
                await phone.WaitUntilShownAsync(Texts.TutorialFollowedBy("- Ideas and plans|"));
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses Shift+Tab"
            .x(async () => await phone.PressAsync("Shift+Tab"));

        "Then the item is called 'Ideas and plans', is selected and holds the focus"
            .x(async () =>
            {
                await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas and plans"));
                await phone.ShouldSelectAndFocusAsync("Ideas and plans");
            });
    }

    [Scenario]
    public void D_196_Tab_from_the_title_field_reaches_the_editing_toolbar_and_Shift_Tab_comes_back()
    {
        Phone phone = default!;

        "Given the app open on a phone with the tutorial, the item 'Ideas' and a new line typed 'Draft' below it"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.TypeLinesAsync("Ideas", "Draft");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses Tab"
            .x(async () => await phone.PressAsync("Tab"));

        "Then Outdent of the editing toolbar holds the focus and 'Draft' is still being typed"
            .x(async () =>
            {
                await phone.ShouldFocusControlAsync(OutlineTexts.Outdent);
                await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas\n- Draft|"));
            });

        "When the user presses Shift+Tab"
            .x(async () => await phone.PressAsync("Shift+Tab"));

        "Then the title field of 'Draft' holds the focus again"
            .x(async () => await phone.ShouldFocusTitleFieldAsync("Draft"));
    }

    [Scenario]
    public void D_196_Move_up_of_the_editing_toolbar_moves_the_line_by_keyboard()
    {
        Phone phone = default!;

        "Given the app open on a phone with the tutorial, the item 'Ideas' and a new line typed 'Draft' below it"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.TypeLinesAsync("Ideas", "Draft");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user tabs to Move up and presses Enter"
            .x(async () =>
            {
                await phone.TabToControlAsync(OutlineTexts.MoveUp);
                await phone.PressAsync("Enter");
            });

        "Then 'Draft' is above 'Ideas' and still being typed"
            .x(async () => await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Draft|\n- Ideas")));
    }
}
