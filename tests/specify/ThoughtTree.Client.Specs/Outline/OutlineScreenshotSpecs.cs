using LambdaTale;
using ThoughtTree.Client.Outline;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-064")]
[Trait("ADR", "ADR-094")]
[Collection(SharedBrowser.Name)]
public sealed class OutlineScreenshotSpecs(BrowserFixture browser)
{
    private const string TryItWithANote = TutorialTitles.TryIt;

    [Scenario]
    public void D_46_D_69_The_outline_with_the_tutorial_is_saved_as_screenshots_on_phone_and_tablet_in_light_and_dark()
    {
        EveryLook screens = default!;

        "When the app starts for the first time on phone and tablet, in light and dark"
            .x(async () => screens = await EveryLook.OpenAsync(browser))
            .Teardown(async () => await screens.CloseAsync());

        "Then each outline starts with the tutorial's top-level item"
            .x(async () => await screens.DoAsync(phone => phone.ShouldShowFirstItemAsync(Texts.TutorialFirstLine)));

        "And each screen is saved as a screenshot"
            .x(async () => await screens.SaveScreenshotsAsync("outline-tutorial"));
    }

    [Scenario]
    public void D_200_The_bottom_bar_in_German_is_saved_as_screenshots_on_a_phone_in_light_and_dark()
    {
        EveryLook screens = default!;

        "When the app starts for the first time on a phone set to German, in light and dark"
            .x(async () => screens = await EveryLook.OpenAsync(browser, Look.OnPhonesInGerman))
            .Teardown(async () => await screens.CloseAsync());

        "Then each bottom bar offers Add here in German"
            .x(async () => await screens.DoAsync(phone => phone.ShouldOfferAsync(OutlineTexts.AddHere)));

        "And each screen is saved as a screenshot"
            .x(async () => await screens.SaveScreenshotsAsync("bottom-bar-german"));
    }

    [Scenario]
    public void D_200_The_editing_toolbar_in_German_is_saved_as_screenshots_on_a_phone_in_light_and_dark()
    {
        EveryLook screens = default!;

        "Given the app open for the first time on a phone set to German, in light and dark"
            .x(async () => screens = await EveryLook.OpenAsync(browser, Look.OnPhonesInGerman))
            .Teardown(async () => await screens.CloseAsync());

        "When the user taps Add here"
            .x(async () => await screens.DoAsync(phone => phone.TapControlAsync(OutlineTexts.AddHere)));

        "Then each editing toolbar offers Done in German"
            .x(async () => await screens.DoAsync(phone => phone.ShouldOfferAsync(OutlineTexts.Done)));

        "And each screen is saved as a screenshot"
            .x(async () => await screens.SaveScreenshotsAsync("editing-toolbar-german"));
    }

    [Scenario]
    public void D_46_D_91_A_selected_line_is_saved_as_screenshots_on_phone_and_tablet_in_light_and_dark()
    {
        EveryLook screens = default!;

        "Given the app open on phone and tablet, in light and dark, with the items 'Ideas' and 'Reading' after the tutorial"
            .x(async () =>
            {
                screens = await EveryLook.OpenAsync(browser);
                await screens.DoAsync(phone => phone.WriteAsync("Ideas", "Reading"));
            })
            .Teardown(async () => await screens.CloseAsync());

        "When the user taps 'Ideas'"
            .x(async () => await screens.DoAsync(phone => phone.TapAsync("Ideas")));

        "Then 'Ideas' is selected"
            .x(async () => await screens.DoAsync(phone => phone.ShouldSelectAndFocusAsync("Ideas")));

        "And each screen is saved as a screenshot"
            .x(async () => await screens.SaveScreenshotsAsync("outline-selected"));
    }

    [Scenario]
    public void D_46_D_54_A_line_being_edited_with_the_editing_toolbar_is_saved_as_screenshots_on_phone_and_tablet_in_light_and_dark()
    {
        EveryLook screens = default!;

        "Given the app open on phone and tablet, in light and dark, with the items 'Ideas' and 'Reading' after the tutorial"
            .x(async () =>
            {
                screens = await EveryLook.OpenAsync(browser);
                await screens.DoAsync(phone => phone.WriteAsync("Ideas", "Reading"));
            })
            .Teardown(async () => await screens.CloseAsync());

        "When the user taps 'Ideas' twice"
            .x(async () => await screens.DoAsync(phone => phone.EditAsync("Ideas")));

        "Then the title of 'Ideas' is being edited and the editing toolbar offers Done"
            .x(async () => await screens.DoAsync(async phone =>
            {
                await phone.ShouldShowAsync(Texts.TutorialFollowedBy("- Ideas|\n- Reading"));
                await phone.ShouldOfferAsync(OutlineTexts.Done);
            }));

        "And each screen is saved as a screenshot"
            .x(async () => await screens.SaveScreenshotsAsync("outline-editing"));
    }

