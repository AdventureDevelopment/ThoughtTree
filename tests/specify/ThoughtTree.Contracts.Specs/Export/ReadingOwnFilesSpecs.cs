using LambdaTale;
using ThoughtTree.Contracts.Export;

namespace ThoughtTree.Contracts.Specs.Export;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-052")]
[Trait("ADR", "ADR-101")]
public sealed class ReadingOwnFilesSpecs
{
    private const string OpmlStart = """<opml version="2.0" xmlns:thoughttree="urn:thoughttree:opml" thoughttree:document="1">""";

    [Scenario]
    public void D_185_The_property_block_is_recognised_among_properties_another_app_added()
    {
        var read = "";

        "When a file is read whose block another app reordered, quoted and extended"
            .x(() => read = Shown(MarkdownDocument.Read("---\r\ntags: [product]\r\nthoughttree-document: \"1\"\r\n---\r\n\r\n# Ideas\r\n\r\nA note\r\n")));

        "Then its item is read"
            .x(() => read.ShouldBe("0 Ideas: A note"));
    }

    [Scenario]
    public void A_file_without_the_property_is_not_from_ThoughtTree()
    {
        ReadDocument read = default!;

        "When a file is read that starts with a divider and a heading"
            .x(() => read = MarkdownDocument.Read("---\n\n# Ideas\n"));

        "Then it is not from ThoughtTree"
            .x(() => read.ShouldBeOfType<ReadDocument.NotOwn>());
    }

    [Scenario]
    public void A_file_of_a_newer_format_version_is_told_apart()
    {
        ReadDocument markdown = default!;
        ReadDocument opml = default!;

        "When a Markdown and an OPML file of format version 2 are read"
            .x(() =>
            {
                markdown = MarkdownDocument.Read("---\nthoughttree-document: 2\n---\n\n# Ideas\n");
                opml = OpmlDocument.Read("""<opml version="2.0" xmlns:t="urn:thoughttree:opml" t:document="2"><body /></opml>""");
            });

        "Then both are from a newer version"
            .x(() =>
            {
                markdown.ShouldBeOfType<ReadDocument.NewerVersion>();
                opml.ShouldBeOfType<ReadDocument.NewerVersion>();
            });
    }

    [Scenario]
    public void An_OPML_file_that_breaks_off_is_damaged_at_its_line()
    {
        ReadDocument read = default!;

        "When an OPML file is read that ends in its third line"
            .x(() => read = OpmlDocument.Read(OpmlStart + "\n<body>\n<outline text=\"Ideas\">"));

        "Then it is damaged at line 3"
            .x(() => read.ShouldBe(new ReadDocument.Damaged(3)));
    }

    [Scenario]
    public void An_entity_in_an_OPML_file_is_never_expanded()
    {
        ReadDocument read = default!;

        "When an OPML file is read whose document type defines an entity that its title uses"
            .x(() => read = OpmlDocument.Read("<!DOCTYPE opml [<!ENTITY many \"many\">]>" + OpmlStart + "<body><outline text=\"&many;\" /></body></opml>"));

        "Then it is damaged"
            .x(() => read.ShouldBeOfType<ReadDocument.Damaged>());
    }

    private static string Shown(ReadDocument document) =>
        string.Join('\n', document.ShouldBeOfType<ReadDocument.Own>().Items.Select(item => $"{item.Depth} {item.Title}: {item.Note}"));
}
