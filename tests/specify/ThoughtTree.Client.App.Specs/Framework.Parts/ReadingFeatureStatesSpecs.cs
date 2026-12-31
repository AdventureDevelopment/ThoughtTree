using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Framework.Parts;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-104")]
public sealed class ReadingFeatureStatesSpecs
{
    [Scenario]
    public void An_event_that_arrives_late_starts_a_feature_over()
    {
        var features = new TwoFeatures();

        "Given a feature that has read the events with the clocks 1 and 7"
            .x(() => features.Create("Ideas", 1, 7));

        "When an event with the clock 5 arrives"
            .x(() => features.Create("Reading", 5));

        "Then the feature has read each event once, in the agreed order"
            .x(() => features.ReadByTheOther.ShouldBe([1, 5, 7]));
    }

    [Scenario]
    public void A_new_tree_starts_a_feature_over_although_its_event_log_is_longer()
    {
        var features = new TwoFeatures();

        "Given a feature that has read the events with the clocks 1 and 2 of a tree"
            .x(() => features.Create("Ideas", 1, 2));

        "When a new tree with the clocks 11, 12 and 13 opens"
            .x(() => features.OpenANewTree("Plans", 11, 12, 13));

        "Then the feature has read the events of the new tree only"
            .x(() => features.ReadByTheOther.ShouldBe([11, 12, 13]));
    }

    [Scenario]
    public void Taking_the_same_events_again_changes_nothing()
    {
        var features = new TwoFeatures();

        "Given a feature that has read the events with the clocks 1 and 2"
            .x(() => features.Create("Ideas", 1, 2));

        "When it is handed the same events again"
            .x(features.TakeTheSameEventsAgain);

        "Then it has still read each event once"
            .x(() => features.ReadByTheOther.ShouldBe([1, 2]));
    }

    [Scenario]
    public void A_feature_that_fails_costs_no_other_feature_an_event()
    {
        var features = new TwoFeatures();

        "Given two features, of which the first fails when an item it does not know is renamed"
            .x(() => features.Create("Ideas", 1));

        "When the unknown item 'Reading' is renamed at the clock 5"
            .x(() => features.Rename("Reading", 5));

        "Then the other feature has read the event"
            .x(() => features.ReadByTheOther.ShouldBe([1, 5]));
    }

    [Scenario]
    public void A_feature_that_failed_skips_no_event_when_the_next_one_arrives()
    {
        var features = new TwoFeatures();

        "Given a feature that has read the clock 1 and failed on the clock 5"
            .x(() =>
            {
                features.Create("Ideas", 1);
                features.Rename("Reading", 5);
            });

        "When an event with the clock 6 arrives"
            .x(() => features.Create("Plans", 6));

        "Then the feature is still where it was before it failed"
            .x(() => features.ReadByTheStrictOne.ShouldBe([1]));
    }

    [Scenario]
    public void A_feature_that_failed_recovers_when_the_missing_event_arrives()
    {
        var features = new TwoFeatures();

        "Given a feature that failed on the clock 5, because it did not know 'Reading'"
            .x(() =>
            {
                features.Create("Ideas", 1);
                features.Rename("Reading", 5);
            });

        "When the event that created 'Reading' arrives late, with the clock 3"
            .x(() => features.Create("Reading", 3));

        "Then the feature has read all events"
            .x(() => features.ReadByTheStrictOne.ShouldBe([1, 3, 5]));
    }

    [Scenario]
    public void A_reader_that_fails_makes_no_event_count_twice()
    {
        var features = new TwoFeatures();

        "Given a feature whose reader failed when the event with the clock 2 arrived"
            .x(() =>
            {
                features.Create("Ideas", 1);
                features.LetAReaderOfTheOtherFailOnce();
                features.Create("Reading", 2);
            });

        "When an event with the clock 3 arrives"
            .x(() => features.Create("Plans", 3));

        "Then the feature has read each event once"
            .x(() => features.ReadByTheOther.ShouldBe([1, 2, 3]));
    }
}
