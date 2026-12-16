using LambdaTale;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Focus;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-072")]
public sealed class PastingSpecs
{
    [Scenario]
    public void D_155_D_163_Pasting_text_with_headings_into_the_note_asks_what_to_do_with_them()
    {
        var device = new Device();

        "Given Focus on 'Ideas'"
            .x(() => device.Write("Ideas").Focus("Ideas"));

        "When the user pastes text with three headings into the note"
            .x(() => device.PasteInNote(PastedTexts.WithHeadings));

        "Then the page asks about three headings"
            .x(() =>
            {
                device.PasteQuestion.ShouldBe(PasteQuestion.Asked);
                device.HeadingsInPaste.ShouldBe(3);
            });
    }

    [Scenario]
    public void D_155_D_163_While_the_question_is_asked_the_note_stays_ready_to_write()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with text with headings pasted into the note"
            .x(() => device.Write("Ideas").Focus("Ideas").PasteInNote(PastedTexts.WithHeadings));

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

    [Scenario]
    public void D_155_Pasting_an_indented_heading_asks_about_it()
    {
        var device = new Device();

        "Given Focus on 'Ideas'"
            .x(() => device.Write("Ideas").Focus("Ideas"));

        "When the user pastes a heading indented by three spaces"
            .x(() => device.PasteInNote("   ## Plans\nNext steps"));

        "Then the page asks about one heading"
            .x(() =>
            {
                device.PasteQuestion.ShouldBe(PasteQuestion.Asked);
                device.HeadingsInPaste.ShouldBe(1);
            });
    }
}