    [Scenario]
    public void D_46_D_54_A_long_title_being_edited_on_two_lines_is_saved_as_screenshots_on_phone_and_tablet_in_light_and_dark()
    {
        EveryLook screens = default!;

        "Given the app open on phone and tablet, in light and dark, with an item of a long title and the item 'Reading' after the tutorial"
            .x(async () =>
            {
                screens = await EveryLook.OpenAsync(browser);
                await screens.DoAsync(phone => phone.WriteAsync(ExampleTitles.FourLinesLong, "Reading"));
            })
            .Teardown(async () => await screens.CloseAsync());

        "When the user taps the long title twice"
            .x(async () => await screens.DoAsync(phone => phone.EditAsync(ExampleTitles.FourLinesLong)));

        "Then the long title is being edited"
            .x(async () => await screens.DoAsync(phone => phone.ShouldShowAsync(Texts.TutorialFollowedBy($"- {ExampleTitles.FourLinesLong}|\n- Reading"))));

        "And each screen is saved as a screenshot"
            .x(async () => await screens.SaveScreenshotsAsync("outline-editing-long-title"));
    }

    [Scenario]
    public void D_46_D_71_D_201_Collapsed_lines_and_More_open_are_saved_as_screenshots_on_phone_and_tablet_in_light_and_dark()
    {
        EveryLook screens = default!;

        "Given the app open on phone and tablet, in light and dark, with 'Ideas' and its children 'Draft' and 'Sketch' after the tutorial"
            .x(async () =>
            {
                screens = await EveryLook.OpenAsync(browser);
                await screens.DoAsync(phone => phone.WriteAsync("Ideas", "  Draft", "  Sketch"));
            })
            .Teardown(async () => await screens.CloseAsync());

        "When the user chooses Collapse all in More and then taps More again"
            .x(async () => await screens.DoAsync(async phone =>
            {
                await phone.More.TapMoreAsync();
                await phone.More.ChooseInMoreAsync(OutlineTexts.CollapseAll);
                await phone.More.TapMoreAsync();
            }));

        "Then 'Ideas' shows '+2' and More offers Collapse all with the focus"
            .x(async () => await screens.DoAsync(async phone =>
            {
                await phone.Marks.ShouldShowInsideCountAsync("Ideas", "+2");
                await phone.More.ShouldFocusMenuEntryAsync(OutlineTexts.CollapseAll);
            }));

        "And each screen is saved as a screenshot"
            .x(async () => await screens.SaveScreenshotsAsync("outline-collapsed-more"));
    }

    [Scenario]
    public void D_46_D_201_Open_closed_and_childless_lines_are_saved_as_screenshots_on_phone_and_tablet_in_light_and_dark()
    {
        EveryLook screens = default!;
        const string tryEverything = "This tree explains itself. Try everything in it.";

        "Given the app open on phone and tablet, in light and dark, with the tutorial"
            .x(async () => screens = await EveryLook.OpenAsync(browser))
            .Teardown(async () => await screens.CloseAsync());

        "When the user taps the arrow of the Welcome's line 'This tree explains itself'"
            .x(async () => await screens.DoAsync(phone => phone.Marks.TapArrowOfAsync(tryEverything)));

        "Then that line is closed with '+2', next to open lines and lines without children"
            .x(async () => await screens.DoAsync(phone => phone.Marks.ShouldShowInsideCountAsync(tryEverything, "+2")));

        "And each screen is saved as a screenshot"
            .x(async () => await screens.SaveScreenshotsAsync("outline-marks"));
    }

    [Scenario]
    public void D_46_D_201_Open_closed_and_childless_lines_are_saved_as_screenshots_in_German_on_phone_and_tablet_in_light_and_dark()
    {
        EveryLook screens = default!;
        const string tryEverything = "Dieser Baum erklärt sich selbst. Probier alles darin aus.";

        "Given the app open in German on phone and tablet, in light and dark, with the tutorial"
            .x(async () => screens = await EveryLook.OpenAsync(browser, Look.InGerman))
            .Teardown(async () => await screens.CloseAsync());

        "When the user taps the arrow of the Welcome's line 'Dieser Baum erklärt sich selbst'"
            .x(async () => await screens.DoAsync(phone => phone.Marks.TapArrowOfAsync(tryEverything)));

        "Then that line is closed with '+2', next to open lines and lines without children"
            .x(async () => await screens.DoAsync(phone => phone.Marks.ShouldShowInsideCountAsync(tryEverything, "+2")));

        "And each screen is saved as a screenshot"
            .x(async () => await screens.SaveScreenshotsAsync("outline-marks"));
    }

    [Scenario]
    public void D_42_D_197_The_first_line_of_a_note_under_its_item_is_saved_as_screenshots_on_phone_and_tablet_in_light_and_dark()
    {
        EveryLook screens = default!;

        "Given the app open on phone and tablet, in light and dark, with the tutorial"
            .x(async () => screens = await EveryLook.OpenAsync(browser))
            .Teardown(async () => await screens.CloseAsync());

        "When the user selects the try-it item of 'Notes and Focus'"
            .x(async () => await screens.DoAsync(phone => phone.SelectAsync(TryItWithANote)));

        "Then it shows the first line of its note under it, ending in an ellipsis"
            .x(async () => await screens.DoAsync(phone => phone.Rows.ShouldShowNoteUnderAsync(TryItWithANote, TutorialTitles.TryItsNoteFirstLine)));

        "And each screen is saved as a screenshot"
            .x(async () => await screens.SaveScreenshotsAsync("outline-note-line"));
    }
}
