using System.Text;
using LambdaTale;
using ThoughtTree.Client.App.Export.Formats;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Export;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-052")]
public sealed class ReadingDamagedFilesSpecs
{
    private const string Start = "<opml><body><outline text=\"Ideas\" _note=\"A note\"><outline text=\"Draft\" color=\"red\">";

    [Scenario]
    [InlineData("", "0 Ideas: A note\n1 Draft: ")]
    [InlineData("<outline text=\"Hal", "0 Ideas: A note\n1 Draft: ")]
    [InlineData("<outline text=\"Whole\"><outli", "0 Ideas: A note\n1 Draft: \n2 Whole: ")]
    [InlineData("</outline><outline text=\"a&nbsp;b\"/></outline></body></opml>", "0 Ideas: A note\n1 Draft: ")]
    [InlineData("</body></opml>", "0 Ideas: A note\n1 Draft: ")]
    public void D_204_What_was_read_whole_before_the_damage_is_kept(string rest, string kept)
    {
        ReadDocument read = default!;

        $"When an OPML file is read whose third outline goes on with '{rest}'"
            .x(() => read = ReadFile.Of(Start + rest));

        "Then it is damaged, with the items whose start was read whole"
            .x(() => ReadFile.Items(read.ShouldBeOfType<ReadDocument.Damaged>()).ShouldBe(kept));

        "And with what they leave out"
            .x(() => ReadFile.LeftOut(read).ShouldBe("color 1"));
    }

    [Scenario]
    [InlineData("<opml><body><outline text=\"Ide")]
    [InlineData("<?xml version=\"1.0\"?><op")]
    [InlineData("<opml vers")]
    public void D_204_A_file_can_be_damaged_before_its_first_item(string content)
    {
        ReadDocument read = default!;

        $"When the file '{content}' is read"
            .x(() => read = ReadFile.Of(content));

        "Then it is damaged and holds no item"
            .x(() => read.ShouldBeOfType<ReadDocument.Damaged>().Items.ShouldBeEmpty());
    }

    [Scenario]
    public void A_file_cut_inside_a_letter_is_damaged_and_not_in_another_encoding()
    {
        ReadDocument read = default!;

        "When an OPML file is read that ends after the first of the two bytes of 'ü'"
            .x(() => read = ReadFile.Of([.. Encoding.UTF8.GetBytes(Start + "</outline><outline text=\"Gr"), 0xC3]));

        "Then it is damaged and holds what came before"
            .x(() => ReadFile.Items(read.ShouldBeOfType<ReadDocument.Damaged>()).ShouldBe("0 Ideas: A note\n1 Draft: "));
    }

    [Scenario]
    public void An_entity_in_an_OPML_file_is_never_expanded()
    {
        ReadDocument read = default!;

        "When an OPML file is read whose document type defines an entity that its title uses"
            .x(() => read = ReadFile.Of("<!DOCTYPE opml [<!ENTITY many \"many\">]>" + "<opml><body><outline text=\"&many;\" /></body></opml>"));

        "Then it is damaged"
            .x(() => read.ShouldBeOfType<ReadDocument.Damaged>());
    }
}
