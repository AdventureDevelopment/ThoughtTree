using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Focus;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-067")]
[Trait("ADR", "ADR-072")]
public sealed class TypingAHeadingSpecs
{
    [Scenario]
    public void D_155_A_heading_typed_in_the_note_becomes_the_first_thought_inside_with_the_text_below_as_its_note()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with 'Draft' inside and the note 'We keep what we connect.\\nRight after reading.'"
            .x(() => device.Write("Ideas", "  Draft").Focus("Ideas").TypeInNote("We keep what we connect.\nRight after reading."));

        "When the user types '## Where it sticks' on a line between the two and presses Enter"
            .x(() => device.InsertInNoteAfter("We keep what we connect.\n", "## Where it sticks\n"));

        "Then the note keeps the text above the heading and an empty line where the heading was"
            .x(() => device.Note.ShouldBe("We keep what we connect.\n"));

        "And 'Where it sticks' is the first thought inside, before 'Draft'"
            .x(() => device.Branch.ShouldBe("- Where it sticks\n- Draft"));

        "When the user focuses 'Where it sticks'"
            .x(() => device.Focus("Where it sticks"));

        "Then its note holds the text that was below the heading"
            .x(() => device.Note.ShouldBe("Right after reading."));
    }

    [Scenario]
    public void D_202_The_empty_line_left_by_a_heading_is_not_saved()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with the note 'We keep what we connect.' and a heading typed below it, confirmed with Enter"
            .x(() => device.Write("Ideas").Focus("Ideas").TypeInNote("We keep what we connect.\n## Where it sticks\n"));

        "When the user taps Done"
            .x(() => device.Done());

        "Then the note ends with its text"
            .x(() => device.Note.ShouldBe("We keep what we connect."));
    }

    [Scenario]
    public void D_155_A_line_without_the_heading_marker_stays_in_the_note()
    {
        var device = new Device();

        "Given Focus on 'Ideas'"
            .x(() => device.Write("Ideas").Focus("Ideas"));

        "When the user types '#hashtag' and presses Enter"
            .x(() => device.TypeInNote("#hashtag\n"));

        "Then the note holds the line and no thought is added"
            .x(() =>
            {
                device.Note.ShouldBe("#hashtag\n");
                device.Branch.ShouldBe("");
            });
    }

    [Scenario]
    public void D_155_A_heading_marker_without_a_title_stays_in_the_note()
    {
        var device = new Device();

        "Given Focus on 'Ideas'"
            .x(() => device.Write("Ideas").Focus("Ideas"));

        "When the user types '## ' and presses Enter"
            .x(() => device.TypeInNote("## \n"));

        "Then the note holds the line and no thought is added"
            .x(() =>
            {
                device.Note.ShouldBe("## \n");
                device.Branch.ShouldBe("");
            });
    }
}
