using LambdaTale;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Domain.Specs.Outline;

[Trait("Intent", "Specify")]
public sealed class TreeShapeSpecs
{
    [Scenario]
    public void An_item_is_inside_every_item_above_it_in_its_branch_and_in_no_other()
    {
        Tree tree = default!;

        "When the tree is rebuilt from 'Ideas' with the child 'Trip', which has the child 'Tickets', and 'Reading' after 'Ideas'"
            .x(() => tree = Projection.Replay(new Log().Create(1, "ideas", "Ideas").Create(2, "trip", "Trip", parent: "ideas")
                .Create(3, "tickets", "Tickets", parent: "trip").Create(4, "reading", "Reading", after: "ideas").Events));

        "Then 'Tickets' is inside 'Trip' and inside 'Ideas'"
            .x(() => (tree.IsInside(Log.Id("tickets"), Log.Id("trip")), tree.IsInside(Log.Id("tickets"), Log.Id("ideas"))).ShouldBe((true, true)));

        "And it is neither inside itself nor inside 'Reading'"
            .x(() => (tree.IsInside(Log.Id("tickets"), Log.Id("tickets")), tree.IsInside(Log.Id("tickets"), Log.Id("reading"))).ShouldBe((false, false)));
    }
}
