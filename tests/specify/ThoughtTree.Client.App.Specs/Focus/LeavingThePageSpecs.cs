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

        "Then the saved note reads 'First thoughts' and is still being written"
            .x(() =>
            {
                device.SavedNoteLineOf("Ideas").ShouldBe("First thoughts");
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
                device.SavedNoteLineOf("Ideas").ShouldBe("We keep what we connect.");
                device.Note.ShouldBe("We keep what we connect.\n");
            });
    }

    [Scenario]
    public void D_202_Leaving_the_page_while_writing_the_title_in_Focus_saves_it_and_writing_goes_on()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with 'Ideas and plans' typed as its title"
            .x(() => device.Write("Ideas").Focus("Ideas").StartWritingTitle().WriteTitle("Ideas and plans"));

        "When the page goes to the background"
            .x(() => device.LeavePage());

        "Then the outline names the item 'Ideas and plans' and the title is still being written"
            .x(() =>
            {
                device.Outline.ShouldBe("- Ideas and plans");
                device.Writing.ShouldBe(Writing.Title);
            });
    }

    [Scenario]
    public void D_202_Leaving_the_page_while_the_paste_question_is_open_saves_the_pasted_text_as_it_is()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with text with headings pasted after the note 'Notes: ' and the question open"
            .x(() => device.Write("Ideas").Focus("Ideas").TypeInNote("Notes: ").PasteInNote(PastedTexts.WithHeadings));

        "When the page goes to the background"
            .x(() => device.LeavePage());

        "Then the saved note starts with the pasted text as typed, more lines following, and the question is still open"
            .x(() =>
            {
                device.SavedNoteLineOf("Ideas").ShouldBe("Notes: Why it matters. …");
                device.PasteQuestion.ShouldBe(PasteQuestion.Asked);
            });
    }

    [Scenario]
    public void D_94_Cancelling_the_title_after_the_page_left_brings_back_the_title_saved_then()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with 'Ideas and plans' typed as its title, the page left once, and 'Ideas, plans' typed"
            .x(() => device.Write("Ideas").Focus("Ideas").StartWritingTitle().WriteTitle("Ideas and plans").LeavePage().WriteTitle("Ideas, plans"));

        "When the user cancels the title"
            .x(() => device.CancelTitle());

        "Then the title reads 'Ideas and plans'"
            .x(() => device.FocusTitle.ShouldBe("Ideas and plans"));
    }
}
