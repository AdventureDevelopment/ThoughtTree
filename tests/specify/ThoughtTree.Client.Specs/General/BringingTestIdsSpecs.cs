using LambdaTale;
using ThoughtTree.Client.Outline;
using ThoughtTree.Client.Specs.Support;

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

    [Scenario]
    public void The_log_knows_the_test_id_of_every_offered_command()
    {
        IReadOnlyList<OfferedLook> looks = [];

        "When the app is put together"
            .x(async () => looks = await LooksWithAsync(Features.All));

        "Then the test id of each look is among those of the app"
            .x(() => UnknownToTheLog(looks).ShouldBeEmpty());
    }

    [Scenario]
    public void An_offered_command_whose_test_id_its_feature_forgot_to_hand_over_is_found()
    {
        IReadOnlyList<OfferedLook> looks = [];

        "When the app is put together with a feature that hands over no test ids"
            .x(async () => looks = await LooksWithAsync([.. Features.All, new PlantedLook("open-planted")]));

        "Then the test id of its look is found"
            .x(() => UnknownToTheLog(looks).ShouldBe(["open-planted"]));
    }

    private static async Task<IReadOnlyList<OfferedLook>> LooksWithAsync(IReadOnlyList<IAppPart> parts)
    {
        await using var app = new ComposedApp(parts);
        return [.. app.Services.GetServices<OfferedLook>()];
    }

    private static IEnumerable<string> UnknownToTheLog(IEnumerable<OfferedLook> looks) => looks.Select(offered => offered.Look.TestId).Except(TestIds.All());

    private static IEnumerable<string> UsedTwice(IEnumerable<string> testIds) => testIds.CountBy(testId => testId).Where(counted => counted.Value > 1).Select(counted => counted.Key);
}
