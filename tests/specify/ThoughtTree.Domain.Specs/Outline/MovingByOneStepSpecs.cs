using LambdaTale;
using ThoughtTree.Domain.Clock;
using ThoughtTree.Domain.Graph;
using ThoughtTree.Domain.Specs.Graph;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Domain.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-004")]
[Trait("ADR", "ADR-027")]
[Trait("ADR", "ADR-053")]
public sealed class MovingByOneStepSpecs
{
    [Scenario]
    public void D_2_Indenting_makes_the_item_the_last_child_of_the_item_above_it()
    {
        Projector log = default!;

        "Given 'Ideas' with the child 'Draft', then 'Sketch' at the top level"
            .x(() => log = new Log().Create(1, "ideas", "Ideas").Create(2, "draft", "Draft", parent: "ideas").Create(3, "sketch", "Sketch", after: "ideas").Replay());

        "When the user indents 'Sketch'"
            .x(() => log = MoveItem(log, "sketch", OutlineMoves.Indent));

        "Then 'Sketch' is the last child of 'Ideas'"
            .x(() => log.Tree.ToOutline().ShouldBe("- Ideas\n  - Draft\n  - Sketch"));
    }

    [Scenario]
    public void D_2_Indenting_places_the_item_after_all_children_of_the_item_above_it()
    {
        Projector log = default!;

        "Given 'Ideas' with the children 'Draft' and 'Notes', then 'Sketch' at the top level"
            .x(() => log = new Log().Create(1, "ideas", "Ideas").Create(2, "draft", "Draft", parent: "ideas")
                .Create(3, "notes", "Notes", parent: "ideas", after: "draft").Create(4, "sketch", "Sketch", after: "ideas").Replay());

        "When the user indents 'Sketch'"
            .x(() => log = MoveItem(log, "sketch", OutlineMoves.Indent));

        "Then 'Sketch' stands inside 'Ideas' after 'Draft' and 'Notes'"
            .x(() => log.Tree.ToOutline().ShouldBe("- Ideas\n  - Draft\n  - Notes\n  - Sketch"));
    }

    [Scenario]
    public void D_2_The_first_item_of_its_level_has_no_place_to_indent_to()
    {
        Projector log = default!;
        Place? place = default!;

        "Given the items 'Ideas' and 'Reading'"
            .x(() => log = new Log().Create(1, "ideas", "Ideas").Create(2, "reading", "Reading", after: "ideas").Replay());

        "When the user indents 'Ideas'"
            .x(() => place = OutlineMoves.Indent(log.Tree, Place.Of(log.Tree, Log.Id("ideas")), Log.Id("ideas")));

        "Then there is no place to move it to"
            .x(() => place.ShouldBeNull());
    }

    [Scenario]
    public void D_76_Outdenting_places_the_item_directly_after_its_former_parent()
    {
        Projector log = default!;

        "Given 'Ideas' with the children 'Draft' and 'Sketch', then 'Reading'"
            .x(() => log = new Log().Create(1, "ideas", "Ideas").Create(2, "draft", "Draft", parent: "ideas")
                .Create(3, "sketch", "Sketch", parent: "ideas", after: "draft").Create(4, "reading", "Reading", after: "ideas").Replay());

        "When the user outdents 'Draft'"
            .x(() => log = MoveItem(log, "draft", OutlineMoves.Outdent));

        "Then 'Draft' stands at the top level between 'Ideas' and 'Reading'"
            .x(() => log.Tree.ToOutline().ShouldBe("- Ideas\n  - Sketch\n- Draft\n- Reading"));
    }

    [Scenario]
    public void D_3_An_item_at_the_top_level_has_no_place_to_outdent_to()
    {
        Projector log = default!;
        Place? place = default!;

        "Given the item 'Ideas'"
            .x(() => log = new Log().Create(1, "ideas", "Ideas").Replay());

        "When the user outdents 'Ideas'"
            .x(() => place = OutlineMoves.Outdent(log.Tree, Place.Of(log.Tree, Log.Id("ideas")), Log.Id("ideas")));

        "Then there is no place to move it to"
            .x(() => place.ShouldBeNull());
    }

    [Scenario]
    public void D_54_Moving_up_and_down_swaps_the_item_with_its_neighbour_on_the_same_level()
    {
        Projector log = default!;

        "Given the items 'Ideas', 'Reading' and 'Travel'"
            .x(() => log = new Log().Create(1, "ideas", "Ideas").Create(2, "reading", "Reading", after: "ideas").Create(3, "travel", "Travel", after: "reading").Replay());

        "When the user moves 'Travel' up and 'Ideas' down"
            .x(() => log = MoveItem(MoveItem(log, "travel", OutlineMoves.MoveUp), "ideas", OutlineMoves.MoveDown));

        "Then 'Travel' stands first and 'Ideas' after it"
            .x(() => log.Tree.ToOutline().ShouldBe("- Travel\n- Ideas\n- Reading"));
    }

