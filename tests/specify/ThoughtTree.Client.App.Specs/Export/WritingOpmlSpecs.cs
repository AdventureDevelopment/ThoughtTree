using LambdaTale;
using ThoughtTree.Client.App.Export.Formats;

namespace ThoughtTree.Client.App.Specs.Export;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-019")]
[Trait("ADR", "ADR-080")]
[Trait("ADR", "ADR-101")]
public sealed class WritingOpmlSpecs
{
    [Scenario]
    public void D_180_Each_item_is_an_outline_element_with_its_title_and_note()
    {
        IReadOnlyList<ReadableItem> branch = [];
        var file = "";

        "Given 'The product' with 'Privacy' inside it, whose note has two lines, and 'Sync & more' after that"
            .x(() => branch = [new(0, "The product", ""), new(1, "Privacy", "One\nTwo"), new(1, "Sync & more", "")]);

        "When the branch is written as OPML"
            .x(() => file = OpmlDocument.Write(branch));

        "Then the file nests the items without indentation and says only that ThoughtTree wrote it, in version 1"
            .x(() => file.ShouldBe(
                """<?xml version="1.0" encoding="utf-8"?><opml version="2.0" thoughttree:document="1" xmlns:thoughttree="urn:thoughttree:opml">"""
                + "<head><title>The product</title></head><body>"
                + """<outline text="The product"><outline text="Privacy" _note="One&#xA;Two" /><outline text="Sync &amp; more" /></outline></body></opml>"""));
    }
}
