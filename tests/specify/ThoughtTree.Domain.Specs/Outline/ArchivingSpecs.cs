using LambdaTale;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Domain.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-091")]
public sealed class ArchivingSpecs
{
    [Scenario]
    public void An_item_archived_before_its_branch_stays_archived_when_the_branch_is_restored()
    {
        Log log = default!;
        Tree tree = default!;

        "Given a log that archives 'Draft', then its parent 'Ideas', then restores 'Ideas'"
            .x(() => log = new Log().Create(1, "ideas", "Ideas").Create(2, "draft", "Draft", parent: "ideas")
                .Create(3, "sketch", "Sketch", parent: "ideas", after: "draft").Archive(4, "draft").Archive(5, "ideas").Restore(6, "ideas"));

        "When the tree is rebuilt"
            .x(() => tree = Projection.Replay(log.Events));

        "Then 'Ideas' is back with 'Sketch' only"
            .x(() => tree.ToOutline().ShouldBe("- Ideas\n  - Sketch"));

        "And the restore view lists 'Draft'"
            .x(() => tree.RestoreView().ShouldBe(["Draft"]));
    }

    [Scenario]
    public void A_change_inside_an_archived_branch_applies_and_shows_after_the_restore()
    {
        Log log = default!;
        Tree tree = default!;

        "Given a log that archives 'Ideas', renames its child 'Draft' to 'Plan', then restores 'Ideas'"
            .x(() => log = new Log().Create(1, "ideas", "Ideas").Create(2, "draft", "Draft", parent: "ideas")
                .Archive(3, "ideas").Rename(4, "draft", "Plan").Restore(5, "ideas"));

        "When the tree is rebuilt"
            .x(() => tree = Projection.Replay(log.Events));

        "Then the outline shows 'Plan' inside 'Ideas'"
            .x(() => tree.ToOutline().ShouldBe("- Ideas\n  - Plan"));

        "And nothing is reported"
            .x(() => tree.Anomalies.ShouldBeEmpty());
    }

    [Scenario]
    public void An_archived_item_is_not_counted_among_the_children_of_its_parent()
    {
        Log log = default!;
        Tree tree = default!;

        "Given 'Ideas' with the children 'Draft' and 'Sketch', and a log that archives 'Draft'"
            .x(() => log = new Log().Create(1, "ideas", "Ideas").Create(2, "draft", "Draft", parent: "ideas")
                .Create(3, "sketch", "Sketch", parent: "ideas", after: "draft").Archive(4, "draft"));

        "When the tree is rebuilt"
            .x(() => tree = Projection.Replay(log.Events));

        "Then 'Ideas' holds one item"
            .x(() => tree.ChildrenOf(Log.Id("ideas")).ShouldBe([Log.Id("sketch")]));
    }

    [Scenario]
    public void Concurrent_archive_and_restore_of_one_item_end_by_the_agreed_order_without_a_report()
    {
        Log laptop = default!;
        Log phone = default!;
        Tree fromLaptopFirst = default!;
        Tree fromPhoneFirst = default!;

        "Given an archived item 'Ideas' that the laptop restores at clock 5 while the phone archives it again at clock 6"
            .x(() =>
            {
                laptop = new Log(Log.Laptop).Create(1, "ideas", "Ideas").Archive(2, "ideas").Restore(5, "ideas");
                phone = new Log(Log.Phone).Restore(3, "ideas").Archive(6, "ideas");
            });

        "When the tree is rebuilt with either device's events arriving first"
            .x(() =>
            {
                fromLaptopFirst = Projection.Replay([.. laptop.Events, .. phone.Events]);
                fromPhoneFirst = Projection.Replay([.. phone.Events, .. laptop.Events]);
            });

        "Then 'Ideas' is archived in both cases"
            .x(() =>
            {
                fromLaptopFirst.RestoreView().ShouldBe(["Ideas"]);
                fromPhoneFirst.RestoreView().ShouldBe(["Ideas"]);
            });

        "And nothing is reported"
            .x(() =>
            {
                fromLaptopFirst.Anomalies.ShouldBeEmpty();
                fromPhoneFirst.Anomalies.ShouldBeEmpty();
            });
    }

    [Scenario]
    public void An_archived_tree_keeps_its_items_and_changes_to_it_still_apply()
    {
        Log log = default!;
        Tree tree = default!;

        "Given a log that archives the tree, then renames its item 'Ideas' to 'Plans'"
            .x(() => log = new Log().Create(1, "ideas", "Ideas").ArchiveTree(2).Rename(3, "ideas", "Plans"));

        "When the tree is rebuilt"
            .x(() => tree = Projection.Replay(log.Events));

        "Then the tree is archived"
            .x(() => tree.Lifecycle.ShouldBe(Lifecycle.Archived));

        "And it holds 'Plans'"
            .x(() => tree.ToOutline().ShouldBe("- Plans"));

        "And nothing is reported"
            .x(() => tree.Anomalies.ShouldBeEmpty());
    }

    [Scenario]
    public void A_restored_tree_is_live()
    {
        Log log = default!;
        Tree tree = default!;

        "Given a log that archives the tree and then restores it"
            .x(() => log = new Log().Create(1, "ideas", "Ideas").ArchiveTree(2).RestoreTree(3));

        "When the tree is rebuilt"
            .x(() => tree = Projection.Replay(log.Events));

        "Then the tree is live"
            .x(() => tree.Lifecycle.ShouldBe(Lifecycle.Live));
    }

    [Scenario]
    public void Concurrent_archive_and_restore_of_the_tree_end_by_the_agreed_order_without_a_report()
    {
        Log laptop = default!;
        Log phone = default!;
        Tree tree = default!;

        "Given a tree that the laptop archives at clock 7 while the phone restores it at the same clock"
            .x(() =>
            {
                laptop = new Log(Log.Laptop).Create(1, "ideas", "Ideas").ArchiveTree(7);
                phone = new Log(Log.Phone).ArchiveTree(2).RestoreTree(7);
            });

        "When the tree is rebuilt"
            .x(() => tree = Projection.Replay([.. phone.Events, .. laptop.Events]));

        "Then the tree is live, because the phone's restore has the higher event id and so comes later in the agreed order"
            .x(() => tree.Lifecycle.ShouldBe(Lifecycle.Live));

        "And nothing is reported"
            .x(() => tree.Anomalies.ShouldBeEmpty());
    }
}
