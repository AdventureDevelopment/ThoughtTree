using ThoughtTree.Client.App.Documents;
using ThoughtTree.Client.App.Formats;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Testing.Outline;

public static class TreeAsDocument
{
    public static string OfTheFirstItem(SpecApp app)
    {
        var tree = app.Get<TreeInMemory>().Tree;
        return MarkdownDocument.Write(ReadableBranch.Of(tree.ChildrenOf(null)[0], tree));
    }
}
