using LambdaTale;
using ThoughtTree.Domain.Graph;

namespace ThoughtTree.Domain.Specs.Graph;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-004")]
[Trait("ADR", "ADR-027")]
[Trait("ADR", "ADR-053")]
public sealed class PlacingItemsSpecs
{
    [Scenario]
    public void The_place_below_an_item_is_after_it_under_the_same_parent()
    {
        Projector log = default!;
        Place place = default!;

        "Given 'Ideas' with the child 'Draft'"
            .x(() => log = new Log().Create(1, "ideas", "Ideas").Create(2, "draft", "Draft", parent: "ideas").Replay());

        "When the place below 'Draft' is asked for"
            .x(() => place = PlacesInTheTree.Below(log.Tree, Log.Id("draft")));

        "Then the place is under 'Ideas' after 'Draft'"
            .x(() => place.ShouldBe(new Place(Log.Id("ideas"), Log.Id("draft"))));
    }

    [Scenario]
    public void The_first_child_place_of_an_item_is_before_its_children()
    {
        Place place = default!;

        "When the first child place of 'Ideas' is asked for"
            .x(() => place = PlacesInTheTree.FirstChildOf(Log.Id("ideas")));

        "Then the place is first under 'Ideas'"
            .x(() => place.ShouldBe(new Place(Log.Id("ideas"), null)));
    }

    [Scenario]
    public void The_end_of_an_item_is_after_its_last_child()
    {
        Projector log = default!;
        Place place = default!;

        "Given 'Ideas' with the children 'Draft' and 'Sketch'"
            .x(() => log = new Log().Create(1, "ideas", "Ideas").Create(2, "draft", "Draft", parent: "ideas").Create(3, "sketch", "Sketch", parent: "ideas", after: "draft").Replay());

        "When the end of 'Ideas' is asked for"
            .x(() => place = PlacesInTheTree.EndOf(log.Tree, Log.Id("ideas")));

        "Then the place is under 'Ideas' after 'Sketch'"
            .x(() => place.ShouldBe(new Place(Log.Id("ideas"), Log.Id("sketch"))));
    }

    [Scenario]
    public void The_end_of_the_top_level_is_after_its_last_item()
    {
        Projector log = default!;
        Place place = default!;

        "Given the items 'Ideas' and 'Reading'"
            .x(() => log = new Log().Create(1, "ideas", "Ideas").Create(2, "reading", "Reading", after: "ideas").Replay());

        "When the end of the top level is asked for"
            .x(() => place = PlacesInTheTree.EndOf(log.Tree, parent: null));

        "Then the place is after 'Reading'"
            .x(() => place.ShouldBe(new Place(null, Log.Id("reading"))));
    }

    [Scenario]
    public void The_end_of_the_top_level_of_an_empty_tree_is_its_first_place()
    {
        Place place = default!;

        "When the end of the top level of an empty tree is asked for"
            .x(() => place = PlacesInTheTree.EndOf(Tree.Empty, parent: null));

        "Then the place is first at the top level"
            .x(() => place.ShouldBe(new Place(null, null)));
    }
}
