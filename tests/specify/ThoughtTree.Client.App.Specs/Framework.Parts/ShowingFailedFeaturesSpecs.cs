using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Framework.Parts;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-104")]
public sealed class ShowingFailedFeaturesSpecs
{
    [Scenario]
    public void The_error_of_a_feature_is_reported()
    {
        var features = new TwoFeatures();

        "Given a feature that fails when an item it does not know is renamed"
            .x(() => features.Create("Ideas", 1));

        "When the unknown item 'Reading' is renamed"
            .x(() => features.Rename("Reading", 5));

        "Then its error is reported"
            .x(() => features.Errors.ShouldHaveSingleItem().ShouldBeOfType<InvalidOperationException>());
    }
}
