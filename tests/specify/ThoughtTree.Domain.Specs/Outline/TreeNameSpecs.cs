using LambdaTale;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Domain.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-009")]
public sealed class TreeNameSpecs
{
    [Scenario]
    public void The_tree_is_named_after_its_first_top_level_item()
    {
        Log log = default!;
        Tree tree = default!;

        "Given a log that creates 'Tutorial' with the child 'Welcome', then 'Ideas' after 'Tutorial'"
            .x(() => log = new Log().Create(1, "t", "Tutorial").Create(2, "w", "Welcome", parent: "t").Create(3, "i", "Ideas", after: "t"));

        "When the tree is rebuilt"
            .x(() => tree = Projection.Replay(log.Events));

        "Then the tree is called 'Tutorial'"
            .x(() => tree.Name.Text.ShouldBe("Tutorial"));
    }

    [Scenario]
    public void Renaming_the_first_top_level_item_renames_the_tree()
    {
        Log log = default!;
        Tree tree = default!;

        "Given a log that creates 'Tutorial' and renames it 'My thoughts'"
            .x(() => log = new Log().Create(1, "t", "Tutorial").Rename(2, "t", "My thoughts"));

        "When the tree is rebuilt"
            .x(() => tree = Projection.Replay(log.Events));

        "Then the tree is called 'My thoughts'"
            .x(() => tree.Name.Text.ShouldBe("My thoughts"));
    }

    [Scenario]
    public void An_archived_first_item_passes_the_name_to_the_next_visible_top_level_item()
    {
        Log log = default!;
        Tree tree = default!;

        "Given a log that creates 'Tutorial' and 'Ideas' after it, then archives 'Tutorial'"
            .x(() => log = new Log().Create(1, "t", "Tutorial").Create(2, "i", "Ideas", after: "t").Archive(3, "t"));

        "When the tree is rebuilt"
            .x(() => tree = Projection.Replay(log.Events));

        "Then the tree is called 'Ideas'"
            .x(() => tree.Name.Text.ShouldBe("Ideas"));
    }

    [Scenario]
    public void A_tree_without_visible_items_has_an_empty_name()
    {
        Log log = default!;
        Tree tree = default!;

        "Given a log that creates 'Tutorial' and archives it"
            .x(() => log = new Log().Create(1, "t", "Tutorial").Archive(2, "t"));

        "When the tree is rebuilt"
            .x(() => tree = Projection.Replay(log.Events));

        "Then the tree's name is empty"
            .x(() => tree.Name.Text.ShouldBeEmpty());
    }
}
