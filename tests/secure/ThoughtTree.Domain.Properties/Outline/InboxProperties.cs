using CsCheck;
using ThoughtTree.Domain.Clock;
using ThoughtTree.Domain.Outline;
using ThoughtTree.Domain.Properties.Generators;
using ThoughtTree.Domain.Properties.Support;

namespace ThoughtTree.Domain.Properties.Outline;

[Trait("Intent", "Secure")]
[Trait("ADR", "ADR-066")]
public sealed class InboxProperties
{
    private static readonly Gen<TreeInboxSet[]> Markings = Gen.Select(Gen.Int[0, HistoryGen.ItemPool - 1], Gen.Int[0, HistoryGen.Devices.Count - 1], Gen.Long[1, 12],
        (item, device, time) => (item, device, time)).List[1, 3].Select(drafts => drafts.Select(Marking).ToArray());

    private static readonly Gen<(DomainEvent[] Events, DomainEvent[] Shuffled)> HistoryWithMarkings =
        Gen.Select(HistoryGen.History, Markings, (history, markings) => history.Concat(markings).ToArray())
            .SelectMany(history => Gen.Shuffle(history.ToArray()), (history, shuffled) => (history, shuffled));

    [Fact]
    public void Any_shuffle_gives_the_same_inbox_and_the_same_top_level_order()
    {
        HistoryWithMarkings.SampleFixed(histories =>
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
        HistoryWithMarkings.SampleFixed(histories =>
        {
            var tree = Projection.Replay(histories.Events);
            if (tree.Inbox is { } inbox && tree.Find(inbox) is { Parent: null, Lifecycle: Lifecycle.Live } inboxItem)
            {
                tree.TopLevelOrder[^1].ShouldBe(inbox);
                tree.Name.ShouldBe(NameWithout(tree, inbox), $"inbox {inboxItem.Title}");
            }
        });
    }

    [Fact]
    public void D_68_No_command_finds_a_place_to_move_the_inbox_to()
    {
        HistoryWithMarkings.SampleFixed(histories =>
        {
            var tree = Projection.Replay(histories.Events);
            if (tree.Inbox is { } inbox && tree.Find(inbox) is not null)
            {
                var place = Place.Of(tree, inbox);
                OutlineCommands.Indented(tree, place, inbox).ShouldBeNull();
                OutlineCommands.Outdented(tree, place, inbox).ShouldBeNull();
                OutlineCommands.MovedUp(tree, place, inbox).ShouldBeNull();
                OutlineCommands.MovedDown(tree, place, inbox).ShouldBeNull();
            }
        });
    }

    private static Title NameWithout(Tree tree, ItemId inbox) =>
        tree.VisibleOutline().Where(entry => entry.Depth == Depth.TopLevel && entry.Item.Id != inbox).Select(entry => entry.Item.Title).FirstOrDefault();

    private static TreeInboxSet Marking((int Item, int Device, long Time) draft, int index) =>
        new(new EventId($"inbox-{index}"), new DeviceId(HistoryGen.Devices[draft.Device]), new EventClock(draft.Time), new ActionId($"inbox-{index}"), HistoryGen.Item(draft.Item));
}
