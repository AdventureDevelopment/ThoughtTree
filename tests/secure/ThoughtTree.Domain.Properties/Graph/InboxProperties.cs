using ThoughtTree.Domain.Graph;
using ThoughtTree.Domain.Properties.Generators;
using ThoughtTree.Domain.Properties.Support;

namespace ThoughtTree.Domain.Properties.Graph;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-066")]
public sealed class InboxProperties
{
    [Fact]
    public void Any_shuffle_gives_the_same_inbox_and_the_same_top_level_order()
    {
        InboxGen.HistoryWithMarkings.SampleFixed(histories =>
        {
            var tree = Projection.Replay(histories.Events);
            var shuffled = Projection.Replay(histories.Shuffled);
            shuffled.Inbox.ShouldBe(tree.Inbox);
            shuffled.TopLevelOrder.ShouldBe(tree.TopLevelOrder);
        });
    }

    [Fact]
    public void D_68_An_inbox_at_the_top_level_is_shown_last_and_never_names_the_tree()
    {
        InboxGen.HistoryWithMarkings.SampleFixed(histories =>
        {
            var tree = Projection.Replay(histories.Events);
            if (tree.Inbox is { } inbox && tree.Find(inbox) is { Parent: null, Lifecycle: Lifecycle.Live } inboxItem)
            {
                tree.TopLevelOrder[^1].ShouldBe(inbox);
                tree.Name.ShouldBe(NameWithout(tree, inbox), $"inbox {inboxItem.Title}");
            }
        });
    }

    private static Title NameWithout(Tree tree, ItemId inbox) =>
        tree.VisibleOutline().Where(entry => entry.Depth == Depth.TopLevel && entry.Item.Id != inbox).Select(entry => entry.Item.Title).FirstOrDefault();
}
