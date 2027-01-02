using LambdaTale;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.SpecHost;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-034")]
public sealed class StartingTheNextRunSpecs
{
    [Scenario]
    public void A_feature_hears_every_tap_of_one_run()
    {
        var runs = new RunsOfTheSpecHost();

        "Given a run with one tap"
            .x(runs.Tap);

        "When the user taps again"
            .x(runs.Tap);

        "Then a feature has heard both taps"
            .x(() => runs.Taps.ShouldBe(2));
    }

    [Scenario]
    public void A_feature_knows_nothing_of_the_run_before()
    {
        var runs = new RunsOfTheSpecHost();

        "Given a run with one tap"
            .x(runs.Tap);

        "When the next run starts"
            .x(runs.StartAgain);

        "Then a feature has heard no tap"
            .x(() => runs.Taps.ShouldBe(0));
    }
}
