using LambdaTale;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-064")]
[Collection(SharedBrowser.Name)]
public sealed class DraggingScreenSpecs(BrowserFixture browser)
{
    private const string Tree = "Ideas\n  Draft\nReading\nTravel";

    private static readonly string LongList = string.Join("\n", Enumerable.Range(1, 30).Select(number => $"Item {number}"));

    [Scenario]
    public void D_88_D_89_Holding_dragging_and_letting_go_moves_a_row_and_announces_it()
    {
        Phone phone = default!;

        "Given the app open on a phone with 'Ideas' and its child 'Draft', then 'Reading' and 'Travel'"
            .x(async () => phone = await Phone.OpenWithTreeAsync(browser, Tree))
            .Teardown(async () => await phone.CloseAsync());

        "When the user holds 'Travel'"
            .x(async () => await phone.Drag.HoldAsync("Travel"));

        "Then 'Travel' stays faint at its place"
            .x(async () => await phone.Drag.ShouldShowLiftedAsync("Travel"));

        "When the user drags it to the top third of 'Reading'"
            .x(async () => await phone.Drag.DragToTopOfAsync("Reading"));

        "Then an accent line shows the landing place above 'Reading'"
            .x(async () => await phone.Drag.ShouldShowTheLandingPlaceAboveAsync("Reading"));

        "When the user drags it to the middle of 'Reading'"
            .x(async () => await phone.Drag.DragToMiddleOfAsync("Reading"));

        "Then 'Reading' is framed as the landing place"
            .x(async () => await phone.Drag.ShouldShowTheLandingPlaceInsideAsync("Reading"));

        "When the user drags it to the bottom third of 'Draft'"
            .x(async () => await phone.Drag.DragToBottomOfAsync("Draft"));

        "Then an accent line shows the landing place below 'Draft' and 'Reading' is unmarked"
            .x(async () =>
            {
                await phone.Drag.ShouldShowTheLandingPlaceBelowAsync("Draft");
                await phone.Drag.ShouldShowUnmarkedAsync("Reading");
            });

        "When the user lets go"
            .x(async () => await phone.Drag.LetGoAsync());

        "Then 'Travel' stands inside 'Ideas' after 'Draft', selected"
            .x(async () =>
            {
                await phone.ShouldShowAsync("- Ideas\n  - Draft\n  - Travel\n- Reading\n" + Texts.InboxLine);
                await phone.ShouldMarkOnlyAsSelectedAsync("Travel");
            });

        "And a message announces that it moved to 'Ideas'"
            .x(async () => await phone.Messages.ShouldAnnounceAsync("Moved to ‘Ideas’"));
    }

    [Scenario]
    public void D_88_D_91_A_short_tap_still_selects_the_row()
    {
        Phone phone = default!;

        "Given the app open on a phone with 'Ideas' and its child 'Draft', then 'Reading' and 'Travel'"
            .x(async () => phone = await Phone.OpenWithTreeAsync(browser, Tree))
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps 'Reading'"
            .x(async () => await phone.TapAsync("Reading"));

        "Then 'Reading' is selected and not lifted"
            .x(async () =>
            {
                await phone.ShouldMarkOnlyAsSelectedAsync("Reading");
                await phone.Drag.ShouldShowUnmarkedAsync("Reading");
            });
    }

