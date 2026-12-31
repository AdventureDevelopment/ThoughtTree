using LambdaTale;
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
}
