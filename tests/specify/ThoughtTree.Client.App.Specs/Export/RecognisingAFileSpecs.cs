using System.Text;
using LambdaTale;
using ThoughtTree.Client.App.Export.Formats;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Export;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-019")]
[Trait("ADR", "ADR-052")]
public sealed class RecognisingAFileSpecs
{
    private const string Umlaut = "<opml><body><outline text=\"Grüße\"/></body></opml>";

    [Scenario]
    [InlineData("")]
    [InlineData(" \n\n\t\n")]
    [InlineData("---\ntags: [a]\n---\n")]
    [InlineData("---\nthoughttree-document: 1\n---\n")]
    [InlineData("<opml version=\"2.0\"><head/><body></body></opml>")]
    public void D_204_A_file_without_items_or_text_is_empty(string content)
    {
        ReadDocument read = default!;

        $"When the file '{content.ReplaceLineEndings("↵")}' is read"
            .x(() => read = ReadFile.Of(content));

        "Then it is empty"
            .x(() => read.ShouldBeOfType<ReadDocument.Empty>());
    }

    [Scenario]
    [InlineData("%PDF-1.7\n\0\u0001 binary")]
    [InlineData("PK\u0003\u0004 a zip")]
    [InlineData("<?xml version=\"1.0\"?><html><body>Hi</body></html>")]
    public void D_204_Binary_files_and_other_XML_are_neither_format(string content)
    {
        ReadDocument read = default!;

        "When such a file is read"
            .x(() => read = ReadFile.Of(content));

        "Then it is neither Markdown nor OPML"
            .x(() => read.ShouldBeOfType<ReadDocument.NeitherFormat>());
    }

    [Scenario]
    public void The_content_decides_the_format_also_after_a_comment()
    {
        ReadDocument read = default!;

        "When a file is read that starts with an XML comment and an OPML root without an XML declaration"
            .x(() => read = ReadFile.Of("<!-- made by hand -->\n<opml><body><outline text=\"Ideas\"/></body></opml>"));

        "Then it is read as OPML"
            .x(() => ReadFile.Items(read).ShouldBe("0 Ideas: "));
    }

    [Scenario]
    public void Markdown_that_starts_with_HTML_is_Markdown()
    {
        ReadDocument read = default!;

        "When a file is read that starts with an HTML element"
            .x(() => read = ReadFile.Of("<div align=\"center\">\n\n# Title\n"));

        "Then it is read as text"
            .x(() => read.ShouldBeOfType<ReadDocument.Text>());
    }

    [Scenario]
    public void Unicode_files_are_read_with_and_without_a_byte_order_mark()
    {
        IReadOnlyList<string> read = [];

        "When the same OPML file is read in UTF-8, with its mark, and in UTF-16 of both byte orders with their marks, one of them naming UTF-16"
            .x(() => read = new[]
            {
                Encoding.UTF8.GetBytes(Umlaut),
                [.. Encoding.UTF8.Preamble, .. Encoding.UTF8.GetBytes(Umlaut)],
                [.. Encoding.Unicode.Preamble, .. Encoding.Unicode.GetBytes("<?xml version=\"1.0\" encoding=\"utf-16\"?>" + Umlaut)],
                [.. Encoding.BigEndianUnicode.Preamble, .. Encoding.BigEndianUnicode.GetBytes(Umlaut)],
            }.Select(content => ReadFile.Items(ReadFile.Of(content))).ToList());

        "Then each gives the same item"
            .x(() => read.ShouldAllBe(items => items == "0 Grüße: "));
    }

    [Scenario]
    public void D_204_An_encoding_the_file_names_is_told_with_its_name()
    {
        ReadDocument read = default!;

        "When an OPML file in windows-1252 is read that names it"
            .x(() => read = ReadFile.Of(Encoding.Latin1.GetBytes("<?xml version='1.0' encoding='windows-1252'?>" + Umlaut)));

        "Then the name is told"
            .x(() => read.ShouldBe(new ReadDocument.OtherEncoding("windows-1252")));
    }

    [Scenario]
    public void D_204_Letters_that_are_not_UTF_8_are_told_without_a_name()
    {
        IReadOnlyList<ReadDocument> read = [];

        "When a Markdown file in Latin-1 is read, and an OPML file in Latin-1 that says UTF-8"
            .x(() => read =
            [
                ReadFile.Of(Encoding.Latin1.GetBytes("# Grüße\n")),
                ReadFile.Of(Encoding.Latin1.GetBytes("<?xml version='1.0' encoding='UTF-8'?>" + Umlaut)),
            ]);

        "Then both are in another encoding that no name tells"
            .x(() => read.ShouldAllBe(document => document.Equals(new ReadDocument.OtherEncoding(null))));
    }

    [Scenario]
    public void A_file_is_not_asked_about_an_encoding_its_letters_do_not_need()
    {
        ReadDocument read = default!;

        "When an OPML file is read that names windows-1252 and holds only plain English letters"
            .x(() => read = ReadFile.Of("<?xml version='1.0' encoding='windows-1252'?><opml><body><outline text=\"Ideas\"/></body></opml>"));

        "Then it is read"
            .x(() => ReadFile.Items(read).ShouldBe("0 Ideas: "));
    }
}
