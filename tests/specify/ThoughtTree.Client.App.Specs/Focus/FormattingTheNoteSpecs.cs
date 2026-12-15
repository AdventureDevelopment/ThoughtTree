using LambdaTale;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Focus;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
public sealed class FormattingTheNoteSpecs
{
    [Scenario]
    public void D_152_Bold_wraps_the_selected_words_in_bold_markers_and_keeps_them_selected()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with the note 'We keep what we connect.' and 'connect' selected"
            .x(() => device.Write("Ideas").Focus("Ideas").WriteNoteWithSelection("We keep what we «connect»."));

        "When the user taps B"
            .x(async () => await device.TapFormatAsync(FormattingCommand.Bold));

        "Then the note holds 'connect' between bold markers, still selected"
            .x(() => device.NoteWithSelection.ShouldBe("We keep what we **«connect»**."));
    }

    [Scenario]
    public void D_152_Bold_on_bold_words_removes_their_markers()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with the note 'We keep what we **connect**.' and the cursor inside the bold words"
            .x(() => device.Write("Ideas").Focus("Ideas").WriteNoteWithSelection("We keep what we **conn‸ect**."));

        "When the user taps B"
            .x(async () => await device.TapFormatAsync(FormattingCommand.Bold));

        "Then the note holds the words without markers and the cursor where it was in them"
            .x(() => device.NoteWithSelection.ShouldBe("We keep what we conn‸ect."));
    }

    [Scenario]
    public void D_152_Bold_without_a_selection_puts_the_cursor_between_new_markers()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with the note 'Read ' and the cursor at its end"
            .x(() => device.Write("Ideas").Focus("Ideas").WriteNoteWithSelection("Read ‸"));

        "When the user taps B"
            .x(async () => await device.TapFormatAsync(FormattingCommand.Bold));

        "Then the cursor sits between two bold markers"
            .x(() => device.NoteWithSelection.ShouldBe("Read **‸**"));
    }

    [Scenario]
    public void D_152_Italic_wraps_the_selected_words_in_one_star()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with the note 'Read slowly.' and 'slowly' selected"
            .x(() => device.Write("Ideas").Focus("Ideas").WriteNoteWithSelection("Read «slowly»."));

        "When the user taps I"
            .x(async () => await device.TapFormatAsync(FormattingCommand.Italic));

        "Then 'slowly' stands between single stars"
            .x(() => device.NoteWithSelection.ShouldBe("Read *«slowly»*."));
    }

    [Scenario]
    public void D_152_Code_wraps_the_selected_words_in_backticks()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with the note 'Use git bisect.' and 'git bisect' selected"
            .x(() => device.Write("Ideas").Focus("Ideas").WriteNoteWithSelection("Use «git bisect»."));

        "When the user taps code"
            .x(async () => await device.TapFormatAsync(FormattingCommand.Code));

        "Then 'git bisect' stands between backticks"
            .x(() => device.NoteWithSelection.ShouldBe("Use `«git bisect»`."));
    }

    [Scenario]
    public void D_152_The_toolbar_shows_the_formats_at_the_cursor()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with the note 'We keep **what we *connect***.'"
            .x(() => device.Write("Ideas").Focus("Ideas"));

        "When the cursor stands in the italic words inside the bold ones"
            .x(() => device.WriteNoteWithSelection("We keep **what we *conn‸ect***."));

        "Then B and I show as pressed and strikethrough does not"
            .x(() =>
            {
                device.ShowsFormatPressed(FormattingCommand.Bold).ShouldBeTrue();
                device.ShowsFormatPressed(FormattingCommand.Italic).ShouldBeTrue();
                device.ShowsFormatPressed(FormattingCommand.Strikethrough).ShouldBeFalse();
            });
    }

    [Scenario]
    public void D_152_A_bulleted_list_starts_on_the_line_with_the_cursor()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with the note 'Ways to review:\\nOwn words' and the cursor on the second line"
            .x(() => device.Write("Ideas").Focus("Ideas").WriteNoteWithSelection("Ways to review:\nOwn‸ words"));

        "When the user taps the bulleted list"
            .x(async () => await device.TapFormatAsync(FormattingCommand.BulletList));

        "Then the second line is a list line and the cursor stays in its words"
            .x(() => device.NoteWithSelection.ShouldBe("Ways to review:\n- Own‸ words"));
    }

    [Scenario]
    public void D_152_A_numbered_list_numbers_every_selected_line()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with the note 'Read\\nClose the book\\nWrite' all selected"
            .x(() => device.Write("Ideas").Focus("Ideas").WriteNoteWithSelection("«Read\nClose the book\nWrite»"));

        "When the user taps the numbered list"
            .x(async () => await device.TapFormatAsync(FormattingCommand.NumberedList));

        "Then the lines are numbered one to three"
            .x(() => device.Note.ShouldBe("1. Read\n2. Close the book\n3. Write"));
    }

    [Scenario]
    public void D_152_A_list_line_tapped_as_list_again_becomes_a_plain_line()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with the note '- Own words' and the cursor in it"
            .x(() => device.Write("Ideas").Focus("Ideas").WriteNoteWithSelection("- Own‸ words"));

        "When the user taps the bulleted list"
            .x(async () => await device.TapFormatAsync(FormattingCommand.BulletList));

        "Then the line has no list marker"
            .x(() => device.NoteWithSelection.ShouldBe("Own‸ words"));
    }

    [Scenario]
    public void D_152_Indent_nests_a_list_line_under_the_one_above()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with the list '- Own words\\n- Out loud' and the cursor on 'Out loud'"
            .x(() => device.Write("Ideas").Focus("Ideas").WriteNoteWithSelection("- Own words\n- Out‸ loud"));

        "When the user taps indent"
            .x(async () => await device.TapFormatAsync(FormattingCommand.Indent));

        "Then 'Out loud' is a nested list line under 'Own words'"
            .x(() => device.NoteWithSelection.ShouldBe("- Own words\n  - Out‸ loud"));
    }

    [Scenario]
    public void D_152_Outdent_brings_a_nested_list_line_back_to_the_level_above()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with the list '- Own words\\n  - Out loud' and the cursor on 'Out loud'"
            .x(() => device.Write("Ideas").Focus("Ideas").WriteNoteWithSelection("- Own words\n  - Out‸ loud"));

        "When the user taps outdent"
            .x(async () => await device.TapFormatAsync(FormattingCommand.Outdent));

        "Then 'Out loud' is a list line on the first level again"
            .x(() => device.NoteWithSelection.ShouldBe("- Own words\n- Out‸ loud"));
    }

    [Scenario]
    public void D_152_Indent_and_outdent_are_unavailable_outside_a_list_line()
    {
        var device = new Device();

        "Given Focus on 'Ideas'"
            .x(() => device.Write("Ideas").Focus("Ideas"));

        "When the cursor stands in a line that is no list line"
            .x(() => device.WriteNoteWithSelection("Own‸ words"));

        "Then indent and outdent show as unavailable and bold as available"
            .x(() =>
            {
                device.ShowsFormatAvailable(FormattingCommand.Indent).ShouldBeFalse();
                device.ShowsFormatAvailable(FormattingCommand.Outdent).ShouldBeFalse();
                device.ShowsFormatAvailable(FormattingCommand.Bold).ShouldBeTrue();
            });
    }

    [Scenario]
    public void D_152_Heading_turns_the_line_with_the_cursor_into_a_heading()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with the note 'Where it sticks' and the cursor in it"
            .x(() => device.Write("Ideas").Focus("Ideas").WriteNoteWithSelection("Where‸ it sticks"));

        "When the user taps H"
            .x(async () => await device.TapFormatAsync(FormattingCommand.Heading));

        "Then the line starts with the heading marker"
            .x(() => device.NoteWithSelection.ShouldBe("## Where‸ it sticks"));
    }

    [Scenario]
    public void D_152_Quote_marks_the_line_with_the_cursor_as_a_quote()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with the note 'Writing is thinking.' and the cursor in it"
            .x(() => device.Write("Ideas").Focus("Ideas").WriteNoteWithSelection("Writing‸ is thinking."));

        "When the user taps the quote"
            .x(async () => await device.TapFormatAsync(FormattingCommand.Quote));

        "Then the line starts with the quote marker"
            .x(() => device.NoteWithSelection.ShouldBe("> Writing‸ is thinking."));
    }

    [Scenario]
    public void D_152_A_web_link_wraps_the_selected_words_and_selects_the_address_to_type()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with the note 'See the talk.' and 'the talk' selected"
            .x(() => device.Write("Ideas").Focus("Ideas").WriteNoteWithSelection("See «the talk»."));

        "When the user taps the web link"
            .x(async () => await device.TapFormatAsync(FormattingCommand.WebLink));

        "Then the words are the link's text and its address is selected"
            .x(() => device.NoteWithSelection.ShouldBe("See [the talk](«https://»)."));
    }

    [Scenario]
    public void D_152_A_web_link_on_a_selected_web_address_puts_the_address_in_the_link_and_the_cursor_in_its_empty_text()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with the note 'See https://example.org today.' and the address selected"
            .x(() => device.Write("Ideas").Focus("Ideas").WriteNoteWithSelection("See «https://example.org» today."));

        "When the user taps the web link"
            .x(async () => await device.TapFormatAsync(FormattingCommand.WebLink));

        "Then the address is the link's address and the cursor stands in the link's empty text"
            .x(() => device.NoteWithSelection.ShouldBe("See [‸](https://example.org) today."));
    }

    [Scenario]
    public void D_152_A_web_link_on_a_selected_mail_address_link_puts_it_in_the_link()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with the note 'Write to mailto:team@example.org' and the mail link selected"
            .x(() => device.Write("Ideas").Focus("Ideas").WriteNoteWithSelection("Write to «mailto:team@example.org»"));

        "When the user taps the web link"
            .x(async () => await device.TapFormatAsync(FormattingCommand.WebLink));

        "Then the mail link is the link's address and the cursor stands in the link's empty text"
            .x(() => device.NoteWithSelection.ShouldBe("Write to [‸](mailto:team@example.org)"));
    }

    [Scenario]
    public void D_152_A_divider_goes_on_its_own_line_below_the_cursor_line()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with the note 'Part one' and the cursor at its end"
            .x(() => device.Write("Ideas").Focus("Ideas").WriteNoteWithSelection("Part one‸"));

        "When the user taps the divider"
            .x(async () => await device.TapFormatAsync(FormattingCommand.Divider));

        "Then a divider line follows, with an empty line before it, and the cursor on the line after it"
            .x(() => device.NoteWithSelection.ShouldBe("Part one\n\n---\n‸"));
    }

    [Scenario]
    public void D_152_A_table_inserts_two_columns_with_a_header_row()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with an empty note"
            .x(() => device.Write("Ideas").Focus("Ideas").WriteNoteWithSelection("‸"));

        "When the user taps the table"
            .x(async () => await device.TapFormatAsync(FormattingCommand.Table));

        "Then the note holds a table of two columns and the cursor in its first cell"
            .x(() => device.NoteWithSelection.ShouldBe("| ‸ |  |\n| --- | --- |\n|  |  |"));
    }

    [Scenario]
    public void D_152_The_second_toolbar_row_starts_closed_each_time_writing_starts()
    {
        var device = new Device();

        "Given Focus on 'Ideas' while writing the note with the second toolbar row opened"
            .x(() => device.Write("Ideas").Focus("Ideas").WriteNoteWithSelection("Read‸").ToggleSecondToolbarRow());

        "When the user leaves the note and starts writing it again"
            .x(() => device.LeaveNoteWriting().WriteNoteWithSelection("Read‸"));

        "Then the second row is closed"
            .x(() => device.SecondToolbarRow.ShouldBe(SecondRow.Closed));
    }
}