    [Scenario]
    public void D_54_The_last_item_of_its_level_has_no_place_to_move_down_to()
    {
        Projector log = default!;
        Place? place = default!;

        "Given 'Ideas' with the child 'Draft'"
            .x(() => log = new Log().Create(1, "ideas", "Ideas").Create(2, "draft", "Draft", parent: "ideas").Replay());

        "When the user moves 'Draft' down"
            .x(() => place = OutlineMoves.MoveDown(log.Tree, Place.Of(log.Tree, Log.Id("draft")), Log.Id("draft")));

        "Then there is no place to move it to"
            .x(() => place.ShouldBeNull());
    }

    [Scenario]
    public void D_2_A_line_not_yet_in_the_tree_is_indented_by_the_same_rule()
    {
        Projector log = default!;
        Place? place = default!;

        "Given 'Ideas' with the child 'Draft', and a new line placed after 'Ideas'"
            .x(() => log = new Log().Create(1, "ideas", "Ideas").Create(2, "draft", "Draft", parent: "ideas").Replay());

        "When the user indents the new line"
            .x(() => place = OutlineMoves.Indent(log.Tree, new Place(null, Log.Id("ideas")), Log.Id("new")));

        "Then its place is under 'Ideas' after 'Draft'"
            .x(() => place.ShouldBe(new Place(Log.Id("ideas"), Log.Id("draft"))));
    }

    [Scenario]
    public void D_2_Indenting_under_an_item_without_children_makes_it_the_only_child()
    {
        Projector log = default!;

        "Given the items 'Ideas' and 'Sketch'"
            .x(() => log = new Log().Create(1, "ideas", "Ideas").Create(2, "sketch", "Sketch", after: "ideas").Replay());

        "When the user indents 'Sketch'"
            .x(() => log = MoveItem(log, "sketch", OutlineMoves.Indent));

        "Then 'Sketch' is the only child of 'Ideas'"
            .x(() => log.Tree.ToOutline().ShouldBe("- Ideas\n  - Sketch"));
    }

    [Scenario]
    public void D_54_Moving_the_second_item_up_makes_it_the_first_of_its_level()
    {
        Projector log = default!;

        "Given the items 'Ideas' and 'Reading'"
            .x(() => log = new Log().Create(1, "ideas", "Ideas").Create(2, "reading", "Reading", after: "ideas").Replay());

        "When the user moves 'Reading' up"
            .x(() => log = MoveItem(log, "reading", OutlineMoves.MoveUp));

        "Then 'Reading' stands first"
            .x(() => log.Tree.ToOutline().ShouldBe("- Reading\n- Ideas"));
    }

    [Scenario]
    public void D_54_Moving_an_item_in_the_middle_down_swaps_it_with_the_one_below()
    {
        Projector log = default!;

        "Given the items 'Ideas', 'Reading' and 'Travel'"
            .x(() => log = new Log().Create(1, "ideas", "Ideas").Create(2, "reading", "Reading", after: "ideas").Create(3, "travel", "Travel", after: "reading").Replay());

        "When the user moves 'Reading' down"
            .x(() => log = MoveItem(log, "reading", OutlineMoves.MoveDown));

        "Then 'Reading' stands last"
            .x(() => log.Tree.ToOutline().ShouldBe("- Ideas\n- Travel\n- Reading"));
    }

    [Scenario]
    [Trait("ADR", "ADR-091")]
    public void D_2_Indenting_passes_over_an_archived_item_above()
    {
        Projector log = default!;

        "Given the items 'Ideas', 'Old notes' and 'Sketch', with 'Old notes' archived"
            .x(() => log = new Log().Create(1, "ideas", "Ideas").Create(2, "old", "Old notes", after: "ideas")
                .Create(3, "sketch", "Sketch", after: "old").Archive(4, "old").Replay());

        "When the user indents 'Sketch'"
            .x(() => log = MoveItem(log, "sketch", OutlineMoves.Indent));

        "Then 'Sketch' is the last child of 'Ideas', the item above it in the outline"
            .x(() => log.Tree.ToOutline().ShouldBe("- Ideas\n  - Sketch"));
    }

    private static Projector MoveItem(Projector log, string item, Place.Move move)
    {
        var itemId = Log.Id(item);
        var place = move(log.Tree, Place.Of(log.Tree, itemId), itemId).ShouldNotBeNull();
        var stamp = Stamp.Next(new DeviceId(Log.Laptop), DateTimeOffset.UnixEpoch, log.HighestClock, new EventId($"move-{item}"), new ActionId($"move-{item}"));
        return log.Add(WrittenEvents.Move(stamp, itemId, place));
    }
}
