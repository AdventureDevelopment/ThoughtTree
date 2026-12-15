using LambdaTale;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Focus;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
public sealed class ReturningToThePageSpecs
{
    [Scenario]
    public void D_202_Returning_without_the_on_screen_keyboard_ends_writing_the_note()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with 'First thoughts' typed in its note and the page in the background"
            .x(() => device.Write("Ideas").Focus("Ideas").TypeInNote("First thoughts").LeavePage());

        "When the user returns and the on-screen keyboard stays closed"
            .x(() => device.ReturnToPage(KeyboardReturn.Closed));

        "Then the note 'First thoughts' is read and nothing is written any more"
            .x(() =>
            {
                device.Note.ShouldBe("First thoughts");
                device.Writing.ShouldBe(Writing.Nothing);
            });
    }

    [Scenario]
    public void D_202_Returning_with_a_usable_keyboard_goes_on_writing_the_note()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with 'First thoughts' typed in its note and the page in the background"
            .x(() => device.Write("Ideas").Focus("Ideas").TypeInNote("First thoughts").LeavePage());

        "When the user returns and the keyboard can be used"
            .x(() => device.ReturnToPage(KeyboardReturn.Usable));

        "Then the note is still being written"
            .x(() => device.Writing.ShouldBe(Writing.Note));
    }

    [Scenario]
    public void D_202_Returning_while_reading_the_note_changes_nothing()
    {
        var device = new Device();

        "Given Focus on 'Ideas' after Done and the page in the background"
            .x(() => device.Write("Ideas").Focus("Ideas").TypeInNote("First thoughts").Done().LeavePage());

        "When the user returns and the on-screen keyboard stays closed"
            .x(() => device.ReturnToPage(KeyboardReturn.Closed));

        "Then the note is read as before"
            .x(() =>
            {
                device.Note.ShouldBe("First thoughts");
                device.Writing.ShouldBe(Writing.Nothing);
            });
    }

    [Scenario]
    public void D_202_Returning_without_the_on_screen_keyboard_ends_writing_the_title()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with 'Ideas and plans' typed as its title and the page in the background"
            .x(() => device.Write("Ideas").Focus("Ideas").StartWritingTitle().WriteTitle("Ideas and plans").LeavePage());

        "When the user returns and the on-screen keyboard stays closed"
            .x(() => device.ReturnToPage(KeyboardReturn.Closed));

        "Then the title reads 'Ideas and plans' and nothing is written any more"
            .x(() =>
            {
                device.FocusTitle.ShouldBe("Ideas and plans");
                device.Writing.ShouldBe(Writing.Nothing);
            });
    }

    [Scenario]
    public void D_202_Returning_while_the_paste_question_is_open_keeps_the_question()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with text with headings pasted, the question open and the page in the background"
            .x(() => device.Write("Ideas").Focus("Ideas").PasteInNote(PastedTexts.WithHeadings).LeavePage());

        "When the user returns and the on-screen keyboard stays closed"
            .x(() => device.ReturnToPage(KeyboardReturn.Closed));

        "Then the question is still open while the note is written"
            .x(() =>
            {
                device.PasteQuestion.ShouldBe(PasteQuestion.Asked);
                device.Writing.ShouldBe(Writing.Note);
            });
    }
}
