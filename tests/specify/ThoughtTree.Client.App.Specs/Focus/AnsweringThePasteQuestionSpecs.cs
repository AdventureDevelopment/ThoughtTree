using LambdaTale;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Focus;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-072")]
public sealed class AnsweringThePasteQuestionSpecs
{
    [Scenario]
    public void D_155_D_163_Turn_headings_into_thoughts_makes_each_heading_an_item_inside_and_deeper_headings_deeper()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with 'Draft' inside, and text with headings pasted after the note 'Notes: '"
            .x(() => device.Write("Ideas", "  Draft").Focus("Ideas").TypeInNote("Notes: ").PasteInNote(PastedTexts.WithHeadings));

        "When the user chooses Turn headings into thoughts"
            .x(() => device.TurnHeadingsIntoThoughts());

        "Then the note keeps the text before the first heading"
            .x(() => device.Note.ShouldBe("Notes: Why it matters."));

        "And the headings are items inside, in their order, before 'Draft'"
            .x(() => device.Branch.ShouldBe("- Where it sticks\n  - In my own words\n- What Mira said\n- Draft"));

        "And the question is answered"
            .x(() => device.PasteQuestion.ShouldBe(PasteQuestion.NotAsked));

        "And 'What Mira said' shows the text under its heading as its note"
            .x(() => device.NoteShownUnder("What Mira said").ShouldBe("Ask a question first."));
    }

    [Scenario]
    public void D_155_D_163_Keep_as_one_note_keeps_the_pasted_text_with_its_headings_as_bold_lines()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with text with headings pasted into the note"
            .x(() => device.Write("Ideas").Focus("Ideas").PasteInNote(PastedTexts.WithHeadings));

        "When the user chooses Keep as one note"
            .x(() => device.KeepAsOneNote());

        "Then the note holds the pasted text with each heading as a bold line, and no item is added"
            .x(() =>
            {
                device.Note.ShouldBe("Why it matters.\n**Where it sticks**\nRight after reading.\n**In my own words**\n**What Mira said**\nAsk a question first.");
                device.Branch.ShouldBe("");
                device.PasteQuestion.ShouldBe(PasteQuestion.NotAsked);
            });
    }

    [Scenario]
    public void D_155_D_163_Turn_headings_into_thoughts_leaves_a_heading_s_closing_marks_out_of_its_title()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with a heading closed by marks pasted into the note"
            .x(() => device.Write("Ideas").Focus("Ideas").PasteInNote("## Plans ##\nNext steps"));

        "When the user chooses Turn headings into thoughts"
            .x(() => device.TurnHeadingsIntoThoughts());

        "Then the heading is the item 'Plans' inside"
            .x(() => device.Branch.ShouldBe("- Plans"));
    }

    [Scenario]
    public void D_155_D_163_Keep_as_one_note_leaves_a_heading_s_closing_marks_out_of_its_bold_line()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with a heading closed by marks pasted into the note"
            .x(() => device.Write("Ideas").Focus("Ideas").PasteInNote("## Plans ##\nNext steps"));

        "When the user chooses Keep as one note"
            .x(() => device.KeepAsOneNote());

        "Then the note holds the heading as the bold line 'Plans'"
            .x(() => device.Note.ShouldBe("**Plans**\nNext steps"));
    }
}
