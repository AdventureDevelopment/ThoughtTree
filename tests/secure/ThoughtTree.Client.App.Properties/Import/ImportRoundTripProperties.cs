using CsCheck;
using ThoughtTree.Client.App.Export;
using ThoughtTree.Client.App.Export.Formats;
using ThoughtTree.Client.App.Properties.Export;
using ThoughtTree.Client.App.Specs.Support;
using ThoughtTree.Domain.Properties.Support;

namespace ThoughtTree.Client.App.Properties.Import;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-019")]
[Trait("ADR", "ADR-072")]
public sealed class ImportRoundTripProperties
{
    private const string Top = "Top of the branch";

    private const string Report = "Report";

    private const int LevelsBeforeTheBranch = 90;

    private const int Samples = 60;

    [Fact]
    public void D_204_A_branch_exported_imported_and_exported_again_gives_the_same_file() =>
        Gen.Select(BranchGen.Any, Gen.Enum<FormatChoice>()).SampleFixed(
            sample =>
            {
                var first = AfterImporting(OpmlDocument.Write(UnderOneTop(sample.Item1, 1)), "first.opml", sample.Item2);
                var second = AfterImporting(first.File, NameFor(sample.Item2), sample.Item2);
                var third = AfterImporting(second.File, NameFor(sample.Item2), sample.Item2);

                first.Outline.ShouldNotContain(Report);
                second.Outline.ShouldBe(first.Outline);
                third.ShouldBe(second);
            },
            Samples);

    [Fact]
    public void D_204_Items_too_deep_become_a_list_once_which_then_stays_as_it_is() =>
        BranchGen.KeptExactly.SampleFixed(
            branch =>
            {
                var chain = Enumerable.Range(1, LevelsBeforeTheBranch).Select(depth => new ReadableItem(depth, $"Step {depth}", ""));
                var deep = branch.Select(item => item with { Depth = item.Depth + LevelsBeforeTheBranch + 1 });
                var first = AfterImporting(OpmlDocument.Write([new ReadableItem(0, Top, ""), .. chain, .. deep]), "first.opml", FormatChoice.Opml);
                var second = AfterImporting(first.File, NameFor(FormatChoice.Opml), FormatChoice.Opml);

                second.ShouldBe(first);
            },
            Samples);

    private static IReadOnlyList<ReadableItem> UnderOneTop(IReadOnlyList<ReadableItem> branch, int levels) =>
        [new ReadableItem(0, Top, ""), .. branch.Select(item => item with { Depth = item.Depth + levels })];

    private static string NameFor(FormatChoice format) => format switch
    {
        FormatChoice.Markdown => "again.md",
        _ => "again.opml",
    };

    private static (string Outline, string File) AfterImporting(string file, string name, FormatChoice format)
    {
        var device = new Device().Write("Ideas");
        device.ImportFileAndExpandAllAsync("Ideas", name, file).GetAwaiter().GetResult();
        var outline = device.Outline;
        device.OpenExport(Top).ChooseFormat(format).TickTheWarning();
        device.ExportAsync().GetAwaiter().GetResult();
        return (outline, device.SavedText);
    }
}
