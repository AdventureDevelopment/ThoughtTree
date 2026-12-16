using LambdaTale;
using ThoughtTree.Client.Outline;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Focus;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-064")]
[Collection(SharedBrowser.Name)]
public sealed class FocusColumnScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_202_D_157_On_a_wide_tablet_the_reading_view_sits_centred_in_a_bordered_column_with_the_capture_button_in_its_corner()
    {
        Phone tablet = default!;

        "Given the app open on a wide tablet with Focus on 'Ideas' while writing its note"
            .x(async () =>
            {
                tablet = await Phone.OpenWideTabletAsync(browser);
                await tablet.WriteAsync("Ideas");
                await tablet.Focus.FocusOnAsync("Ideas");
            })
            .Teardown(async () => await tablet.CloseAsync());

        "When the user taps ✓ Done"
            .x(async () => await tablet.TapControlAsync(OutlineTexts.Done));

        "Then title, note and branch sit centred in one column with a strong divider on both sides"
            .x(async () => await tablet.Focus.ShouldSitCentredInABorderedColumnAsync());

        "And the capture button sits in the column's corner"
            .x(async () => await tablet.Focus.ShouldShowTheCaptureButtonInTheColumnsCornerAsync());
    }

    [Scenario]
    public void D_202_On_a_wide_tablet_the_note_toolbar_above_the_keyboard_is_as_wide_as_the_column()
    {
        Phone tablet = default!;

        "Given the app open on a wide tablet with Focus on 'Ideas' while writing its note"
            .x(async () =>
            {
                tablet = await Phone.OpenWideTabletAsync(browser);
                await tablet.WriteAsync("Ideas");
                await tablet.Focus.FocusOnAsync("Ideas");
            })
            .Teardown(async () => await tablet.CloseAsync());

        "When the on-screen keyboard opens"
            .x(async () => await tablet.OpenTheOnScreenKeyboardAsync());

        "Then the note toolbar has the column's edges and borders"
            .x(async () => await tablet.Focus.ShouldShowTheNoteToolbarInTheColumnAsync());
    }

    [Scenario]
    public void D_202_On_a_phone_Focus_fills_the_screen_without_column_borders()
    {
        Phone phone = default!;

        "Given the app open on a phone with 'Ideas'"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user opens Focus on 'Ideas'"
            .x(async () => await phone.Focus.FocusOnAsync("Ideas"));

        "Then title, note and branch start at the screen's edge with no border at their sides"
            .x(async () => await phone.Focus.ShouldFillTheScreenWithoutColumnBordersAsync());
    }

    [Scenario]
    public void D_54_With_the_second_toolbar_row_open_the_capture_button_stays_above_the_toolbar()
    {
        Phone phone = default!;

        "Given the app open on a phone with Focus on 'Ideas' while writing its note with the on-screen keyboard"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.Focus.FocusOnAsync("Ideas");
                await phone.OpenTheOnScreenKeyboardAsync();
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps ▶"
            .x(async () => await phone.Note.TapMoreFormattingAsync());

        "Then the toolbar shows its second row"
            .x(async () => await phone.Note.ShouldShowTheSecondToolbarRowOpenAsync());

        "And the capture button sits just above both rows, in their corner, covering none of their buttons"
            .x(async () => await phone.Capture.ShouldSitJustAboveTheNoteToolbarInItsCornerAsync());
    }

    [Scenario]
    public void D_54_D_157_On_a_wide_tablet_the_capture_button_sits_just_above_the_note_toolbar_in_its_corner()
    {
        Phone tablet = default!;

        "Given the app open on a wide tablet with Focus on 'Ideas' while writing its note"
            .x(async () =>
            {
                tablet = await Phone.OpenWideTabletAsync(browser);
                await tablet.WriteAsync("Ideas");
                await tablet.Focus.FocusOnAsync("Ideas");
            })
            .Teardown(async () => await tablet.CloseAsync());

        "When the on-screen keyboard opens"
            .x(async () => await tablet.OpenTheOnScreenKeyboardAsync());

        "Then the capture button sits just above the note toolbar, in its corner, covering none of its buttons"
            .x(async () => await tablet.Capture.ShouldSitJustAboveTheNoteToolbarInItsCornerAsync());
    }

    [Scenario]
    public void D_152_On_a_tablet_the_toolbar_shows_one_row_aligned_and_centred_with_the_note_column()
    {
        Phone tablet = default!;

        "Given the app open on a tablet"
            .x(async () =>
            {
                tablet = await Phone.OpenTabletAsync(browser);
                await tablet.WriteAsync("Ideas");
            })
            .Teardown(async () => await tablet.CloseAsync());

        "When the user opens Focus on 'Ideas' and writes its note"
            .x(async () => await tablet.Focus.FocusOnAsync("Ideas"));

        "Then the toolbar shows every button in one row without ▶, as wide as the note column and centred with it"
            .x(async () => await tablet.Note.ShouldShowTheToolbarInOneRowAlignedWithTheNoteAsync());
    }
}
