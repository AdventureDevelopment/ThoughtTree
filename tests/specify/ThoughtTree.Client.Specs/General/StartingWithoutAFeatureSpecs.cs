using LambdaTale;
using ThoughtTree.Client.General;
using ThoughtTree.Client.Outline;
using ThoughtTree.Client.Specs.Support;
using ThoughtTree.Testing.General;

namespace ThoughtTree.Client.Specs.General;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
[Trait("ADR", "ADR-054")]
public sealed class StartingWithoutAFeatureSpecs
{
    private const string MarkOfAFeature = "Feature";

    private static readonly OfferedLook LookOfThePlantedSheet = new(PlantedSheet.Open, new(BarIconShape.Empty, FeatureText.Of<OutlineTexts>(OutlineTexts.Done), null, "open-planted"));

    public static TheoryData<string> FeaturesOfTheApp => [.. Features.All.Select(part => part.GetType().Name).Where(name => name.EndsWith(MarkOfAFeature, StringComparison.Ordinal))];

    [Scenario]
    [MemberData(nameof(FeaturesOfTheApp))]
    public void The_app_starts_without_any_one_of_its_features(string feature)
    {
        IReadOnlyList<IAppPart> others = [];
        StartOfTheApp start = default!;

        "Given the list of features without this one"
            .x(() => others = [.. Features.All.Where(part => part.GetType().Name != feature)]);

        "When the app starts"
            .x(async () => start = await StartOfTheApp.WithAsync(others));

        "Then nothing is missing"
            .x(() => start.Problems.ShouldBeEmpty());

        "And the menu offers what the other features offer"
            .x(async () => start.Offered.ShouldBe((await StartOfTheApp.WithAsync(Features.All)).Offered.Except((await OfferedByAsync(feature)).Offered)));
    }

    [Scenario]
    public void Every_sheet_a_feature_of_the_app_opens_from_the_menu_is_drawn()
    {
        StartOfTheApp start = default!;

        "When the app starts with all its features and each offered command is chosen"
            .x(async () => start = await StartOfTheApp.WithAsync(Features.All));

        "Then nothing is missing"
            .x(() => start.Problems.ShouldBeEmpty());
    }

    [Scenario]
    public void A_feature_that_needs_a_part_of_another_is_found()
    {
        StartOfTheApp together = default!;
        StartOfTheApp alone = default!;

        "Given a feature that needs a part of its neighbour and starts beside it"
            .x(async () => together = await StartOfTheApp.WithAsync([.. Features.All, new PlantedNeighbour(), new PlantedNeighbour.NeedingIt()]));

        "When the app starts without the neighbour"
            .x(async () => alone = await StartOfTheApp.WithAsync([.. Features.All, new PlantedNeighbour.NeedingIt()]));

        "Then the missing part is found, and only then"
            .x(() => (together.Problems.Count, alone.Problems.Single().Contains("Fence", StringComparison.Ordinal)).ShouldBe((0, true)));
    }

    [Scenario]
    public void An_offered_command_whose_sheet_nothing_draws_is_found()
    {
        StartOfTheApp start = default!;

        "When the app starts with a feature that offers to open a sheet and brings nothing to draw it"
            .x(async () => start = await StartOfTheApp.WithAsync([.. Features.All, new PlantedSheet(), new PlantedLook()]));

        "Then the sheet is found"
            .x(() => start.Problems.ShouldBe(["nothing draws the sheet 'planted'"]));
    }

    private static Task<StartOfTheApp> OfferedByAsync(string feature) => StartOfTheApp.WithAsync([.. Features.All.Where(part => part.GetType().Name == feature)]);

    private sealed class PlantedLook : IAppPart
    {
        public void Register(PartsRegistry parts) => parts.Brings(LookOfThePlantedSheet);
    }
}
