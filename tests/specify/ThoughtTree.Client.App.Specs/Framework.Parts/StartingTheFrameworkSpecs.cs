using LambdaTale;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;
using ThoughtTree.Testing.Framework.Parts;

namespace ThoughtTree.Client.App.Specs.Framework.Parts;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-104")]
public sealed class StartingTheFrameworkSpecs
{
    [Scenario]
    public void The_framework_starts_without_any_feature()
    {
        FeaturesInSpecs? none = null;

        "When the framework starts with an empty list of features"
            .x(() => none = FeaturesInSpecs.ThrowingErrors(_ => { }));

        "Then it is ready for the first event"
            .x(() => none.ShouldNotBeNull().Follower.ShouldNotBeNull());
    }

    [Scenario]
    public void The_outline_starts_without_any_feature()
    {
        OutlineScreen? screen = null;

        "When the app starts with an empty list of features and a tree with 'Ideas'"
            .x(() => screen = OutlineWithoutFeatures.StartedWith("Ideas"));

        "Then the outline shows 'Ideas'"
            .x(() => screen.ShouldNotBeNull().Nodes[0].Title.Text.ShouldBe("Ideas"));
    }
}
