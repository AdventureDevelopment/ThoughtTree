using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Framework.Parts;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-111")]
public sealed class HearingAppEventsSpecs
{
    [Scenario]
    public void A_feature_hears_what_happened_on_the_screen_in_order()
    {
        var features = new FeaturesOnTheScreen();

        "Given a feature that has heard 'sweet'"
            .x(() => features.Tell("sweet"));

        "When 'salty' happens"
            .x(() => features.Tell("salty"));

        "Then the feature has heard both, in order"
            .x(() => features.HeardByTheOther.ShouldBe(["sweet", "salty"]));
    }

    [Scenario]
    public void A_feature_that_fails_on_an_app_event_costs_no_other_feature_the_event()
    {
        var features = new FeaturesOnTheScreen();

        "Given two features, of which the first fails on 'sour'"
            .x(() => features.Tell("sweet"));

        "When 'sour' happens"
            .x(() => features.Tell("sour"));

        "Then the other feature has heard it"
            .x(() => features.HeardByTheOther.ShouldBe(["sweet", "sour"]));

        "And the failing feature is where it was before"
            .x(() => features.HeardByTheStrictOne.ShouldBe(["sweet"]));
    }

    [Scenario]
    public void The_error_on_an_app_event_is_reported()
    {
        var features = new FeaturesOnTheScreen();

        "Given a feature that fails on 'sour'"
            .x(() => features.Tell("sweet"));

        "When 'sour' happens"
            .x(() => features.Tell("sour"));

        "Then its error is reported"
            .x(() => features.Errors.ShouldHaveSingleItem().ShouldBeOfType<InvalidOperationException>());
    }

    [Scenario]
    public void An_app_event_a_feature_failed_on_does_not_come_again()
    {
        var features = new FeaturesOnTheScreen();

        "Given a feature that failed on 'sour'"
            .x(() => features.Tell("sour"));

        "When 'salty' happens"
            .x(() => features.Tell("salty"));

        "Then the feature has heard only 'salty'"
            .x(() => features.HeardByTheStrictOne.ShouldBe(["salty"]));

        "And no second error is reported"
            .x(() => features.Errors.Count.ShouldBe(1));
    }
}
