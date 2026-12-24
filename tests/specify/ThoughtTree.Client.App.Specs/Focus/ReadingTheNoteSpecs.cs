using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Focus;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-052")]
public sealed class ReadingTheNoteSpecs
{
    [Scenario]
    public void D_74_The_note_reads_with_bold_italic_strikethrough_and_code()
    {
        var device = new Device();

        "Given Focus on 'Ideas'"
            .x(() => device.Write("Ideas").Focus("Ideas"));

        "When the note says 'We keep **what** we *connect*, ~~not~~ `git` too.'"
            .x(() => device.TypeInNote("We keep **what** we *connect*, ~~not~~ `git` too."));

        "Then the note reads formatted, without its markers"
            .x(() => device.FormattedNote.ShouldBe("<p>We keep <strong>what</strong> we <em>connect</em>, <s>not</s> <code>git</code> too.</p>"));
    }

    [Scenario]
    public void D_74_Bold_and_italic_combine()
    {
        var device = new Device();

        "Given Focus on 'Ideas'"
            .x(() => device.Write("Ideas").Focus("Ideas"));

        "When the note says '***Both*** and **bold *inside***'"
            .x(() => device.TypeInNote("***Both*** and **bold *inside***"));

        "Then the words read bold and italic together"
            .x(() => device.FormattedNote.ShouldBe("<p><em><strong>Both</strong></em> and <strong>bold <em>inside</em></strong></p>"));
    }

    [Scenario]
    public void D_74_Headings_lists_and_quotes_read_as_such()
    {
        var device = new Device();

        "Given Focus on 'Ideas'"
            .x(() => device.Write("Ideas").Focus("Ideas"));

        "When the note holds a heading, a nested bulleted list, a numbered list and a quote"
            .x(() => device.TypeInNote("# What helps\n\n- Own words\n  - out loud\n- Later\n\n1. Read\n2. Write\n\n> Writing is thinking."));

        "Then each reads as a heading, a list with a list inside, a numbered list and a quote"
            .x(() => device.FormattedNote.ShouldBe(
                "<h1>What helps</h1>"
                + "<ul><li><p>Own words</p><ul><li><p>out loud</p></li></ul></li><li><p>Later</p></li></ul>"
                + "<ol><li><p>Read</p></li><li><p>Write</p></li></ol>"
                + "<blockquote><p>Writing is thinking.</p></blockquote>"));
    }

    [Scenario]
    public void D_74_Lines_of_a_paragraph_keep_their_line_breaks()
    {
        var device = new Device();

        "Given Focus on 'Ideas'"
            .x(() => device.Write("Ideas").Focus("Ideas"));

        "When the note has two lines and then a paragraph after an empty line"
            .x(() => device.TypeInNote("First line\nsecond line\n\nNext paragraph"));

        "Then the two lines read as one paragraph with a line break, then the next paragraph"
            .x(() => device.FormattedNote.ShouldBe("<p>First line<br>second line</p><p>Next paragraph</p>"));
    }

    [Scenario]
    public void D_74_A_table_and_a_divider_read_formatted()
    {
        var device = new Device();

        "Given Focus on 'Ideas'"
            .x(() => device.Write("Ideas").Focus("Ideas"));

        "When the note holds a table of two columns and a divider below"
            .x(() => device.TypeInNote("| When | How |\n| --- | --- |\n| Same day | **Own** words |\n\n---\nPick one."));

        "Then the table reads with its header row and the divider as a line"
            .x(() => device.FormattedNote.ShouldBe(
                "<table><tr><th>When</th><th>How</th></tr><tr><td>Same day</td><td><strong>Own</strong> words</td></tr></table><hr><p>Pick one.</p>"));
    }

    [Scenario]
    public void D_74_A_web_link_opens_in_a_new_tab()
    {
        var device = new Device();

        "Given Focus on 'Ideas'"
            .x(() => device.Write("Ideas").Focus("Ideas"));

        "When the note links 'the talk' to a web page"
            .x(() => device.TypeInNote("See [the talk](https://example.org/talk)."));

        "Then 'the talk' reads as a link to that page in a new tab"
            .x(() => device.FormattedNote.ShouldBe("<p>See <a href=\"https://example.org/talk\" new-tab>the talk</a>.</p>"));
    }

