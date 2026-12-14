using LambdaTale;
using ThoughtTree.Client.Outline;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Focus;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-033")]
[Trait("ADR", "ADR-064")]
[Collection(SharedBrowser.Name)]
public sealed class LeavingFocusScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_131_D_73_Back_returns_to_the_outline_with_the_focused_item_selected_at_the_same_scroll_position()
    {
        Phone phone = default!;
        double scrolledTo = 0;

        "Given the app open on a phone with 'Ideas' at the end of the tutorial, the outline scrolled to its end, and Focus on 'Ideas'"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.ScrollTheOutlineToTheEndAsync();
                scrolledTo = await phone.OutlineScrollOffsetAsync();
                await phone.Focus.FocusOnAsync("Ideas");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps ← Back"
            .x(async () => await phone.TapControlAsync(OutlineTexts.Back));

        "Then the outline shows 'Ideas' selected, at the scroll position it had"
            .x(async () =>
            {
                await phone.ShouldSelectAndFocusAsync("Ideas");
                await phone.Focus.ShouldShowOutlineScrolledToAsync(scrolledTo);
            });
    }

    [Scenario]
    public void D_131_The_browsers_back_returns_to_the_outline_and_keeps_the_note()
    {
        Phone phone = default!;

        "Given the app open on a phone with Focus on 'Ideas' after the tutorial and 'First thoughts' typed in its note"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.Focus.FocusOnAsync("Ideas");
                await phone.TypeAsync("First thoughts");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user goes back with the browser and focuses 'Ideas' again"
            .x(async () =>
            {
                await phone.GoBackInTheBrowserAsync();
                await phone.ShouldSelectAndFocusAsync("Ideas");
                await phone.Focus.TapItemMenuAsync();
                await phone.Focus.ChooseInItemMenuAsync(OutlineTexts.Focus);
            });

        "Then the note reads 'First thoughts'"
            .x(async () => await phone.Focus.ShouldWriteTheNoteAsync("First thoughts"));
    }

    [Scenario]
    public void D_202_Escape_leaves_the_note_with_its_text_and_a_second_Escape_returns_to_the_outline()
    {
        Phone phone = default!;

        "Given the app open on a phone with Focus on 'Ideas' after the tutorial and 'First thoughts' typed in its note"
            .x(async () =>
            {
                phone = await Phone.OpenAsync(browser);
                await phone.WriteAsync("Ideas");
                await phone.Focus.FocusOnAsync("Ideas");
                await phone.TypeAsync("First thoughts");
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user presses Escape"
            .x(async () => await phone.PressAsync("Escape"));

        "Then the note keeps 'First thoughts', the bottom bar is back, and ← Back has the focus"
            .x(async () =>
            {
                await phone.Focus.ShouldShowTheNoteAsync("First thoughts");
                await phone.Focus.ShouldHaveTheKeyboardOnBackAsync();
            });

        "When the user presses Escape again"
            .x(async () => await phone.PressAsync("Escape"));

        "Then the outline shows 'Ideas' selected"
            .x(async () =>
            {
                await phone.ShouldShowTheOutlineAsync();
                await phone.ShouldSelectAndFocusAsync("Ideas");
            });
    }

    [Scenario]
    public void D_42_A_note_s_first_line_longer_than_the_row_shows_on_one_line_cut_with_an_ellipsis()
    {
        Phone phone = default!;
        const string longFirstLine = "This is the note of this thought. Write on here, or tap ← to go back.";

        "Given the app open on a narrow phone with 'Try it' at the end of the tutorial, and Focus on 'Try it' with the note 'This is the note of this thought. Write on here, or tap ← to go back.' on one line"
            .x(async () =>
            {
                phone = await Phone.OpenNarrowAsync(browser);
                await phone.WriteAsync("Try it");
                await phone.Focus.FocusOnAsync("Try it");
                await phone.TypeAsync(longFirstLine);
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the user taps ← Back"
            .x(async () => await phone.TapControlAsync(OutlineTexts.Back));

        "Then 'Try it' shows its note on one line under it, cut with an ellipsis"
            .x(async () => await phone.Rows.ShouldShowNoteOnOneLineCutWithEllipsisUnderAsync("Try it", longFirstLine));
    }
}
