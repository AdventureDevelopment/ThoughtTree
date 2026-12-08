using LambdaTale;
using ThoughtTree.Client.App.Focus;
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
    public void D_42_The_outline_shows_no_whole_notes()
    {
        var device = new Device();

        "Given 'Ideas' with the note 'First thoughts'"
            .x(() => device.Write("Ideas").Focus("Ideas").TypeInNote("First thoughts"));

        "When the user goes back to the outline"
            .x(() => device.GoBack());

        "Then 'Ideas' shows no note in the outline"
            .x(() => device.NoteShownUnder("Ideas").ShouldBe(""));
    }
}
