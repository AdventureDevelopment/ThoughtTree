using ThoughtTree.Client.App.Documents;
using ThoughtTree.Client.App.Files;
using ThoughtTree.Client.App.Formats;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Markdown;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Export;

internal static class BranchExport
{
    public static TitleText SubjectOf(ItemId item, Tree tree) => ReadableBranch.TitleOf(item, tree).WithoutMarkers();

    public static ItemCount Count(ItemId item, Tree tree) => new(ReadableBranch.Of(item, tree).Count);

    public static WrittenBranch Write(ExportChoice choice, Tree tree)
    {
        var branch = ReadableBranch.Of(choice.Item, tree);
        var name = ReadableFileName.Of(ReadableBranch.TitleOf(choice.Item, tree), choice.Format);
        return new(new ItemCount(branch.Count), new ReadableFile(name, choice.Format.Written(branch)));
    }
}
