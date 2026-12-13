using LambdaTale;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-064")]
[Collection(SharedBrowser.Name)]
public sealed class DraggingScreenSpecs(BrowserFixture browser)
{
    private const string Tree = "Ideas\n  Draft\nReading\nTravel";

    [Scenario]
    public void D_88_D_89_Holding_a_row_lifts_it_and_dragging_shows_where_it_lands()
    {
        Phone phone = default!;

        "Given the app open on a phone with 'Ideas' and its child 'Draft', then 'Reading' and 'Travel'"
            .x(async () => phone = await Phone.OpenWithTreeAsync(browser, Tree))
            .Teardown(async () => await phone.CloseAsync());

        "When the user holds 'Travel'"
            .x(async () => await phone.HoldAsync("Travel"));

        "Then 'Travel' stays faint at its place"
            .x(async () => await phone.ShouldShowLiftedAsync("Travel"));

        "When the user drags it to the top third of 'Reading'"
            .x(async () => await phone.DragToTopOfAsync("Reading"));

        "Then an accent line shows the landing place above 'Reading'"
            .x(async () => await phone.ShouldShowTheLandingPlaceAboveAsync("Reading"));

        "When the user drags it to the middle of 'Reading'"
            .x(async () => await phone.DragToMiddleOfAsync("Reading"));

        "Then 'Reading' is framed as the landing place"
            .x(async () => await phone.ShouldShowTheLandingPlaceInsideAsync("Reading"));

        "When the user drags it to the bottom third of 'Draft'"
            .x(async () => await phone.DragToBottomOfAsync("Draft"));

        "Then an accent line shows the landing place below 'Draft' and 'Reading' is unmarked"
            .x(async () =>
            {
                await phone.ShouldShowTheLandingPlaceBelowAsync("Draft");
                await phone.ShouldShowUnmarkedAsync("Reading");
            });

        "When the user lets go"
            .x(async () => await phone.LetGoAsync());

        "Then 'Travel' stands inside 'Ideas' after 'Draft', selected"
            .x(async () =>
            {
                await phone.ShouldShowAsync("- Ideas\n  - Draft\n  - Travel\n- Reading\n" + Texts.InboxLine);
                await phone.ShouldMarkOnlyAsSelectedAsync("Travel");
            });

        "And a message announces that it moved to 'Ideas'"
            .x(async () => await phone.ShouldAnnounceTheMoveAsync("Moved to ‘Ideas’"));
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
                await phone.ShouldShowUnmarkedAsync("Reading");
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
            .x(async () => await phone.SwipeUpFromAndKeepTheFingerDownAsync(Texts.TutorialFirstLine));

        "Then the outline has scrolled and the first thought is not lifted"
            .x(async () =>
            {
                await phone.ShouldHaveScrolledTheOutlineAsync();
                await phone.ShouldShowUnmarkedAsync(Texts.TutorialFirstLine);
            });

        "When the user lifts the finger"
            .x(async () => await phone.LetGoAsync());

        "Then nothing is selected"
            .x(async () => await phone.ShouldMarkOnlyAsSelectedAsync(""));
    }

    [Scenario]
    public void D_88_With_a_mouse_press_and_hold_lifts_a_row_and_Escape_puts_it_back()
    {
        Phone phone = default!;

        "Given the app open with 'Ideas' and its child 'Draft', then 'Reading' and 'Travel'"
            .x(async () => phone = await Phone.OpenWithTreeAsync(browser, Tree))
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses and holds 'Travel' with the mouse"
            .x(async () => await phone.HoldWithTheMouseAsync("Travel"));

        "Then 'Travel' stays faint at its place"
            .x(async () => await phone.ShouldShowLiftedAsync("Travel"));

        "When the user moves the mouse to the middle of 'Reading'"
            .x(async () => await phone.DragTheMouseToMiddleOfAsync("Reading"));

        "Then 'Reading' is framed as the landing place"
            .x(async () => await phone.ShouldShowTheLandingPlaceInsideAsync("Reading"));

        "When the user presses Escape and releases the mouse"
            .x(async () =>
            {
                await phone.PressAsync("Escape");
                await phone.ReleaseTheMouseAsync();
            });

        "Then nothing moved and no row is lifted or marked"
            .x(async () =>
            {
                await phone.ShouldShowAsync("- Ideas\n  - Draft\n- Reading\n- Travel\n" + Texts.InboxLine);
                await phone.ShouldShowUnmarkedAsync("Travel");
                await phone.ShouldShowUnmarkedAsync("Reading");
            });
    }
}
