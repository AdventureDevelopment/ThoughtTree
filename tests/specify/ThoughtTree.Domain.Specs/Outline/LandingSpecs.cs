using LambdaTale;
using ThoughtTree.Domain.Graph;
using ThoughtTree.Domain.Outline;
using ThoughtTree.Domain.Specs.Graph;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Domain.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-066")]
public sealed class LandingSpecs
{
    [Scenario]
    public void D_89_The_top_third_of_a_row_lands_the_item_above_that_row()
    {
        Tree tree = default!;
        Place? place = default!;

        "Given 'Ideas' with the child 'Draft', then 'Reading' and 'Travel'"
            .x(() => tree = IdeasReadingTravel());

        "When 'Travel' is dragged over the top third of 'Reading'"
            .x(() => place = OutlineMoves.LandingPlace(tree, Log.Id("travel"), Log.Id("reading"), LandingZone.Above));

        "Then it lands directly after 'Ideas' at the top level"
            .x(() => place.ShouldBe(new Place(null, Log.Id("ideas"))));
    }

    [Scenario]
    public void D_89_The_top_third_of_a_first_child_lands_the_item_first_inside_its_parent()
    {
        Tree tree = default!;
        Place? place = default!;

        "Given 'Ideas' with the child 'Draft', then 'Reading' and 'Travel'"
            .x(() => tree = IdeasReadingTravel());

        "When 'Travel' is dragged over the top third of 'Draft'"
            .x(() => place = OutlineMoves.LandingPlace(tree, Log.Id("travel"), Log.Id("draft"), LandingZone.Above));

        "Then it lands as the first item inside 'Ideas'"
            .x(() => place.ShouldBe(new Place(Log.Id("ideas"), null)));
    }

    [Scenario]
    public void D_89_The_middle_of_a_row_lands_the_item_as_its_last_child()
    {
        Tree tree = default!;
        Place? place = default!;

        "Given 'Ideas' with the child 'Draft', then 'Reading' and 'Travel'"
            .x(() => tree = IdeasReadingTravel());

        "When 'Travel' is dragged over the middle of 'Ideas'"
            .x(() => place = OutlineMoves.LandingPlace(tree, Log.Id("travel"), Log.Id("ideas"), LandingZone.Inside));

        "Then it lands inside 'Ideas' after 'Draft'"
            .x(() => place.ShouldBe(new Place(Log.Id("ideas"), Log.Id("draft"))));
    }

    [Scenario]
    public void D_89_The_middle_of_a_row_with_several_children_lands_the_item_after_all_of_them()
    {
        Tree tree = default!;
        Place? place = default!;

        "Given 'Ideas' with the children 'Draft' and 'Sketch', then 'Travel'"
            .x(() => tree = new Log().Create(1, "ideas", "Ideas").Create(2, "draft", "Draft", parent: "ideas")
                .Create(3, "sketch", "Sketch", parent: "ideas", after: "draft").Create(4, "travel", "Travel", after: "ideas").Replay().Tree);

        "When 'Travel' is dragged over the middle of 'Ideas'"
            .x(() => place = OutlineMoves.LandingPlace(tree, Log.Id("travel"), Log.Id("ideas"), LandingZone.Inside));

        "Then it lands inside 'Ideas' after 'Sketch'"
            .x(() => place.ShouldBe(new Place(Log.Id("ideas"), Log.Id("sketch"))));
    }

    [Scenario]
    public void D_89_The_bottom_third_of_a_row_lands_the_item_below_that_row_at_its_depth()
    {
        Tree tree = default!;
        Place? place = default!;

        "Given 'Ideas' with the child 'Draft', then 'Reading' and 'Travel'"
            .x(() => tree = IdeasReadingTravel());

        "When 'Travel' is dragged over the bottom third of 'Draft'"
            .x(() => place = OutlineMoves.LandingPlace(tree, Log.Id("travel"), Log.Id("draft"), LandingZone.Below));

        "Then it lands inside 'Ideas' directly after 'Draft'"
            .x(() => place.ShouldBe(new Place(Log.Id("ideas"), Log.Id("draft"))));
    }

    [Scenario]
    public void D_89_The_middle_of_its_own_parent_moves_the_item_to_the_end_of_its_siblings()
    {
        Tree tree = default!;
        Place? place = default!;

        "Given 'Ideas' with the children 'Draft' and 'Sketch'"
            .x(() => tree = Projection.Replay(new Log().Create(1, "ideas", "Ideas").Create(2, "draft", "Draft", parent: "ideas")
                .Create(3, "sketch", "Sketch", parent: "ideas", after: "draft").Events));

        "When 'Draft' is dragged over the middle of 'Ideas'"
            .x(() => place = OutlineMoves.LandingPlace(tree, Log.Id("draft"), Log.Id("ideas"), LandingZone.Inside));

        "Then it lands inside 'Ideas' after 'Sketch'"
            .x(() => place.ShouldBe(new Place(Log.Id("ideas"), Log.Id("sketch"))));
    }

