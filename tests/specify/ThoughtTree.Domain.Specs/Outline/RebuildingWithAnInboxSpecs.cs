using LambdaTale;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Domain.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-066")]
public sealed class RebuildingWithAnInboxSpecs
{
    [Scenario]
    public void D_68_The_inbox_is_shown_last_at_the_top_level_whatever_its_stored_position()
    {
        Log log = default!;
        Tree tree = default!;

        "Given a log that creates 'Inbox', then 'Ideas' after it, and marks 'Inbox' as the inbox"
            .x(() => log = new Log().Create(1, "inbox", "Inbox").Create(2, "ideas", "Ideas", after: "inbox").MarkInbox(3, "inbox"));

        "When the tree is rebuilt"
            .x(() => tree = Projection.Replay(log.Events));

        "Then 'Ideas' comes first and the inbox last"
            .x(() => tree.ToOutline().ShouldBe("- Ideas\n- Inbox"));

        "And the tree knows 'Inbox' as its inbox"
            .x(() => tree.Inbox.ShouldBe(Log.Id("inbox")));
    }

    [Scenario]
    public void The_latest_inbox_marking_wins()
    {
        Log log = default!;
        Tree tree = default!;

        "Given a log that creates 'Old inbox' and 'New inbox', marks 'Old inbox', then 'New inbox'"
            .x(() => log = new Log().Create(1, "old", "Old inbox").Create(2, "new", "New inbox", after: "old")
                .MarkInbox(3, "old").MarkInbox(4, "new"));

        "When the tree is rebuilt"
            .x(() => tree = Projection.Replay(log.Events));

        "Then 'New inbox' is the inbox"
            .x(() => tree.Inbox.ShouldBe(Log.Id("new")));

        "And it is shown last, while 'Old inbox' is an ordinary item"
            .x(() => tree.ToOutline().ShouldBe("- Old inbox\n- New inbox"));
    }

    [Scenario]
    public void The_tree_name_skips_the_inbox()
    {
        Log log = default!;
        Tree tree = default!;

        "Given a log that creates 'Inbox' first, then 'Ideas', and marks 'Inbox' as the inbox"
            .x(() => log = new Log().Create(1, "inbox", "Inbox").Create(2, "ideas", "Ideas", after: "inbox").MarkInbox(3, "inbox"));

        "When the tree is rebuilt"
            .x(() => tree = Projection.Replay(log.Events));

        "Then the tree is called 'Ideas'"
            .x(() => tree.Name.Text.ShouldBe("Ideas"));
    }

    [Scenario]
    public void Marking_an_item_that_does_not_exist_is_not_applied_and_is_reported()
    {
        Log log = default!;
        Tree tree = default!;

        "Given a log that creates 'Ideas' and marks the unknown item 'ghost' as the inbox"
            .x(() => log = new Log().Create(1, "ideas", "Ideas").MarkInbox(2, "ghost"));

        "When the tree is rebuilt"
            .x(() => tree = Projection.Replay(log.Events));

        "Then the tree has no inbox"
            .x(() => tree.Inbox.ShouldBeNull());

        "And the marking is reported for 'ghost'"
            .x(() => tree.Anomalies.Select(report => (report.Kind, report.ItemId)).ShouldBe([(AnomalyKind.UnknownItem, (ItemId?)Log.Id("ghost"))]));
    }
}
