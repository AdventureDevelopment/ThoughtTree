using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;
using ThoughtTree.Client.App.Tags;

namespace ThoughtTree.Client.App.Specs.Tags;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
public sealed class OpeningTheTagsSpecs
{
    [Scenario]
    public void The_item_menu_offers_the_tags()
    {
        var device = Device.With(new TagsParts());

        "Given 'Ideas' selected"
            .x(() => device.Write("Ideas").SelectItem("Ideas"));

        "When the user opens the item menu"
            .x(() => device.OpenItemMenu());

        "Then the tags are in it"
            .x(() => device.ItemMenu.ShouldContain("item.tag"));
    }
}
