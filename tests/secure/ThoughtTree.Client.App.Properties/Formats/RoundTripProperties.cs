using CsCheck;
using ThoughtTree.Client.App.Formats;
using ThoughtTree.Client.App.Properties.Support;
using ThoughtTree.Client.App.Specs.Support;
using ThoughtTree.Domain.Properties.Support;

namespace ThoughtTree.Client.App.Properties.Formats;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-019")]
[Trait("ADR", "ADR-072")]
[Trait("ADR", "ADR-101")]
public sealed class RoundTripProperties
{
    [Fact]
    public void Generated_branches_hit_the_hard_cases()
    {
        var branches = new List<IReadOnlyList<ReadableItem>>();
        BranchGen.Any.SampleFixed(branches.Add);

        branches.Count(branch => branch.Any(item => item.Depth > 7)).ShouldBeGreaterThan(branches.Count / 10);
        branches.Count(branch => branch.Zip(branch.Skip(1)).Any(pair => pair.First.Depth > 6 && pair.Second.Depth is > 0 and < 6)).ShouldBeGreaterThan(branches.Count / 20);
        branches.Count(branch => branch.Any(item => item.Note.Length > 0 && item.Note.All(character => character == '\n'))).ShouldBeGreaterThan(branches.Count / 20);
        branches.Count(branch => branch.Any(item => item.Title.Length == 0)).ShouldBeGreaterThan(branches.Count / 10);
    }

    [Fact]
    public void A_branch_without_headings_or_open_code_blocks_in_notes_comes_back_exactly_from_Markdown() =>
        BranchGen.KeptExactly.SampleFixed(branch => ItemsOf(ReadFile.Of(MarkdownDocument.Write(branch))).ShouldBe(branch));

    [Fact]
    public void Every_branch_keeps_its_shape_and_titles_in_Markdown() =>
        Gen.OneOf(BranchGen.Any, BranchGen.OfMarkdownCharacters).SampleFixed(branch =>
            ItemsOf(ReadFile.Of(MarkdownDocument.Write(branch))).Select(item => (item.Depth, item.Title)).ShouldBe(branch.Select(item => (item.Depth, item.Title))));

    [Fact]
    public void A_second_round_through_Markdown_changes_nothing() =>
        Gen.OneOf(BranchGen.Any, BranchGen.OfMarkdownCharacters).SampleFixed(branch =>
        {
            var file = MarkdownDocument.Write(branch);
            MarkdownDocument.Write(ItemsOf(ReadFile.Of(file))).ShouldBe(file);
        });

    [Fact]
    public void Every_branch_comes_back_exactly_from_OPML() =>
        BranchGen.Any.SampleFixed(branch => ItemsOf(ReadFile.Of(OpmlDocument.Write(branch))).ShouldBe(branch));

    [Fact]
    public void Characters_XML_cannot_hold_are_replaced_once_and_then_stay()
    {
        Gen.Char.Array[0, 40].Select(characters => new string(characters)).SampleFixed(text =>
        {
            var file = OpmlDocument.Write([new ReadableItem(0, text, text)]);
            OpmlDocument.Write(ItemsOf(ReadFile.Of(file))).ShouldBe(file);
        });
    }

    private static IReadOnlyList<ReadableItem> ItemsOf(ReadDocument document) => document.ShouldBeOfType<ReadDocument.Outline>().Items;
}