    [Scenario]
    public void D_88_Moving_the_finger_before_the_hold_scrolls_and_lifts_nothing()
    {
        Phone phone = default!;

        "Given the app open on a phone with the tutorial"
            .x(async () => phone = await Phone.OpenAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "When the user swipes up from the first thought and keeps the finger down"
            .x(async () => await phone.Drag.SwipeUpFromAndKeepTheFingerDownAsync(Texts.TutorialFirstLine));

        "Then the outline has scrolled and the first thought is not lifted"
            .x(async () =>
            {
                await phone.Drag.ShouldHaveScrolledTheOutlineAsync();
                await phone.Drag.ShouldShowUnmarkedAsync(Texts.TutorialFirstLine);
            });

        "When the user lifts the finger"
            .x(async () => await phone.Drag.LetGoAsync());

        "Then nothing is selected"
            .x(async () => await phone.ShouldMarkOnlyAsSelectedAsync(""));
    }

    [Scenario]
    public void D_88_D_89_After_the_lift_the_finger_moves_the_row_and_the_outline_does_not_scroll()
    {
        Phone phone = default!;

        "Given the app open on a phone with a list longer than the screen"
            .x(async () => phone = await Phone.OpenWithTreeAsync(browser, LongList))
            .Teardown(async () => await phone.CloseAsync());

        "When the user holds 'Item 9' with a slightly trembling finger"
            .x(async () => await phone.Drag.HoldWithATremblingFingerAsync("Item 9"));

        "Then 'Item 9' stays faint at its place"
            .x(async () => await phone.Drag.ShouldShowLiftedAsync("Item 9"));

        "When the user drags it up step by step to the middle of 'Item 5'"
            .x(async () => await phone.Drag.DragInStepsToMiddleOfAsync("Item 5"));

        "Then the outline has not scrolled and 'Item 5' is framed as the landing place"
            .x(async () =>
            {
                await phone.Drag.ShouldNotHaveScrolledTheOutlineAsync();
                await phone.Drag.ShouldShowTheLandingPlaceInsideAsync("Item 5");
            });

        "And the outline no longer takes the finger for scrolling, even where the browser ignores the app"
            .x(async () => await phone.Drag.OutlineShouldNotTakeTheFingerForScrollingAsync());

        "When the user lets go"
            .x(async () => await phone.Drag.LetGoAsync());

        "Then the outline takes the finger for scrolling again"
            .x(async () => await phone.Drag.OutlineShouldTakeTheFingerForScrollingAsync());
    }

    [Scenario]
    public void D_88_Holding_a_row_with_the_finger_leaves_the_long_press_to_the_browser()
    {
        Phone phone = default!;
        var cancelled = true;

        "Given the app open on a phone with 'Ideas' and its child 'Draft', then 'Reading' and 'Travel'"
            .x(async () => phone = await Phone.OpenWithTreeAsync(browser, Tree))
            .Teardown(async () => await phone.CloseAsync());

        "When the user holds 'Travel'"
            .x(async () => await phone.Drag.HoldAsync("Travel"));

        "And the browser signals its long press on 'Travel'"
            .x(async () => cancelled = await phone.Drag.SignalTheLongPressOnAsync("Travel"));

        "Then the app does not cancel the long press, so the browser keeps the finger on the row"
            .x(() => cancelled.ShouldBeFalse());

        "And 'Travel' stays faint at its place"
            .x(async () => await phone.Drag.ShouldShowLiftedAsync("Travel"));
    }

    [Scenario]
    public void D_88_With_a_mouse_press_and_hold_lifts_a_row_and_Escape_puts_it_back()
    {
        Phone phone = default!;

        "Given the app open with 'Ideas' and its child 'Draft', then 'Reading' and 'Travel'"
            .x(async () => phone = await Phone.OpenWithTreeAsync(browser, Tree))
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses and holds 'Travel' with the mouse"
            .x(async () => await phone.Drag.HoldWithTheMouseAsync("Travel"));

        "Then 'Travel' stays faint at its place"
            .x(async () => await phone.Drag.ShouldShowLiftedAsync("Travel"));

        "When the user moves the mouse to the middle of 'Reading'"
            .x(async () => await phone.Drag.DragTheMouseToMiddleOfAsync("Reading"));

        "Then 'Reading' is framed as the landing place"
            .x(async () => await phone.Drag.ShouldShowTheLandingPlaceInsideAsync("Reading"));

        "When the user presses Escape and releases the mouse"
            .x(async () =>
            {
                await phone.PressAsync("Escape");
                await phone.Drag.ReleaseTheMouseAsync();
            });

        "Then nothing moved and no row is lifted or marked"
            .x(async () =>
            {
                await phone.ShouldShowAsync("- Ideas\n  - Draft\n- Reading\n- Travel\n" + Texts.InboxLine);
                await phone.Drag.ShouldShowUnmarkedAsync("Travel");
                await phone.Drag.ShouldShowUnmarkedAsync("Reading");
            });
    }

    [Scenario]
    public void D_89_Resting_on_a_collapsed_row_opens_it_and_letting_go_outside_moves_nothing()
    {
        Phone phone = default!;

        "Given the app open on a phone with 'Ideas' collapsed over its child 'Draft', then 'Reading' and 'Travel'"
            .x(async () =>
            {
                phone = await Phone.OpenWithTreeAsync(browser, Tree);
                await phone.Marks.TapArrowOfAsync("Ideas");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user holds 'Travel'"
            .x(async () => await phone.Drag.HoldAsync("Travel"));

        "Then 'Travel' stays faint at its place with the selected look and its ⋯"
            .x(async () => await phone.Drag.ShouldShowLiftedAsync("Travel"));

        "When the user rests in the middle of 'Ideas'"
            .x(async () => await phone.Drag.RestInTheMiddleOfAsync("Ideas"));

        "Then 'Ideas' opens and shows 'Draft'"
            .x(async () => await phone.ShouldShowAsync("- Ideas\n  - Draft\n- Reading\n- Travel\n" + Texts.InboxLine));

        "When the user drags outside the outline and lets go"
            .x(async () =>
            {
                await phone.Drag.DragOutsideTheOutlineAsync();
                await phone.Drag.LetGoAsync();
            });

        "Then nothing moved, 'Ideas' stays open and no row is lifted"
            .x(async () =>
            {
                await phone.ShouldShowAsync("- Ideas\n  - Draft\n- Reading\n- Travel\n" + Texts.InboxLine);
                await phone.Drag.ShouldShowUnmarkedAsync("Travel");
            });
    }

    [Scenario]
    public void D_89_Dragging_to_the_bottom_edge_scrolls_the_outline()
    {
        Phone phone = default!;

        "Given the app open on a phone with the tutorial"
            .x(async () => phone = await Phone.OpenAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "When the user holds the first thought and drags it to the bottom edge of the outline"
            .x(async () =>
            {
                await phone.Drag.HoldAsync(Texts.TutorialFirstLine);
                await phone.Drag.DragToTheBottomEdgeOfTheOutlineAsync();
            });

        "Then the outline scrolls"
            .x(async () => await phone.Drag.ShouldScrollTheOutlineAsync());

        "When the user presses Escape and lifts the finger"
            .x(async () =>
            {
                await phone.PressAsync("Escape");
                await phone.Drag.LetGoAsync();
            });

        "Then the first thought stays first"
            .x(async () => await phone.ShouldShowFirstItemAsync(Texts.TutorialFirstLine));
    }

    [Scenario]
    public void D_88_D_89_After_a_reload_the_first_hold_drags_a_row_down()
    {
        Phone phone = default!;

        "Given the app freshly reloaded on a phone with the German tutorial"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser, Locales.German);
                await phone.ReloadAsync();
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user holds the thought that can grow into structure"
            .x(async () => await phone.Drag.HoldAsync(TutorialTitles.GermanGrowsIntoStructure));

        "And drags it down in steps to the bottom of the thought four rows below"
            .x(async () => await phone.Drag.DragInStepsToBottomOfAsync(TutorialTitles.GermanTapAgainToChange));

        "And lets go"
            .x(async () => await phone.Drag.LetGoAsync());

        "Then the thought stands after it, inside the thought about selecting"
            .x(async () => await phone.ShouldShowUnderAsync(TutorialTitles.GermanTapToSelect, TutorialTitles.GermanGrowsIntoStructure));
    }

    [Scenario]
    public void D_88_After_a_reload_the_page_pulls_to_refresh_only_while_no_row_is_lifted()
    {
        Phone phone = default!;

        "Given the app freshly reloaded on a phone with the German tutorial"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser, Locales.German);
                await phone.ReloadAsync();
            })
            .Teardown(async () => await phone.CloseAsync());

        "Then before the first touch the outline can keep a moving finger from the browser"
            .x(async () => await phone.Drag.OutlineShouldBeAbleToKeepTheFingerAsync());

        "And pulling the page down refreshes it"
            .x(async () => await phone.Drag.PageShouldPullToRefreshAsync());

        "When the user holds the thought that can grow into structure"
            .x(async () => await phone.Drag.HoldAsync(TutorialTitles.GermanGrowsIntoStructure));

        "Then pulling the page down does not refresh it"
            .x(async () => await phone.Drag.PageShouldNotPullToRefreshAsync());

        "When the user lets go"
            .x(async () => await phone.Drag.LetGoAsync());

        "Then pulling the page down refreshes it again"
            .x(async () => await phone.Drag.PageShouldPullToRefreshAsync());
    }
}
