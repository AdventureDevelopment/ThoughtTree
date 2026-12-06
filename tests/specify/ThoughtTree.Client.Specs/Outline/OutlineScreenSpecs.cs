using LambdaTale;
using ThoughtTree.Client.Outline;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-064")]
[Collection(SharedBrowser.Name)]
public sealed class OutlineScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_95_D_93_Adding_here_after_the_tutorial_opens_a_line_and_Enter_starts_the_next()
    {
        Phone phone = default!;

        "Given the app open on a phone with the tutorial"
            .x(async () => phone = await Phone.OpenAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps Add here, types 'Ideas', presses Enter and types 'Reading'"
            .x(async () => await phone.TypeLinesAsync("Ideas", "Reading"));

        "Then 'Ideas' is an item after the tutorial and 'Reading' is being typed below it"
            .x(async () => await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas\n- Reading|")));

        "When the user taps Done"
            .x(async () => await phone.TapControlAsync(OutlineTexts.Done));

        "Then the tree shows both items and the bottom bar offers Add here"
            .x(async () =>
            {
                await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas\n- Reading"));
                await phone.ShouldOfferAsync(OutlineTexts.AddHere);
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

        "When the user presses Tab three times and then Enter"
            .x(async () =>
            {
                await phone.PressAsync("Tab");
                await phone.PressAsync("Tab");
                await phone.PressAsync("Tab");
                await phone.PressAsync("Enter");
            });

        "Then 'Draft' is above 'Ideas' and still being typed"
            .x(async () => await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Draft|\n- Ideas")));
    }

    [Scenario]
    public void D_91_D_94_A_second_tap_opens_the_title_and_Escape_brings_back_the_previous_title()
    {
        Phone phone = default!;

        "Given the app open on a phone with the tutorial and the items 'Ideas' and 'Reading'"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas", "Reading");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps 'Ideas' twice and types ' and plans'"
            .x(async () =>
            {
                await phone.TapAsync("Ideas");
                await phone.TapAsync("Ideas");
                await phone.TypeAsync(" and plans");
            });

        "Then the title of 'Ideas' is being edited"
            .x(async () => await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas and plans|\n- Reading")));

        "When the user presses Escape"
            .x(async () => await phone.PressAsync("Escape"));

        "Then the item is called 'Ideas' again"
            .x(async () => await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas\n- Reading")));
    }

    [Scenario]
    public void D_54_D_75_The_editing_toolbar_indents_and_moves_the_line()
    {
        Phone phone = default!;

        "Given the app open on a phone with the tutorial and the items 'Ideas', 'Reading' and 'Travel', with 'Travel' being typed"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.TypeLinesAsync("Ideas", "Reading", "Travel");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps Move up and then Indent"
            .x(async () =>
            {
                await phone.TapControlAsync(OutlineTexts.MoveUp);
                await phone.TapControlAsync(OutlineTexts.Indent);
            });

        "Then 'Travel' is nested under 'Ideas' and still being typed"
            .x(async () => await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas\n  - Travel|\n- Reading")));

        "When the user taps Outdent and Move down"
            .x(async () =>
            {
                await phone.TapControlAsync(OutlineTexts.Outdent);
                await phone.TapControlAsync(OutlineTexts.MoveDown);
            });

        "Then 'Travel' is last again"
            .x(async () => await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas\n- Reading\n- Travel|")));
    }

    [Scenario]
    public void D_54_D_91_The_edited_line_is_a_tinted_row_with_the_caret_in_the_accent_colour_and_no_box_around_the_title()
    {
        Phone phone = default!;

        "Given the app open on a phone with the tutorial and the items 'Ideas' and 'Reading'"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas", "Reading");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps 'Ideas' twice"
            .x(async () =>
            {
                await phone.TapAsync("Ideas");
                await phone.TapAsync("Ideas");
            });

        "Then the title of 'Ideas' is being edited"
            .x(async () => await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas|\n- Reading")));

        "And its line is tinted, with the caret in the accent colour and no box around the title"
            .x(async () => await phone.EditedLineShouldBeTintedWithTheAccentCaretAsync());

        "And its title takes one line"
            .x(async () => await phone.TitleShouldTakeLinesAsync("Ideas", 1));
    }

    [Scenario]
    public void D_54_A_long_title_shows_two_lines_at_most_also_while_it_is_edited()
    {
        Phone phone = default!;

        "Given the app open on a phone with the tutorial, an item with a title of four lines' length and the item 'Reading'"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync(ExampleTitles.FourLinesLong, "Reading");
            })
            .Teardown(async () => await phone.CloseAsync());

        "Then its title takes two lines"
            .x(async () => await phone.TitleShouldTakeLinesAsync(ExampleTitles.FourLinesLong, 2));

        "When the user taps it twice"
            .x(async () =>
            {
                await phone.TapAsync(ExampleTitles.FourLinesLong);
                await phone.TapAsync(ExampleTitles.FourLinesLong);
            });

        "Then its whole title is being edited"
            .x(async () => await phone.ShouldShowAsync(Texts.TutorialFollowedBy($"- {ExampleTitles.FourLinesLong}|\n- Reading")));

        "And it still takes two lines"
            .x(async () => await phone.TitleShouldTakeLinesAsync(ExampleTitles.FourLinesLong, 2));
    }

    [Scenario]
    public void D_93_Enter_at_the_end_of_a_long_title_starts_the_next_line_and_adds_no_line_break()
    {
        Phone phone = default!;

        "Given the app open on a phone with the tutorial"
            .x(async () => phone = await Phone.OpenAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps Add here, types a title of four lines' length, presses Enter and types 'Reading'"
            .x(async () => await phone.TypeLinesAsync(ExampleTitles.FourLinesLong, "Reading"));

        "Then the long title is an item of its own and 'Reading' is being typed below it, both without a line break"
            .x(async () =>
            {
                await phone.ShouldShowAsync(Texts.TutorialFollowedBy($"- {ExampleTitles.FourLinesLong}\n- Reading|"));
                await phone.TitlesShouldHaveNoLineBreakAsync();
            });
    }

    [Scenario]
    public void D_91_D_93_Enter_after_editing_a_line_leaves_only_the_new_line_marked_as_selected()
    {
        Phone phone = default!;

        "Given the app open on a phone with the tutorial and the items 'Ideas' and 'Reading', with 'Ideas' being edited"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas", "Reading");
                await phone.TapAsync("Ideas");
                await phone.TapAsync("Ideas");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses Enter and types 'Draft'"
            .x(async () =>
            {
                await phone.PressAsync("Enter");
                await phone.TypeAsync("Draft");
            });

        "Then 'Draft' is being edited below 'Ideas'"
            .x(async () => await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas\n- Draft|\n- Reading")));

        "And only the line of 'Draft' is marked and tinted as selected"
            .x(async () => await phone.ShouldMarkOnlyAsSelectedAsync("Draft"));
    }

    [Scenario]
    public void D_52_D_33_A_selected_nested_line_is_tinted_with_its_divider_across_the_full_width()
    {
        Phone phone = default!;

        "Given the app open on a phone with the tutorial, the item 'Ideas' with the child 'Draft' and the item 'Reading'"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas", "  Draft", "Reading");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps 'Draft'"
            .x(async () => await phone.TapAsync("Draft"));

        "Then 'Draft' is selected"
            .x(async () => await phone.ShouldSelectAndFocusAsync("Draft"));

        "And its line, divider and tint span the full width of the outline"
            .x(async () => await phone.LineShouldSpanTheOutlineTintedAsync("Draft"));
    }
}
