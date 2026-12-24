using ThoughtTree.Client.App.Export.Formats;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Properties.Export;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-089")]
public sealed class PrintingRules
{
    [Fact]
    public void Readable_items_and_documents_print_without_titles_or_notes()
    {
        var item = new ReadableItem(0, "secret-title", "secret-note");

        string[] printed = [item.ToString(), .. Documents(item).Select(document => document.ToString())];

        printed.ShouldAllBe(text => !text.Contains("secret"));
    }

    [Fact]
    public void Sections_and_details_print_without_their_words()
    {
        var section = new HeadingSection(1, "secret-title", "secret-text");

        string[] printed = [section.ToString(), new HeadingSections("secret-lead", [section]).ToString(), new LeftOutDetail(new DetailKind("secret-kind"), new ItemCount(1)).ToString()];

        printed.ShouldAllBe(text => !text.Contains("secret"));
    }

    private static ReadDocument[] Documents(ReadableItem item)
    {
        LeftOutDetail[] leftOut = [new(new DetailKind("secret-kind"), new ItemCount(1))];
        return
        [
            new ReadDocument.Outline([item], "secret-lead", leftOut),
            new ReadDocument.Text("secret-text", new HeadingSections("secret-lead", []), leftOut),
            new ReadDocument.Damaged([item], leftOut),
            new ReadDocument.OtherEncoding("secret-encoding"),
        ];
    }
}
