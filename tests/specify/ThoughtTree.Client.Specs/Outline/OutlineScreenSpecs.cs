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
    public void D_54_D_75_Move_up_and_Indent_of_the_editing_toolbar_nest_the_line_under_the_one_above()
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
    }

    [Scenario]
    public void D_54_D_75_Outdent_and_Move_down_of_the_editing_toolbar_move_the_line_back()
    {
        Phone phone = default!;

        "Given the app open on a phone with the tutorial and the items 'Ideas', 'Reading' and 'Travel', with 'Travel' being typed, moved up and indented under 'Ideas'"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.TypeLinesAsync("Ideas", "Reading", "Travel");
                await phone.TapControlAsync(OutlineTexts.MoveUp);
                await phone.TapControlAsync(OutlineTexts.Indent);
            })
            .Teardown(async () => await phone.CloseAsync());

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
            .x(async () => await phone.EditAsync("Ideas"));

        "Then the title of 'Ideas' is being edited"
            .x(async () => await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas|\n- Reading")));

        "And its line is tinted, with the caret in the accent colour and no box around the title"
            .x(async () => await phone.Rows.ShouldTintTheEditedLineWithTheAccentCaretAsync());

        "And its title takes one line"
            .x(async () => await phone.Rows.ShouldShowTitleOnLinesAsync("Ideas", 1));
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
            .x(async () => await phone.Rows.ShouldShowTitleOnLinesAsync(ExampleTitles.FourLinesLong, 2));

        "When the user taps it twice"
            .x(async () =>
            {
                await phone.TapAsync(ExampleTitles.FourLinesLong);
                await phone.TapAsync(ExampleTitles.FourLinesLong);
            });

        "Then its whole title is being edited"
            .x(async () => await phone.ShouldShowAsync(Texts.TutorialFollowedBy($"- {ExampleTitles.FourLinesLong}|\n- Reading")));

        "And it still takes two lines"
            .x(async () => await phone.Rows.ShouldShowTitleOnLinesAsync(ExampleTitles.FourLinesLong, 2));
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
                await phone.Rows.ShouldShowNoTitleWithLineBreakAsync();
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
                await phone.EditAsync("Ideas");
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
    public void D_198_A_selected_nested_line_is_tinted_with_its_divider_across_the_full_width()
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
            .x(async () => await phone.Rows.ShouldTintLineAcrossTheOutlineAsync("Draft"));
    }

    [Scenario]
    public void D_201_A_child_s_mark_starts_under_the_first_character_of_its_parent_s_title()
    {
        EveryLook screens = default!;

        "When the app starts for the first time on phone and tablet, in light and dark"
            .x(async () => screens = await EveryLook.OpenAsync(browser, Look.ForPullRequests))
            .Teardown(async () => await screens.CloseAsync());

        "Then the mark of the Welcome's first line starts under the first character of the Welcome's title"
            .x(async () => await screens.DoAsync(phone => phone.Marks.ShouldStartChildMarkUnderParentTitleAsync("1 👋 Welcome", "ThoughtTree catches a thought the moment it comes")));
    }

    [Scenario]
    public void D_201_A_child_s_mark_starts_under_the_first_character_of_its_parent_s_title_in_German()
    {
        EveryLook screens = default!;

        "When the app starts for the first time in German on phone and tablet, in light and dark"
            .x(async () => screens = await EveryLook.OpenAsync(browser, Look.InGerman))
            .Teardown(async () => await screens.CloseAsync());

        "Then the mark of the Welcome's first line starts under the first character of the Welcome's title"
            .x(async () => await screens.DoAsync(phone => phone.Marks.ShouldStartChildMarkUnderParentTitleAsync("1 👋 Willkommen", "ThoughtTree fängt einen Gedanken ein, sobald er kommt")));
    }

    [Scenario]
    public void D_42_D_202_A_selected_two_line_title_with_a_note_stays_beside_its_mark_with_the_note_under_it()
    {
        Phone phone = default!;
        const string tryIt = TutorialTitles.TryIt;

        "Given the app open on a phone set to English with the tutorial"
            .x(async () => phone = await Phone.OpenAsync(browser, Locales.English))
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps the try-it item of 'Notes and Focus'"
            .x(async () => await phone.TapAsync(tryIt));

        "Then its title stays beside its mark, on two lines, with the first line of its note under it"
            .x(async () =>
            {
                await phone.Rows.ShouldShowTitleOnLinesAsync(tryIt, 2);
                await phone.Rows.ShouldShowTitleBesideItsMarkAndTheNoteUnderItAsync(tryIt);
            });
    }

    [Scenario]
    public void D_201_The_mark_sits_at_the_first_line_of_a_title_of_one_or_two_lines()
    {
        Phone phone = default!;

        "Given the app open on a phone with a title cut to two lines and 'Reading' after the tutorial"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync(ExampleTitles.FourLinesLong, "Reading");
            })
            .Teardown(async () => await phone.CloseAsync());

        "Then the mark of each is centred on the first line of its title"
            .x(async () =>
            {
                await phone.Rows.ShouldShowTitleOnLinesAsync(ExampleTitles.FourLinesLong, 2);
                await phone.Marks.ShouldCentreMarkOnTheFirstLineOfTitleAsync(ExampleTitles.FourLinesLong);
                await phone.Marks.ShouldCentreMarkOnTheFirstLineOfTitleAsync("Reading");
            });
    }

    [Scenario]
    public void D_202_The_item_menu_button_sits_at_the_first_line_of_a_selected_title_of_two_lines()
    {
        Phone phone = default!;

        "Given the app open on a phone with a title cut to two lines and 'Reading' after the tutorial"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync(ExampleTitles.FourLinesLong, "Reading");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps it"
            .x(async () => await phone.TapAsync(ExampleTitles.FourLinesLong));

        "Then it is selected, with ⋯ centred on the first line of its title"
            .x(async () =>
            {
                await phone.ShouldSelectAndFocusAsync(ExampleTitles.FourLinesLong);
                await phone.Marks.ShouldCentreItemMenuButtonOnTheFirstLineOfTitleAsync(ExampleTitles.FourLinesLong);
            });
    }
}
