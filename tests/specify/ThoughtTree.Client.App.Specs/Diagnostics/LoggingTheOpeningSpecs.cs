using LambdaTale;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Diagnostics;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-051")]
public sealed class LoggingTheOpeningSpecs
{
    private static readonly PageOpening AfterTwoSeconds = new(TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(0.1), new FetchedFiles(TimeSpan.FromSeconds(1.2), FileSource.Network));

    [Scenario]
    public void D_205_The_parts_of_the_opening_are_a_line_each_with_the_seconds_since_the_page_was_opened()
    {
        Device device = default!;

        "Given a preview whose code runs two seconds after the page was opened"
            .x(async () => device = await Device.InAPreviewOpenedAsync(AfterTwoSeconds));

        "When the browser shows the tree half a second later"
            .x(() => device.ShowTheTree(TimeSpan.FromSeconds(2.5), WhileOpening.InView));

        "Then each part has its line, in order"
            .x(() => device.LogLines.Where(line => !line.StartsWith("0.000", StringComparison.Ordinal)).Skip(1).ShouldBe(
                ["0.100 app.page.get-first-answer", "1.200 app.page.fetch-files from=network", "2.000 app.page.start-app", "2.500 app.tree.show rows=1"]));
    }

    [Scenario]
    public void D_205_A_part_the_browser_does_not_give_has_no_line()
    {
        Device device = default!;

        "Given a browser that knows neither the first answer nor the files"
            .x(async () => device = await Device.InAPreviewOpenedAsync(new PageOpening(TimeSpan.FromSeconds(2), null, null)));

        "When the browser cannot say when the tree was shown"
            .x(() => device.ShowTheTreeUnseen());

        "Then only the start of the app is left"
            .x(() => device.LogLines.Where(line => !line.StartsWith("0.000", StringComparison.Ordinal)).Skip(1).ShouldBe(["2.000 app.page.start-app"]));
    }

    [Scenario]
    public void D_205_A_tree_shown_after_the_page_was_in_the_background_says_so()
    {
        Device device = default!;

        "Given a preview opened in the background"
            .x(async () => device = await Device.InAPreviewOpenedAsync(AfterTwoSeconds));

        "When the user looks at it after a minute"
            .x(() => device.ShowTheTree(TimeSpan.FromMinutes(1), WhileOpening.InTheBackground));

        "Then the line marks its time as misleading"
            .x(() => device.LogLines[^1].ShouldBe("60.000 app.tree.show rows=1 opened=in-the-background"));
    }

    [Scenario]
    public void D_205_The_first_picture_stands_before_an_action_that_came_faster_than_its_report()
    {
        Device device = default!;

        "Given a preview in which a thought was written before the browser reported the first picture"
            .x(async () => device = (await Device.InAPreviewOpenedAsync(AfterTwoSeconds)).Wait(TimeSpan.FromSeconds(1)).Write("Ideas"));

        "When the browser reports it"
            .x(() => device.ShowTheTree(TimeSpan.FromSeconds(2.5), WhileOpening.InView));

        "Then its line comes right after the start, with the rows of the first picture"
            .x(() => device.LogLines.SkipWhile(line => !line.Contains("app.page.start-app", StringComparison.Ordinal)).ElementAt(1).ShouldBe("2.500 app.tree.show rows=1"));
    }

    [Scenario]
    public void D_205_Later_lines_count_from_the_opening_of_the_page_too()
    {
        Device device = default!;

        "Given a preview whose code runs two seconds after the page was opened"
            .x(async () => device = await Device.InAPreviewOpenedAsync(AfterTwoSeconds));

        "When the device is turned three seconds later"
            .x(() => device.Wait(TimeSpan.FromSeconds(3)).Report(page => page.Turned(ScreenTurn.Landscape)));

        "Then the line stands at five seconds"
            .x(() => device.LogLines[^1].ShouldBe("5.000 app.page.rotate to=landscape"));
    }

    [Scenario]
    public void D_205_An_action_before_the_kept_log_is_read_is_logged_like_any_other()
    {
        Device device = default!;

        "Given a preview that is still reading what it kept"
            .x(() => device = Device.InAPreviewStillReading(AfterTwoSeconds));

        "When the user opens More just before the reading ends"
            .x(async () => await device.Wait(TimeSpan.FromSeconds(0.2)).TapOn("more", phone => phone.OpenMore()).FinishReadingAsync());

        "Then the lines say how it was done and when the result showed, after the start of the app"
            .x(() => device.LogLines.TakeLast(3).ShouldBe(["2.000 app.page.start-app", "2.200 user.menu.open-more by=tap on=more", "2.200 app.page.draw rows=1"]));
    }

    [Scenario]
    public void D_205_Where_the_log_is_off_the_opening_leaves_nothing()
    {
        Device device = default!;

        "Given a device whose log is off"
            .x(async () => device = await Device.InProductionAsync());

        "When the browser shows the tree"
            .x(() => device.ShowTheTree(TimeSpan.FromSeconds(1), WhileOpening.InView));

        "Then nothing is logged or stored"
            .x(() =>
            {
                device.LinesWithoutTime.ShouldBeEmpty();
                device.StoredLog.ShouldBeEmpty();
            });
    }
}
