using LambdaTale;
using ThoughtTree.Client.Outline;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-013")]
[Trait("ADR", "ADR-033")]
[Trait("ADR", "ADR-064")]
[Collection(SharedBrowser.Name)]
public sealed class CollapsingScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_71_D_201_Tapping_the_arrow_of_a_line_hides_its_children_and_shows_how_many_are_directly_inside()
    {
        Phone phone = default!;

        "Given the app open on a phone with 'Ideas' and its children 'Draft' and 'Sketch' after the tutorial"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas", "  Draft", "  Sketch");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps the arrow of 'Ideas'"
            .x(async () => await phone.TapArrowOfAsync("Ideas"));

        "Then the children of 'Ideas' are hidden and '+2' shows after its title"
            .x(async () =>
            {
                await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas"));
                await phone.ShouldShowInsideCountAsync("Ideas", "+2");
            });

        "And the arrow of 'Ideas' offers Expand and the line is announced as collapsed"
            .x(async () =>
            {
                await phone.ShouldOfferArrowAsync("Ideas", OutlineTexts.Expand);
                await phone.ShouldAnnounceCollapsedAsync("Ideas");
            });
    }

    [Scenario]
    public void D_71_A_line_without_children_shows_a_dot_and_no_arrow()
    {
        Phone phone = default!;

        "Given the app open on a phone"
            .x(async () => phone = await Phone.OpenAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "When the user adds the line 'Ideas'"
            .x(async () => await phone.WriteAsync("Ideas"));

        "Then 'Ideas' shows a dot and no arrow"
            .x(async () => await phone.ShouldShowDotAndNoArrowAsync("Ideas"));
    }

    [Scenario]
    public void D_201_Open_closed_and_childless_lines_show_marks_of_one_size()
    {
        Phone phone = default!;

        "Given the app open on a phone with 'Ideas' and its child 'Draft', and 'Notes' and its child 'Page'"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas", "  Draft", "Notes", "  Page");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps the arrow of 'Notes'"
            .x(async () => await phone.TapArrowOfAsync("Notes"));

        "Then the open 'Ideas', the closed 'Notes' and the childless 'Draft' show marks of the same size"
            .x(async () => await phone.ShouldShowMarksOfOneSizeAsync("Ideas", "Notes", "Draft"));
    }

    [Scenario]
    public void D_201_The_marks_of_open_closed_and_childless_lines_take_a_column_of_the_mark_column_width()
    {
        Phone phone = default!;

        "Given the app open on a phone with 'Ideas' and its child 'Draft', and 'Notes' and its child 'Page'"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas", "  Draft", "Notes", "  Page");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps the arrow of 'Notes'"
            .x(async () => await phone.TapArrowOfAsync("Notes"));

        "Then the marks of the open 'Ideas', the closed 'Notes' and the childless 'Draft' each take a column of the mark column width"
            .x(async () =>
            {
                await phone.ShouldShowMarkColumnOfItsTokenWidthAsync("Ideas");
                await phone.ShouldShowMarkColumnOfItsTokenWidthAsync("Notes");
                await phone.ShouldShowMarkColumnOfItsTokenWidthAsync("Draft");
            });
    }

    [Scenario]
    public void D_201_ADR_033_The_arrow_can_be_tapped_over_the_full_height_of_its_row_and_at_least_24_pixels_wide()
    {
        Phone phone = default!;

        "Given the app open on a phone"
            .x(async () => phone = await Phone.OpenAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "When the user adds a line with a title over two lines and the child 'Draft'"
            .x(async () => await phone.WriteAsync(ExampleTitles.FourLinesLong, "  Draft"));

        "Then the arrow of that line can be tapped over the full height of its row and at least 24 pixels wide"
            .x(async () => await phone.ShouldOfferArrowTapAreaOverTheFullRowAsync(ExampleTitles.FourLinesLong));
    }

    [Scenario]
    public void D_71_D_201_On_a_one_line_title_the_count_follows_the_title_directly()
    {
        Phone phone = default!;

        "Given the app open on a phone set to English with 'Ideas' and its child 'Draft'"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser, "en-US");
                await phone.WriteAsync("Ideas", "  Draft");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps the arrow of that line"
            .x(async () => await phone.TapArrowOfAsync("Ideas"));

        "Then '+1' follows the one-line title directly"
            .x(async () =>
            {
                await phone.ShouldShowTitleOnLinesAsync("Ideas", 1);
                await phone.ShouldShowInsideCountRightAfterTheTitleAsync("Ideas");
            });
    }

    [Scenario]
    public void D_71_D_201_On_a_one_line_title_on_a_German_phone_the_count_follows_the_title_directly()
    {
        Phone phone = default!;
        const string line = "1 👋 Willkommen";

        "Given the app open on a phone set to German with the tutorial lesson '1 👋 Willkommen'"
            .x(async () => phone = await Phone.OpenAsync(browser, "de-DE"))
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps the arrow of that line"
            .x(async () => await phone.TapArrowOfAsync(line));

        "Then the count follows the one-line title directly"
            .x(async () =>
            {
                await phone.ShouldShowTitleOnLinesAsync(line, 1);
                await phone.ShouldShowInsideCountRightAfterTheTitleAsync(line);
            });
    }

    [Scenario]
    public void D_71_D_201_On_a_two_line_title_the_count_sits_at_the_end_of_the_row()
    {
        Phone phone = default!;

        "Given the app open on a phone set to English with a line of a long title and its child 'Draft'"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser, "en-US");
                await phone.WriteAsync(ExampleTitles.FourLinesLong, "  Draft");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps the arrow of that line"
            .x(async () => await phone.TapArrowOfAsync(ExampleTitles.FourLinesLong));

        "Then the title shows on two lines and '+1' sits at the end of the row"
            .x(async () =>
            {
                await phone.ShouldShowTitleOnLinesAsync(ExampleTitles.FourLinesLong, 2);
                await phone.ShouldShowInsideCountAtTheEndOfTheRowAsync(ExampleTitles.FourLinesLong);
            });
    }

    [Scenario]
    public void D_71_D_201_On_a_two_line_title_on_a_German_phone_the_count_sits_at_the_end_of_the_row()
    {
        Phone phone = default!;
        const string line = "Dieser Baum erklärt sich selbst. Probier alles darin aus.";

        "Given the app open on a phone set to German with the tutorial line 'Dieser Baum erklärt sich selbst'"
            .x(async () => phone = await Phone.OpenAsync(browser, "de-DE"))
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps the arrow of that line"
            .x(async () => await phone.TapArrowOfAsync(line));

        "Then the title shows on two lines and the count sits at the end of the row"
            .x(async () =>
            {
                await phone.ShouldShowTitleOnLinesAsync(line, 2);
                await phone.ShouldShowInsideCountAtTheEndOfTheRowAsync(line);
            });
    }

    [Scenario]
    public void D_201_The_dot_of_a_line_without_children_is_drawn_in_the_leaf_mark_colour()
    {
        Phone phone = default!;

        "Given the app open on a phone"
            .x(async () => phone = await Phone.OpenAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "When the user adds the line 'Ideas'"
            .x(async () => await phone.WriteAsync("Ideas"));

        "Then the dot of 'Ideas' is drawn in the light colour for lines without children"
            .x(async () => await phone.ShouldDrawMarkInTheLeafColourAsync("Ideas"));
    }

    [Scenario]
    public void D_201_ADR_033_Left_collapses_the_selected_line_and_Right_expands_it_again()
    {
        Phone phone = default!;

        "Given the app open on a phone with 'Ideas' and its child 'Draft', and 'Ideas' selected"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas", "  Draft");
                await phone.TapAsync("Ideas");
                await phone.WaitUntilSelectedAsync("Ideas");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses the left arrow key"
            .x(async () => await phone.PressAsync("ArrowLeft"));

        "Then 'Draft' is hidden and 'Ideas' stays selected"
            .x(async () =>
            {
                await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas"));
                await phone.ShouldSelectAndFocusAsync("Ideas");
            });

        "When the user presses the right arrow key"
            .x(async () => await phone.PressAsync("ArrowRight"));

        "Then 'Draft' shows again and 'Ideas' is announced as expanded"
            .x(async () =>
            {
                await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas\n  - Draft"));
                await phone.ShouldAnnounceExpandedAsync("Ideas");
            });
    }

    [Scenario]
    public void D_201_Tapping_an_arrow_while_a_title_is_edited_saves_the_title_first()
    {
        Phone phone = default!;

        "Given the app open on a phone with 'Ideas' and its child 'Draft', and 'Reading' being edited as 'Reading list'"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas", "  Draft", "Reading");
                await phone.TapAsync("Ideas");
                await phone.EditAsync("Reading");
                await phone.TypeAsync(" list");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps the arrow of 'Ideas'"
            .x(async () => await phone.TapArrowOfAsync("Ideas"));

        "Then 'Reading list' is saved and 'Ideas' is collapsed"
            .x(async () =>
            {
                await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas\n- Reading list"));
                await phone.ShouldShowInsideCountAsync("Ideas", "+1");
            });
    }
}
