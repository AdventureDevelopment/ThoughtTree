using LambdaTale;
using ThoughtTree.Client.Outline;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Capture;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-064")]
[Trait("ADR", "ADR-066")]
[Collection(SharedBrowser.Name)]
public sealed class CapturingScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_52_The_capture_button_floats_at_the_thumbs_corner_above_the_bottom_bar()
    {
        Phone phone = default!;

        "When the app opens on a phone"
            .x(async () => phone = await Phone.OpenAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "Then the capture button floats above the bottom bar, at its end"
            .x(async () => await phone.CaptureButtonShouldFloatAtTheThumbsCornerAboveAsync(TestIds.BottomBar));
    }

    [Scenario]
    public void D_54_While_a_line_is_typed_the_capture_button_floats_above_the_editing_toolbar()
    {
        Phone phone = default!;

        "Given the app open on a phone"
            .x(async () => phone = await Phone.OpenAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps Add here and types 'Ideas'"
            .x(async () => await phone.TypeLinesAsync("Ideas"));

        "Then the capture button floats above the editing toolbar, at its end"
            .x(async () => await phone.CaptureButtonShouldFloatAtTheThumbsCornerAboveAsync(TestIds.EditingToolbar));
    }

    [Scenario]
    public void D_4_D_18_D_203_The_capture_button_opens_the_sheet_and_closing_it_puts_the_thoughts_first_into_the_inbox()
    {
        Phone phone = default!;

        "Given the app open on a phone"
            .x(async () => phone = await Phone.OpenAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps the capture button"
            .x(async () => await phone.TapCaptureAsync());

        "Then the capture sheet of the inbox opens with an empty line ready for typing"
            .x(async () =>
            {
                await phone.ShouldShowTheCaptureSheetForAsync(Texts.Of(OutlineTexts.Inbox) + " · " + Texts.TutorialFirstLine);
                await phone.ShouldTypeInTheCaptureSheetAsync("");
            });

        "When the user types 'Call Anna', presses Enter and types 'Buy tickets'"
            .x(async () =>
            {
                await phone.TypeAsync("Call Anna");
                await phone.PressAsync("Enter");
                await phone.TypeAsync("Buy tickets");
            });

        "Then the sheet shows 'Call Anna' as captured and 'Buy tickets' being typed"
            .x(async () =>
            {
                await phone.ShouldShowCapturedThoughtsAsync("Call Anna");
                await phone.ShouldTypeInTheCaptureSheetAsync("Buy tickets");
            });

        "When the user taps Close"
            .x(async () => await phone.TapCloseInTheCaptureSheetAsync());

        "Then the sheet is closed and both thoughts stand first in the inbox"
            .x(async () =>
            {
                await phone.ShouldShowNoCaptureSheetAsync();
                await phone.ShouldShowUnderAsync(Texts.Of(OutlineTexts.Inbox), "Call Anna");
                await phone.ShouldShowUnderAsync(Texts.Of(OutlineTexts.Inbox), "Buy tickets");
            });

        "And a message says that two thoughts went into the inbox"
            .x(async () => await phone.ShouldAnnounceAsync(Texts.CapturedIntoTheInbox(2)));
    }

    [Scenario]
    public void D_87_Escape_closes_the_capture_sheet_and_keeps_the_typed_thought()
    {
        Phone phone = default!;

        "Given the capture sheet open with 'Call Anna' typed"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.TapCaptureAsync();
                await phone.TypeAsync("Call Anna");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses Escape"
            .x(async () => await phone.PressAsync("Escape"));

        "Then the sheet is closed and 'Call Anna' is in the inbox"
            .x(async () =>
            {
                await phone.ShouldShowNoCaptureSheetAsync();
                await phone.ShouldShowUnderAsync(Texts.Of(OutlineTexts.Inbox), "Call Anna");
            });

        "And a message says that one thought went into the inbox"
            .x(async () => await phone.ShouldAnnounceAsync(Texts.CapturedIntoTheInbox(1)));
    }

    [Scenario]
    public void D_128_D_203_The_message_after_capturing_sits_at_the_top_of_the_screen()
    {
        Phone phone = default!;

        "Given the capture sheet open with 'Call Anna' typed"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.TapCaptureAsync();
                await phone.TypeAsync("Call Anna");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps Close"
            .x(async () => await phone.TapCloseInTheCaptureSheetAsync());

        "Then the message stands at the top of the screen, just below the tree's name"
            .x(async () => await phone.MessageShouldSitAtTheTopAsync());
    }

    [Scenario]
    public void D_203_Backspace_in_the_empty_first_line_of_the_capture_sheet_does_nothing()
    {
        Phone phone = default!;

        "Given the capture sheet open with its empty first line"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.TapCaptureAsync();
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses Backspace"
            .x(async () => await phone.PressAsync("Backspace"));

        "Then the sheet stays open with the empty line ready for typing"
            .x(async () => await phone.ShouldTypeInTheCaptureSheetAsync(""));
    }

    [Scenario]
    public void D_102_A_captured_thought_is_drawn_with_the_mark_of_the_outline_and_no_check()
    {
        Phone phone = default!;

        "Given the capture sheet open"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.TapCaptureAsync();
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user types 'Call Anna' and presses Enter"
            .x(async () =>
            {
                await phone.TypeAsync("Call Anna");
                await phone.PressAsync("Enter");
            });

        "Then the captured line shows the outline's mark and no icon of the toolbar"
            .x(async () => await phone.CapturedLineShouldShowTheOutlinesMarkAsync());
    }
}
