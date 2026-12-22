using ThoughtTree.Contracts.Export;

namespace ThoughtTree.Contracts.Properties.Export;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-089")]
public sealed class PrintingRules
{
    [Fact]
    public void Readable_items_and_documents_print_without_titles_or_notes()
    {
        var item = new ReadableItem(0, "secret-title", "secret-note");

        string[] printed = [item.ToString(), new ReadDocument.Own([item]).ToString()];

        printed.ShouldAllBe(text => !text.Contains("secret"));
    }
}
