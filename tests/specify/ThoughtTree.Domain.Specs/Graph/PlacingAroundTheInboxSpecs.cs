using LambdaTale;
using ThoughtTree.Domain.Graph;

namespace ThoughtTree.Domain.Specs.Graph;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-066")]
public sealed class PlacingAroundTheInboxSpecs
{
    [Scenario]
    public void The_end_of_the_top_level_is_before_the_inbox()
    {
        Tree tree = default!;
        Place place = default!;

        "Given 'Ideas', then 'Reading', and the inbox stored between them"
            .x(() => tree = Projection.Replay(new Log().Create(1, "ideas", "Ideas").Create(2, "inbox", "Inbox", after: "ideas")
                .Create(3, "reading", "Reading", after: "inbox").MarkInbox(4, "inbox").Events));

        "When an item is added at the end of the top level"
            .x(() => place = PlacesInTheTree.EndOf(tree, null));

        "Then it is directly after 'Reading'"
            .x(() => place.ShouldBe(new Place(null, Log.Id("reading"))));
    }

    [Scenario]
    public void D_95_Below_the_inbox_is_its_first_child()
    {
        Tree tree = default!;
        Place place = default!;

        "Given 'Ideas' and the inbox with the child 'Idea'"
            .x(() => tree = Projection.Replay(new Log().Create(1, "ideas", "Ideas").Create(2, "inbox", "Inbox", after: "ideas")
                .Create(3, "idea", "Idea", parent: "inbox").MarkInbox(4, "inbox").Events));

        "When an item is added below the inbox"
            .x(() => place = PlacesInTheTree.Below(tree, Log.Id("inbox")));

        "Then it is the first place inside the inbox"
            .x(() => place.ShouldBe(new Place(Log.Id("inbox"), null)));
    }
}