    [Scenario]
    public void D_89_Dropping_on_its_starting_place_has_no_landing_place()
    {
        Tree tree = default!;
        Place? place = default!;

        "Given 'Ideas' with the child 'Draft', then 'Reading' and 'Travel'"
            .x(() => tree = IdeasReadingTravel());

        "When 'Reading' is dragged over the top third of 'Travel'"
            .x(() => place = OutlineMoves.LandingPlace(tree, Log.Id("reading"), Log.Id("travel"), LandingZone.Above));

        "Then there is no place to land on"
            .x(() => place.ShouldBeNull());
    }

    [Scenario]
    public void D_89_An_item_cannot_land_inside_its_own_branch()
    {
        Tree tree = default!;
        Place? place = default!;

        "Given 'Ideas' with the child 'Draft', then 'Reading' and 'Travel'"
            .x(() => tree = IdeasReadingTravel());

        "When 'Ideas' is dragged over the bottom third of its child 'Draft'"
            .x(() => place = OutlineMoves.LandingPlace(tree, Log.Id("ideas"), Log.Id("draft"), LandingZone.Below));

        "Then there is no place to land on"
            .x(() => place.ShouldBeNull());
    }

    [Scenario]
    public void D_89_An_item_cannot_land_inside_itself()
    {
        Tree tree = default!;
        Place? place = default!;

        "Given 'Ideas' with the child 'Draft', then 'Reading' and 'Travel'"
            .x(() => tree = IdeasReadingTravel());

        "When 'Reading' is dragged over its own middle"
            .x(() => place = OutlineMoves.LandingPlace(tree, Log.Id("reading"), Log.Id("reading"), LandingZone.Inside));

        "Then there is no place to land on"
            .x(() => place.ShouldBeNull());
    }

    [Scenario]
    public void D_89_Nothing_lands_below_the_inbox()
    {
        Tree tree = default!;
        Place? place = default!;

        "Given 'Ideas', 'Reading' and the inbox"
            .x(() => tree = IdeasReadingAndInbox());

        "When 'Ideas' is dragged over the bottom third of the inbox"
            .x(() => place = OutlineMoves.LandingPlace(tree, Log.Id("ideas"), Log.Id("inbox"), LandingZone.Below));

        "Then there is no place to land on"
            .x(() => place.ShouldBeNull());
    }

    [Scenario]
    public void D_89_The_top_third_of_the_inbox_lands_the_item_at_the_end_of_the_top_level()
    {
        Tree tree = default!;
        Place? place = default!;

        "Given 'Ideas', 'Reading' and the inbox"
            .x(() => tree = IdeasReadingAndInbox());

        "When 'Ideas' is dragged over the top third of the inbox"
            .x(() => place = OutlineMoves.LandingPlace(tree, Log.Id("ideas"), Log.Id("inbox"), LandingZone.Above));

        "Then it lands directly after 'Reading'"
            .x(() => place.ShouldBe(new Place(null, Log.Id("reading"))));
    }

    [Scenario]
    public void D_89_The_middle_of_the_inbox_lands_the_item_inside_it()
    {
        Tree tree = default!;
        Place? place = default!;

        "Given 'Ideas', 'Reading' and the inbox"
            .x(() => tree = IdeasReadingAndInbox());

        "When 'Ideas' is dragged over the middle of the inbox"
            .x(() => place = OutlineMoves.LandingPlace(tree, Log.Id("ideas"), Log.Id("inbox"), LandingZone.Inside));

        "Then it lands as the first item inside the inbox"
            .x(() => place.ShouldBe(new Place(Log.Id("inbox"), null)));
    }

    [Scenario]
    public void A_dragged_inbox_lands_nowhere()
    {
        Tree tree = default!;
        Place? place = default!;

        "Given 'Ideas', 'Reading' and the inbox"
            .x(() => tree = IdeasReadingAndInbox());

        "When the inbox is dragged over the top third of 'Ideas'"
            .x(() => place = OutlineMoves.LandingPlace(tree, Log.Id("inbox"), Log.Id("ideas"), LandingZone.Above));

        "Then there is no place to land on"
            .x(() => place.ShouldBeNull());
    }

    private static Tree IdeasReadingTravel() =>
        Projection.Replay(new Log().Create(1, "ideas", "Ideas").Create(2, "draft", "Draft", parent: "ideas")
            .Create(3, "reading", "Reading", after: "ideas").Create(4, "travel", "Travel", after: "reading").Events);

    private static Tree IdeasReadingAndInbox() =>
        Projection.Replay(new Log().Create(1, "ideas", "Ideas").Create(2, "inbox", "Inbox", after: "ideas")
            .Create(3, "reading", "Reading", after: "ideas").MarkInbox(4, "inbox").Events);
}
