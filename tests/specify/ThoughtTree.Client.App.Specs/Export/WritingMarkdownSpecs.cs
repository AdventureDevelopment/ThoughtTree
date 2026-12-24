using LambdaTale;
using ThoughtTree.Client.App.Export.Formats;

namespace ThoughtTree.Client.App.Specs.Export;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-019")]
[Trait("ADR", "ADR-072")]
[Trait("ADR", "ADR-080")]
[Trait("ADR", "ADR-101")]
public sealed class WritingMarkdownSpecs
{
    [Scenario]
    public void D_185_Each_item_is_a_heading_of_its_level_with_its_note_under_it()
    {
        IReadOnlyList<ReadableItem> branch = [];
        var file = "";

        "Given 'The product' with a note, and 'Zotero connection' with a note and 'Privacy' inside it"
            .x(() => branch =
            [
                new(0, "The product", "Me: information architecture"),
                new(1, "Zotero connection", "- Source management,\n- there and back!"),
                new(1, "Privacy", ""),
            ]);

        "When the branch is written as one Markdown document"
            .x(() => file = MarkdownDocument.Write(branch));

        "Then the file starts with ThoughtTree's property block and holds a heading and the note for each item"
            .x(() => file.ShouldBe("""
                ---
                thoughttree-document: 1
                ---

                # The product

                Me: information architecture

                ## Zotero connection

                - Source management,
                - there and back!

                ## Privacy

                """));
    }

    [Scenario]
    public void Items_deeper_than_six_levels_are_nested_lists_that_a_comment_introduces()
    {
        IReadOnlyList<ReadableItem> branch = [];
        var file = "";

        "Given a branch whose levels seven and eight hold items with notes"
            .x(() => branch =
            [
                .. Enumerable.Range(0, 6).Select(depth => new ReadableItem(depth, $"Level {depth + 1}", "")),
                new(6, "Seven", "- a list\n- in the note"),
                new(7, "Eight", "Text"),
                new(6, "Seven again", ""),
                new(1, "Two again", ""),
            ]);

        "When the branch is written as one Markdown document"
            .x(() => file = MarkdownDocument.Write(branch));

        "Then the deep items are list items with their notes indented, and a comment stands before each list"
            .x(() => file[file.IndexOf("###### ", StringComparison.Ordinal)..].ShouldBe("""
                ###### Level 6

                <!-- thoughts -->

                - Seven

                  - a list
                  - in the note

                  <!-- thoughts -->

                  - Eight

                    Text

                - Seven again

                ## Two again

                """));
    }

    [Scenario]
    public void D_185_A_heading_in_a_note_becomes_a_bold_line_and_code_stays_as_it_is()
    {
        var file = "";
        var note = "";

        "Given a note with the heading 'Why' and a code block that holds a line '# comment'"
            .x(() => note = "## Why\n\n```\n# comment\n```");

        "When its item is written as one Markdown document"
            .x(() => file = MarkdownDocument.Write([new ReadableItem(0, "Ideas", note)]));

        "Then the heading is a bold line and the code block is unchanged"
            .x(() => file.ShouldEndWith("# Ideas\n\n**Why**\n\n```\n# comment\n```\n"));
    }

    [Scenario]
    public void An_unclosed_code_block_is_closed_so_that_it_ends_with_its_note()
    {
        var file = "";

        "When 'Ideas', whose note opens a code block and never closes it, is written with 'Draft' inside"
            .x(() => file = MarkdownDocument.Write([new ReadableItem(0, "Ideas", "~~~~\ncode"), new ReadableItem(1, "Draft", "")]));

        "Then the code block is closed before 'Draft'"
            .x(() => file.ShouldEndWith("# Ideas\n\n~~~~\ncode\n~~~~\n\n## Draft\n"));
    }

    [Scenario]
    public void Text_that_looks_like_the_files_own_marks_gets_a_backslash()
    {
        var file = "";

        "When a title that ends in '#' and a note of a bare '##' and the list comment are written"
            .x(() => file = MarkdownDocument.Write([new ReadableItem(0, "Learn C #", "##\n<!-- thoughts -->")]));

        "Then each of them has a backslash before it"
            .x(() => file.ShouldEndWith("# Learn C \\#\n\n\\##\n\\<!-- thoughts -->\n"));
    }

    [Scenario]
    public void Heading_marks_and_stars_inside_a_title_come_back_as_they_were()
    {
        IReadOnlyList<ReadableItem> branch = [new(0, "Or type ## and a title", "## and more"), new(1, "**B** makes words bold, *I* italic", "")];
        var file = "";

        "When titles with '##' and with stars in them are written as one Markdown document"
            .x(() => file = MarkdownDocument.Write(branch));

        "Then reading the document gives the same titles"
            .x(() => MarkdownDocument.Read(file).ShouldBeOfType<ReadDocument.Outline>().Items.Select(item => item.Title).ShouldBe(branch.Select(item => item.Title)));
    }
}
