using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Import;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-087")]
public sealed class DividingLongTextsSpecs
{
    private const string Emoji = "\U0001F468\u200D\U0001F469\u200D\U0001F467";

    private static readonly string LongLine = new('a', 49_990);

    [Scenario]
    public void D_204_The_rest_of_a_long_note_goes_into_numbered_items_first_inside()
    {
        var device = new Device();

        "Given 'Ideas'"
            .x(() => device.Write("Ideas"));

        "When the user imports an item with a note of three long paragraphs and an item inside, and expands all"
            .x(async () => await device.ImportFileAndExpandAllAsync("Ideas", "a.opml", Opml("Meeting", $"{LongLine}\n\n{LongLine}\n\n{LongLine}", "Inside")));

        "Then the parts stand first inside it, numbered"
            .x(() => device.Outline.ShouldBe("- Ideas\n  - Meeting\n    - Meeting (2)\n    - Meeting (3)\n    - Inside\n    - Report"));

        "And each holds its paragraph, without the empty line at the cut"
            .x(() => (device.StoredNoteOf("Meeting (2)"), device.StoredNoteOf("Meeting (3)")).ShouldBe((LongLine, LongLine)));
    }

    [Scenario]
    public void D_204_The_rest_of_a_long_title_is_the_next_title_before_the_rest_of_the_note()
    {
        var device = new Device();
        var words = new string('w', 990);

        "Given 'Ideas'"
            .x(() => device.Write("Ideas"));

        "When the user imports an item whose title and note are both too long, and expands all"
            .x(async () => await device.ImportFileAndExpandAllAsync("Ideas", "a.opml", Opml($"{words} and the rest of it", $"{LongLine}\n\n{LongLine}")));

        "Then the title is cut at a space and its rest comes before the rest of the note"
            .x(() => device.Outline.ShouldBe($"- Ideas\n  - {words} and the\n    - rest of it\n    - {words} and (2)\n    - Report"));

        "And the report names both"
            .x(() => device.StoredNoteOf("Report").ShouldBe($"From a.opml\n\nDivided:\n\n- title of {words[..40]}…: 2 parts\n- note of {words[..40]}…: 2 parts"));
    }

    [Scenario]
    [InlineData("a line break when there is no empty line", "\nshort line ", "\n")]
    [InlineData("a space when there is no line break", " short word ", " ")]
    public void D_204_A_note_without_an_empty_line_is_cut_at(string cut, string end, string lost)
    {
        var device = new Device();
        var second = "";

        "Given 'Ideas'"
            .x(() => device.Write("Ideas"));

        $"When the user imports a note that must be cut at {cut}, and expands all"
            .x(async () =>
            {
                await device.ImportFileAndExpandAllAsync("Ideas", "a.opml", Opml("A", LongLine + end + new string('b', 50)));
                second = device.StoredNoteOf("A (2)");
            });

        "Then the parts together are the note, but for the cut"
            .x(() => (device.StoredNoteOf("A") + lost + second).ShouldBe(LongLine + end + new string('b', 50)));
    }

    [Scenario]
    [InlineData("```\n", "x\n\ny\n```")]
    [InlineData("| a | b |\n| - | - |\n", "| c | d |\n| e | f |")]
    public void D_204_A_code_block_or_table_is_not_cut(string start, string rest)
    {
        var device = new Device();
        var before = new string('a', 49_985) + "\nline";

        "Given 'Ideas'"
            .x(() => device.Write("Ideas"));

        "When the user imports a note whose limit falls into a block, and expands all"
            .x(async () => await device.ImportFileAndExpandAllAsync("Ideas", "a.opml", Opml("A", $"{before}\n{start}{rest}")));

        "Then the whole block goes into the second part"
            .x(() => device.StoredNoteOf("A (2)").ShouldBe(start + rest));
    }

    [Scenario]
    public void D_204_A_text_without_any_gap_is_cut_at_the_limit_but_never_inside_an_emoji()
    {
        var device = new Device();
        var letters = new string('a', 998);

        "Given 'Ideas'"
            .x(() => device.Write("Ideas"));

        "When the user imports a title without spaces that has an emoji of five characters at the limit, and expands all"
            .x(async () => await device.ImportFileAndExpandAllAsync("Ideas", "a.opml", Opml(letters + Emoji + "b", "")));

        "Then the emoji stays whole in the second title"
            .x(() => device.Outline.ShouldBe($"- Ideas\n  - {letters}\n    - {Emoji}b\n    - Report"));
    }

    [Scenario]
    public void D_204_A_long_title_leaves_room_for_the_number_of_its_note()
    {
        var device = new Device();
        var title = new string('t', 996) + " end";

        "Given 'Ideas'"
            .x(() => device.Write("Ideas"));

        "When the user imports an item with a title of 1,000 characters and a note that is too long, and expands all"
            .x(async () => await device.ImportFileAndExpandAllAsync("Ideas", "a.opml", Opml(title, $"{LongLine}\n\n{LongLine}")));

        "Then the second part's title is shortened at a word"
            .x(() => device.Outline.ShouldContain($"    - {new string('t', 996)} (2)\n"));
    }

    private static string Opml(string title, string note, string? inside = null) =>
        $"<opml><body><outline text=\"{title}\" _note=\"{note.Replace("\n", "&#10;", StringComparison.Ordinal)}\">{(inside is null ? "" : $"<outline text=\"{inside}\"/>")}</outline></body></opml>";
}
