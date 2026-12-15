using LambdaTale;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Focus;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
public sealed class LeavingThePageSpecs
{
    [Scenario]
    public void D_202_Leaving_the_page_while_writing_the_note_saves_it_and_writing_goes_on()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with 'First thoughts' typed in its note"
            .x(() => device.Write("Ideas").Focus("Ideas").TypeInNote("First thoughts"));

        "When the page goes to the background"
            .x(() => device.LeavePage());

        "Then the note 'First thoughts' is saved and is still being written"
            .x(() =>
            {
                device.SavedNoteOf("Ideas").ShouldBe("First thoughts");
                device.Writing.ShouldBe(Writing.Note);
            });
    }

    [Scenario]
    public void D_202_Leaving_the_page_keeps_the_empty_line_left_by_a_heading_in_the_note_being_written()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with the note 'We keep what we connect.' and a heading typed below it, confirmed with Enter"
            .x(() => device.Write("Ideas").Focus("Ideas").TypeInNote("We keep what we connect.\n## Where it sticks\n"));

        "When the page goes to the background"
            .x(() => device.LeavePage());

        "Then the saved note ends with its text, and the note being written keeps the empty line"
            .x(() =>
            {
                device.SavedNoteOf("Ideas").ShouldBe("We keep what we connect.");
                device.Note.ShouldBe("We keep what we connect.\n");
            });
    }
}
