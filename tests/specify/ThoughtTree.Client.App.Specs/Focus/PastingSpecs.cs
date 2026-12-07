using LambdaTale;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Focus;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-072")]
public sealed class PastingSpecs
{
    private const string TextWithHeadings = "Why it matters.\n# Where it sticks\nRight after reading.\n## In my own words\n# What Mira said\nAsk a question first.";

    [Scenario]
    public void D_155_D_163_Pasting_text_with_headings_into_the_note_asks_what_to_do_with_them()
    {
        var device = new Device();

        "Given Focus on 'Ideas'"
            .x(() => device.Write("Ideas").Focus("Ideas"));

        "When the user pastes text with three headings into the note"
            .x(() => device.PasteInNote(TextWithHeadings));

        "Then the page asks about three headings"
            .x(() =>
            {
                device.PasteQuestion.ShouldBe(PasteQuestion.Asked);
                device.HeadingsInPaste.ShouldBe(3);
            });
    }

    [Scenario]
    public void D_155_D_163_Turn_headings_into_thoughts_makes_each_heading_a_thought_inside_and_deeper_headings_deeper()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with 'Draft' inside, and text with headings pasted after the note 'Notes: '"
            .x(() => device.Write("Ideas", "  Draft").Focus("Ideas").TypeInNote("Notes: ").PasteInNote(TextWithHeadings));

        "When the user chooses Turn headings into thoughts"
            .x(() => device.TurnHeadingsIntoThoughts());

        "Then the note keeps the text before the first heading"
            .x(() => device.Note.ShouldBe("Notes: Why it matters."));

        "And the headings are thoughts inside, in their order, before 'Draft'"
            .x(() => device.Branch.ShouldBe("- Where it sticks\n  - In my own words\n- What Mira said\n- Draft"));

        "And the question is answered"
            .x(() => device.PasteQuestion.ShouldBe(PasteQuestion.NotAsked));

        "When the user focuses 'What Mira said'"
            .x(() => device.Focus("What Mira said"));

        "Then its note holds the text under its heading"
            .x(() => device.Note.ShouldBe("Ask a question first."));
    }

    [Scenario]
    public void D_155_D_163_Keep_as_one_note_keeps_the_pasted_text_with_its_headings_as_bold_lines()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with text with headings pasted into the note"
            .x(() => device.Write("Ideas").Focus("Ideas").PasteInNote(TextWithHeadings));

        "When the user chooses Keep as one note"
            .x(() => device.KeepAsOneNote());

        "Then the note holds the pasted text with each heading as a bold line, and no thought is added"
            .x(() =>
            {
                device.Note.ShouldBe("Why it matters.\n**Where it sticks**\nRight after reading.\n**In my own words**\n**What Mira said**\nAsk a question first.");
                device.Branch.ShouldBe("");
                device.PasteQuestion.ShouldBe(PasteQuestion.NotAsked);
            });
    }

    [Scenario]
    public void D_155_D_163_While_the_question_is_asked_the_note_stays_ready_to_write()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with text with headings pasted into the note"
            .x(() => device.Write("Ideas").Focus("Ideas").PasteInNote(TextWithHeadings));

        "When the question takes the keyboard from the note"
            .x(() => device.LeaveNote());

        "Then the question is still asked and the note is still written"
            .x(() =>
            {
                device.PasteQuestion.ShouldBe(PasteQuestion.Asked);
                device.Writing.ShouldBe(Writing.Note);
            });
    }

    [Scenario]
    public void D_155_Pasting_text_without_headings_does_not_ask()
    {
        var device = new Device();

        "Given Focus on 'Ideas'"
            .x(() => device.Write("Ideas").Focus("Ideas"));

        "When the user pastes two lines without a heading"
            .x(() => device.PasteInNote("First line\nSecond line"));

        "Then the note holds them and nothing is asked"
            .x(() =>
            {
                device.Note.ShouldBe("First line\nSecond line");
                device.PasteQuestion.ShouldBe(PasteQuestion.NotAsked);
            });
    }
}
