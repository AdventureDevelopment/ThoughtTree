using LambdaTale;
using ThoughtTree.Client.App.Capture;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Focus;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
public sealed class LeavingFocusSpecs
{
    [Scenario]
    public void D_131_D_77_Going_back_from_Focus_returns_to_the_outline_with_the_focused_item_selected_and_its_scroll_position()
    {
        var device = new Device();

        "Given 'Ideas' and 'Reading', and Focus on 'Reading' from the outline scrolled to 120 pixels"
            .x(() => device.Write("Ideas", "Reading").SelectItem("Reading").ChooseFocusAt(new ScrollOffset(120)));

        "When the user goes back"
            .x(() => device.GoBack());

        "Then the outline shows with 'Reading' selected, to be scrolled back to 120 pixels"
            .x(() =>
            {
                device.ShowsOutline.ShouldBeTrue();
                device.Selected.ShouldBe("Reading");
                device.ScrollToRestore.ShouldBe(new ScrollOffset(120));
            });
    }

    [Scenario]
    public void D_87_Leaving_a_Focus_page_while_capturing_closes_the_sheet_and_keeps_the_typed_text()
    {
        var device = new Device();

        "Given Focus on 'Reading' and the capture sheet with 'Call Anna' typed"
            .x(() => device.Write("Reading").Focus("Reading").Capture().Type("Call Anna"));

        "When the page changes while the sheet is open"
            .x(() => device.GoBack());

        "Then the sheet is closed"
            .x(() => device.CaptureSheet.ShouldBeNull());

        "And 'Call Anna' is in the inbox"
            .x(() => device.OutlineWithInbox.ShouldBe("- Reading\n- Inbox\n  - Call Anna"));

        "And the message names one item captured into the inbox"
            .x(() => device.Message.ShouldBe(new CaptureMessage(new ItemCount(1), new TitleText("Inbox"))));

        "And the outline is browsed"
            .x(() => device.Mode.ShouldBe(ScreenMode.Browsing));
    }

    [Scenario]
    public void D_131_Going_back_from_a_deeper_Focus_returns_to_the_Focus_before_with_the_deeper_item_selected()
    {
        var device = new Device();

        "Given Focus on 'Draft' reached from Focus on 'Ideas'"
            .x(() => device.Write("Ideas", "  Draft").Focus("Ideas").Focus("Draft"));

        "When the user goes back"
            .x(() => device.GoBack());

        "Then Focus on 'Ideas' shows with 'Draft' selected"
            .x(() =>
            {
                device.FocusTitle.ShouldBe("Ideas");
                device.Selected.ShouldBe("Draft");
            });
    }

    [Scenario]
    public void D_151_D_131_A_note_saved_with_Done_keeps_its_lines_after_going_back()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with two lines typed in its note and Done tapped"
            .x(() => device.Write("Ideas").Focus("Ideas").TypeInNote("We keep what we connect.\nMaybe writing is a connection.").Done());

        "When the user goes back and focuses 'Ideas' again"
            .x(() => device.GoBack().Focus("Ideas"));

        "Then the note still has both lines"
            .x(() => device.Note.ShouldBe("We keep what we connect.\nMaybe writing is a connection."));
    }

    [Scenario]
    public void D_131_Going_back_saves_the_note_being_written()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with 'First thoughts' typed in its note"
            .x(() => device.Write("Ideas").Focus("Ideas").TypeInNote("First thoughts"));

        "When the user goes back and focuses 'Ideas' again"
            .x(() => device.GoBack().Focus("Ideas"));

        "Then the note reads 'First thoughts'"
            .x(() => device.Note.ShouldBe("First thoughts"));
    }

    [Scenario]
    public void D_42_The_outline_shows_only_the_first_line_of_a_note_of_two_lines_ending_in_an_ellipsis()
    {
        var device = new Device();

        "Given 'Try it' with a note of two lines, 'This is the note of this thought.' and 'Write on here, or tap ← to go back.'"
            .x(() => device.Write("Try it").Focus("Try it").TypeInNote("This is the note of this thought.\nWrite on here, or tap ← to go back."));

        "When the user goes back to the outline"
            .x(() => device.GoBack());

        "Then 'Try it' shows only the first line of its note in the outline, ending in an ellipsis"
            .x(() => device.NoteShownUnder("Try it").ShouldBe("This is the note of this thought. …"));
    }

    [Scenario]
    public void D_42_The_outline_shows_the_first_line_of_a_note_that_has_text_when_the_note_starts_with_an_empty_line()
    {
        var device = new Device();

        "Given 'Try it' with the note '\\nThis is the note of this thought.\\nWrite on here, or tap ← to go back.'"
            .x(() => device.Write("Try it").Focus("Try it").TypeInNote("\nThis is the note of this thought.\nWrite on here, or tap ← to go back."));

        "When the user goes back to the outline"
            .x(() => device.GoBack());

        "Then 'Try it' shows the first line of its note that has text, ending in an ellipsis"
            .x(() => device.NoteShownUnder("Try it").ShouldBe("This is the note of this thought. …"));
    }

    [Scenario]
    public void D_42_The_outline_shows_a_note_of_one_line_without_an_ellipsis()
    {
        var device = new Device();

        "Given 'Try it' with the note 'This is the note of this thought.'"
            .x(() => device.Write("Try it").Focus("Try it").TypeInNote("This is the note of this thought."));

        "When the user goes back to the outline"
            .x(() => device.GoBack());

        "Then 'Try it' shows its note without an ellipsis"
            .x(() => device.NoteShownUnder("Try it").ShouldBe("This is the note of this thought."));
    }
}
