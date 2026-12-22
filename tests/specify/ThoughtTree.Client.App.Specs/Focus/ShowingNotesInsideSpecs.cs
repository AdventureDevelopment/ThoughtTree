using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Focus;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-072")]
public sealed class ShowingNotesInsideSpecs
{
    [Scenario]
    public void D_202_D_155_Focus_shows_the_whole_note_of_each_item_inside()
    {
        var device = new Device();

        "Given 'Ideas' with 'Draft' inside, and 'Draft' with the note 'Sketch it first.\\nThen write.'"
            .x(() => device.Write("Ideas", "  Draft").Focus("Ideas").Focus("Draft").TypeInNote("Sketch it first.\nThen write.").GoBack().GoBack());

        "When the user focuses 'Ideas'"
            .x(() => device.Focus("Ideas"));

        "Then 'Draft' shows its whole note under it"
            .x(() => device.NoteTextUnder("Draft").ShouldBe("Sketch it first.\nThen write."));
    }

    [Scenario]
    public void D_202_The_whole_note_of_an_item_inside_reads_formatted()
    {
        var device = new Device();

        "Given 'Ideas' with 'Draft' inside, and 'Draft' with a note of a quote, a list and a paragraph"
            .x(() => device.Write("Ideas", "  Draft").Focus("Ideas").Focus("Draft")
                .TypeInNote("> Right after reading\n\n- Close the *book*\n\nThen *write*.").GoBack().GoBack());

        "When the user focuses 'Ideas'"
            .x(() => device.Focus("Ideas"));

        "Then 'Draft' shows its whole note formatted"
            .x(() => device.NoteMarkupUnder("Draft").ShouldBe(
                "<blockquote><p>Right after reading</p></blockquote><ul><li><p>Close the <em>book</em></p></li></ul><p>Then <em>write</em>.</p>"));
    }
}
