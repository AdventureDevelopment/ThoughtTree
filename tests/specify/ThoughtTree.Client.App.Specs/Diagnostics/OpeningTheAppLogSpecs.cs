using LambdaTale;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Diagnostics;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-051")]
public sealed class OpeningTheAppLogSpecs
{
    [Scenario]
    public void D_205_Everywhere_else_the_log_is_off_and_nothing_is_noted_or_kept()
    {
        Device device = default!;

        "Given the app outside the previews and the test site, with 'Ideas' written"
            .x(async () => device = (await Device.InProductionAsync()).Write("Ideas"));

        "When the user opens the app log"
            .x(() => device.OpenAppLog());

        "Then the sheet shows it off and without lines, and nothing was written to the device"
            .x(() =>
            {
                device.AppLogSheet!.Keeping.ShouldBe(LogKeeping.Off);
                device.ShownLog.ShouldBe("thoughttree-app-log 2");
                device.LogWrites.ShouldBe(0);
            });
    }

    [Scenario]
    public void D_205_On_the_test_site_the_log_is_always_on()
    {
        Device device = default!;

        "Given the app on the test site"
            .x(async () => device = await Device.OnTheTestSiteAsync());

        "When the user opens the app log"
            .x(() => device.OpenAppLog());

        "Then it is always on, and the log names the place"
            .x(() =>
            {
                device.AppLogSheet!.Keeping.ShouldBe(LogKeeping.Always);
                device.ShownLog.ShouldContain("environment=test");
            });
    }

    [Scenario]
    public void D_205_Where_the_browser_keeps_nothing_the_sheet_says_so_and_logging_goes_on()
    {
        Device device = default!;

        "Given a preview in a browser that keeps nothing"
            .x(async () => device = await Device.InAPreviewThatKeepsNothingAsync());

        "When the user opens the app log"
            .x(() => device.OpenAppLog());

        "Then the sheet knows that nothing is kept, and shows the log"
            .x(() =>
            {
                device.AppLogSheet!.Storage.ShouldBe(LogStorage.NotKept);
                device.ShownLog.ShouldContain("app.page.open");
            });
    }
}
