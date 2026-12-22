using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
public sealed class ShowingNoteLinesSpecs
{
    [Scenario]
    public void D_42_The_note_s_first_line_reads_formatted_under_the_row()
    {
        var device = new Device();

        "Given 'Ideas' with the note 'Ask a question **first**, then *read*.'"
            .x(() => device.Write("Ideas").Focus("Ideas").TypeInNote("Ask a question **first**, then *read*."));

        "When the user goes back to the outline"
            .x(() => device.GoBack());

        "Then the line under 'Ideas' reads formatted, without its markers"
            .x(() => device.NoteMarkupUnder("Ideas").ShouldBe("<p>Ask a question <strong>first</strong>, then <em>read</em>.</p>"));
    }

    [Scenario]
    public void D_42_A_quote_and_a_list_marker_are_dropped_from_the_line_under_a_row()
    {
        var device = new Device();

        "Given 'Ideas' with a note that starts with a quoted list line '> - Own **words**'"
            .x(() => device.Write("Ideas").Focus("Ideas").TypeInNote("> - Own **words**"));

        "When the user goes back to the outline"
            .x(() => device.GoBack());

        "Then the line under 'Ideas' reads 'Own words' without the quote and list markers"
            .x(() => device.NoteMarkupUnder("Ideas").ShouldBe("<p>Own <strong>words</strong></p>"));
    }

    [Scenario]
    public void D_42_A_table_row_under_a_row_shows_as_typed()
    {
        var device = new Device();

        "Given 'Ideas' with a note that starts with the table row '| Name | Age | 42 |'"
            .x(() => device.Write("Ideas").Focus("Ideas").TypeInNote("| Name | Age | 42 |"));

        "When the user goes back to the outline"
            .x(() => device.GoBack());

        "Then the line under 'Ideas' shows the row as typed"
            .x(() => device.NoteMarkupUnder("Ideas").ShouldBe("<p>| Name | Age | 42 |</p>"));
    }

    [Scenario]
    public void D_42_Lines_of_markers_only_are_skipped_under_a_row()
    {
        var device = new Device();

        "Given 'Ideas' with a note of a divider, a code fence and then 'Pick one.'"
            .x(() => device.Write("Ideas").Focus("Ideas").TypeInNote("---\n```\nPick one."));

        "When the user goes back to the outline"
            .x(() => device.GoBack());

        "Then the line under 'Ideas' shows the first line with text"
            .x(() => device.NoteMarkupUnder("Ideas").ShouldBe("<p>Pick one.</p>"));
    }
}
