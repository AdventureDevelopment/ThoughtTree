using LambdaTale;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Diagnostics;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-051")]
public sealed class LoggingThePageSpecs
{
    [Scenario]
    public void D_205_The_log_begins_with_the_loading_the_device_the_app_and_the_size_of_the_tree()
    {
        Device device = default!;

        "When the app is loaded in a preview"
            .x(async () => device = await Device.InAPreviewAsync());

        "Then the log begins with what is needed to read it"
            .x(() => device.Log.ShouldBe(
                """
                thoughttree-app-log 2
                0.000 app.page.open previous=none
                0.000 app.log.describe-device platform=android screen=phone browser=chrome
                0.000 app.log.describe-build environment=preview build=7f3k2m9 runs=aot
                0.000 app.log.describe-tree items=1 levels=1 widest=1
                0.000 app.page.start-app
                """.ReplaceLineEndings("\n")));
    }

    [Scenario]
    public void D_205_Leaving_returning_turning_the_device_and_an_error_are_logged()
    {
        Device device = default!;

        "Given a preview"
            .x(async () => device = await Device.InAPreviewAsync());

        "When the page reports them one after the other"
            .x(() => device.Report(page =>
            {
                page.Left();
                page.Returned();
                page.Turned(ScreenTurn.Landscape);
                page.Failed(LogWord.OfType(typeof(InvalidOperationException)));
            }));

        "Then the log has one line each, in that order"
            .x(() => device.LinesWithoutTime.TakeLast(4).ShouldBe(
                ["app.page.leave", "app.page.return", "app.page.rotate to=landscape", "app.page.error type=InvalidOperationException"]));
    }

    [Scenario]
    public void D_205_The_same_error_several_times_in_a_row_is_one_line_with_its_number()
    {
        Device device = default!;

        "Given a preview"
            .x(async () => device = await Device.InAPreviewAsync());

        "When the same error comes three times in a row"
            .x(() => device.Report(page => Enumerable.Range(1, 3).ToList().ForEach(_ => page.Failed(LogWord.OfType(typeof(InvalidOperationException))))));

        "Then the log has it once, with the number"
            .x(() => device.LinesWithoutTime[^1].ShouldBe("app.page.error type=InvalidOperationException count=3"));
    }

    [Scenario]
    public void D_205_A_standstill_is_logged_with_how_long_it_lasted()
    {
        Device device = default!;

        "Given a preview"
            .x(async () => device = await Device.InAPreviewAsync());

        "When the app stands still for two seconds"
            .x(() => device.StandStillFor(TimeSpan.FromSeconds(2)));

        "Then the log says so"
            .x(() => device.Log.ShouldContain("app.page.stand-still lasted=2.0s"));
    }

    [Scenario]
    public void D_205_Time_that_passes_without_a_standstill_is_not_logged()
    {
        Device device = default!;

        "Given a preview"
            .x(async () => device = await Device.InAPreviewAsync());

        "When ten seconds pass"
            .x(() => device.GoOnFor(beats: 40));

        "Then the log has no standstill"
            .x(() => device.Log.ShouldNotContain("app.page.stand-still"));
    }

    [Scenario]
    [InlineData(InputKind.Touch, "touch")]
    [InlineData(InputKind.Wheel, "wheel")]
    public void D_205_A_scroll_is_one_line_when_it_ends_with_its_longest_stutter(InputKind by, string word)
    {
        Device device = default!;

        "Given a preview"
            .x(async () => device = await Device.InAPreviewAsync());

        $"When a scroll by {word} ends after 1.2 seconds"
            .x(() => device.Report(page => page.Scrolled(by, LogWord.Of("outline"), TimeSpan.FromSeconds(1.2), TimeSpan.FromMilliseconds(33))));

        "Then the log has one line for it"
            .x(() => device.LinesWithoutTime[^1].ShouldBe($"user.page.scroll by={word} on=outline lasted=1.2s stutter=0.033s"));
    }
}
