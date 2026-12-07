using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Focus;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-072")]
public sealed class ShowingNotesInsideSpecs
{
    [Scenario]
    public void D_202_D_155_Focus_shows_the_whole_note_of_each_thought_inside()
    {
        var device = new Device();

        "Given 'Ideas' with 'Draft' inside, and 'Draft' with the note 'Sketch it first.\\nThen write.'"
            .x(() => device.Write("Ideas", "  Draft").Focus("Ideas").Focus("Draft").TypeInNote("Sketch it first.\nThen write.").GoBack().GoBack());

        "When the user focuses 'Ideas'"
            .x(() => device.Focus("Ideas"));

        "Then 'Draft' shows its whole note under it"
            .x(() => device.NoteShownUnder("Draft").ShouldBe("Sketch it first.\nThen write."));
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
