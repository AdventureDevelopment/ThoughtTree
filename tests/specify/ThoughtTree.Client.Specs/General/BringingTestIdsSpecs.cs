using LambdaTale;

namespace ThoughtTree.Client.Specs.General;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-051")]
public sealed class BringingTestIdsSpecs
{
    [Scenario]
    public void No_test_id_is_used_twice()
    {
        IReadOnlyList<string> testIds = [];

        "When the test ids of the app and its features are put together"
            .x(() => testIds = [.. TestIds.All()]);

        "Then each is there once"
            .x(() => UsedTwice(testIds).ShouldBeEmpty());
    }

    [Scenario]
    public void A_test_id_used_twice_is_found()
    {
        IReadOnlyList<string> testIds = [];

        "When a feature brings a test id the app has already"
            .x(() => testIds = [.. TestIds.All(), TestIds.Message]);

        "Then it is found"
            .x(() => UsedTwice(testIds).ShouldBe([TestIds.Message]));
    }

    private static IEnumerable<string> UsedTwice(IEnumerable<string> testIds) => testIds.CountBy(testId => testId).Where(counted => counted.Value > 1).Select(counted => counted.Key);
}