    [Scenario]
    public void D_74_A_web_link_without_text_reads_as_its_address()
    {
        var device = new Device();

        "Given Focus on 'Ideas'"
            .x(() => device.Write("Ideas").Focus("Ideas"));

        "When the note links no text to a web page"
            .x(() => device.TypeInNote("See [](https://example.org/talk)."));

        "Then the link reads as its address"
            .x(() => device.FormattedNote.ShouldBe("<p>See <a href=\"https://example.org/talk\" new-tab>https://example.org/talk</a>.</p>"));
    }

    [Scenario]
    public void D_74_A_link_to_another_item_opens_its_Focus_in_the_same_tab()
    {
        var device = new Device();

        "Given Focus on 'Ideas'"
            .x(() => device.Write("Ideas").Focus("Ideas"));

        "When the note links 'notes' to the item with the id 'id-7'"
            .x(() => device.TypeInNote("See [notes](item:id-7)."));

        "Then 'notes' reads as a link to the Focus of that item in the same tab"
            .x(() => device.FormattedNote.ShouldBe("<p>See <a href=\"focus:id-7\">notes</a>.</p>"));
    }

    [Scenario]
    public void A_link_with_another_scheme_reads_as_its_text_only()
    {
        var device = new Device();

        "Given Focus on 'Ideas'"
            .x(() => device.Write("Ideas").Focus("Ideas"));

        "When the note links 'here' to a javascript address and 'there' to a file"
            .x(() => device.TypeInNote("[here](javascript:alert(1)) and [there](file:///etc/passwd)"));

        "Then both read as plain text without a link"
            .x(() => device.FormattedNote.ShouldBe("<p>here and there</p>"));
    }

    [Scenario]
    public void A_picture_reads_as_a_placeholder_with_its_address_and_is_never_loaded()
    {
        var device = new Device();

        "Given Focus on 'Ideas'"
            .x(() => device.Write("Ideas").Focus("Ideas"));

        "When the note holds a picture from a web address"
            .x(() => device.TypeInNote("Look: ![a chart](https://example.org/chart.png)"));

        "Then the note reads a placeholder with the address instead of the picture"
            .x(() => device.FormattedNote.ShouldBe("<p>Look: <picture-placeholder address=\"https://example.org/chart.png\">a chart</picture-placeholder></p>"));
    }

    [Scenario]
    public void D_70_A_backslash_keeps_a_marker_as_typed_text()
    {
        var device = new Device();

        "Given Focus on 'Ideas'"
            .x(() => device.Write("Ideas").Focus("Ideas"));

        "When the note says '\\*not italic\\* and snake_case_name'"
            .x(() => device.TypeInNote("\\*not italic\\* and snake_case_name"));

        "Then the stars and underscores read as typed"
            .x(() => device.FormattedNote.ShouldBe("<p>*not italic* and snake_case_name</p>"));
    }

    [Scenario]
    public void Known_attack_strings_read_as_harmless_text()
    {
        var device = new Device();

        "Given Focus on 'Ideas'"
            .x(() => device.Write("Ideas").Focus("Ideas"));

        "When the note holds each attack string of the collection"
            .x(() => device.TypeInNote(string.Join("\n\n", AttackStrings.All)));

        "Then every one reads as text, with no element, attribute, script address or loaded picture of its own"
            .x(() => device.FormattedNote.ShouldBe(AttackStrings.ReadAsText));
    }

    [Scenario]
    [InlineData("- ", "<ul>")]
    [InlineData("1. ", "<ol>")]
    [InlineData("> ", "<blockquote>")]
    public void A_note_nested_thousands_of_levels_deep_reads_as_text_below_level_100(string marker, string opening)
    {
        var device = new Device();

        "Given Focus on 'Ideas'"
            .x(() => device.Write("Ideas").Focus("Ideas"));

        "When the note repeats a list or quote marker 5,000 times before 'end'"
            .x(() => device.TypeInNote(string.Concat(Enumerable.Repeat(marker, 5_000)) + "end"));

        "Then 100 levels are read"
            .x(() => device.FormattedNote!.Split(opening).Length.ShouldBe(101));

        "And the markers below them stay as text, up to 'end'"
            .x(() => device.NoteReadAsText.ShouldBe(string.Concat(Enumerable.Repeat(marker, 4_900)) + "end"));
    }
}
