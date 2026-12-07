using LambdaTale;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Focus;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
public sealed class WritingTheNoteSpecs
{
    [Scenario]
    public void D_151_D_155_Done_saves_the_note_as_plain_text_with_its_lines()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with two lines typed in its note"
            .x(() => device.Write("Ideas").Focus("Ideas").TypeInNote("We keep what we connect.\nMaybe writing is a connection."));

        "When the user taps Done"
            .x(() => device.Done());

        "Then the note keeps both lines and nothing is written any more"
            .x(() =>
            {
                device.Note.ShouldBe("We keep what we connect.\nMaybe writing is a connection.");
                device.Writing.ShouldBe(Writing.Nothing);
                device.Mode.ShouldBe(ScreenMode.Browsing);
            });

        "When the user goes back and focuses 'Ideas' again"
            .x(() => device.GoBack().Focus("Ideas"));

        "Then the note still has both lines"
            .x(() => device.Note.ShouldBe("We keep what we connect.\nMaybe writing is a connection."));
    }

    [Scenario]
    public void D_202_Leaving_the_note_keeps_what_was_written()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with 'First thoughts' typed in its note"
            .x(() => device.Write("Ideas").Focus("Ideas").TypeInNote("First thoughts"));

        "When the user leaves the note"
            .x(() => device.LeaveNote());

        "Then the note reads 'First thoughts' and nothing is written any more"
            .x(() =>
            {
                device.Note.ShouldBe("First thoughts");
                device.Writing.ShouldBe(Writing.Nothing);
            });
    }

    [Scenario]
    public void D_151_Tapping_the_note_again_starts_writing()
    {
        var device = new Device();

        "Given Focus on 'Ideas' after Done"
            .x(() => device.Write("Ideas").Focus("Ideas").Done());

        "When the user taps the note"
            .x(() => device.StartWritingNote());

        "Then the note is written again"
            .x(() => device.Writing.ShouldBe(Writing.Note));
    }
}
