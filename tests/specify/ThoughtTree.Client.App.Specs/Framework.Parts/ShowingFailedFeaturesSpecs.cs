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

    [Scenario]
    public void The_error_of_a_feature_stops_the_action_where_errors_are_thrown()
    {
        var features = TwoFeatures.ThrowingErrors();
        Exception? thrown = null;

        "Given a feature that fails when an item it does not know is renamed, and whose errors are thrown"
            .x(() => features.Create("Ideas", 1));

        "When the unknown item 'Reading' is renamed"
            .x(() => thrown = Record.Exception(() => features.Rename("Reading", 5)));

        "Then the renaming ends with the error of the feature"
            .x(() => thrown.ShouldBeOfType<InvalidOperationException>());
    }
}
