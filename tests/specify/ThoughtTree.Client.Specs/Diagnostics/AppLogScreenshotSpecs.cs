using LambdaTale;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Diagnostics;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-064")]
[Trait("ADR", "ADR-094")]
[Collection(SharedBrowser.Name)]
public sealed class AppLogScreenshotSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_205_The_log_off_and_then_on_is_saved_as_screenshots_on_phone_and_tablet_in_light_and_dark()
    {
        EveryLook screens = default!;

        "Given the app open on phone and tablet, in light and dark"
            .x(async () => screens = await EveryLook.OpenAsync(browser))
            .Teardown(async () => await screens.CloseAsync());

        "When the user opens the app log"
            .x(async () => await screens.DoAsync(phone => new PhoneAppLog(phone).OpenAsync()));

        "Then it is off, and each screen is saved as a screenshot"
            .x(async () =>
            {
                await screens.DoAsync(phone => new PhoneAppLog(phone).ShouldBeOffAsync());
                await screens.SaveScreenshotsAsync("app-log-off");
            });

        "When the user switches it on"
            .x(async () => await screens.DoAsync(phone => new PhoneAppLog(phone).SwitchAsync()));

        "Then it shows its first lines, and each screen is saved as a screenshot"
            .x(async () =>
            {
                await screens.DoAsync(phone => new PhoneAppLog(phone).ShouldHoldAsync("user.log.switch-on by=tap"));
                await screens.SaveScreenshotsAsync("app-log-on");
            });
    }

    [Scenario]
    public void D_205_The_log_of_a_preview_is_saved_as_screenshots_on_phone_and_tablet_in_light_and_dark()
    {
        EveryLook screens = default!;

        "Given a preview open on phone and tablet, in light and dark, in which 'Ideas' was written"
            .x(async () =>
            {
                screens = await EveryLook.OpenInAPreviewAsync(browser);
                await screens.DoAsync(phone => phone.WriteAsync("Ideas"));
            })
            .Teardown(async () => await screens.CloseAsync());

        "When the user opens the app log"
            .x(async () => await screens.DoAsync(phone => new PhoneAppLog(phone).OpenAsync()));

        "Then it is on without a switch"
            .x(async () => await screens.DoAsync(phone => new PhoneAppLog(phone).ShouldBeOnWithoutASwitchAsync()));

        "And each screen is saved as a screenshot"
            .x(async () => await screens.SaveScreenshotsAsync("app-log-preview"));
    }
}
