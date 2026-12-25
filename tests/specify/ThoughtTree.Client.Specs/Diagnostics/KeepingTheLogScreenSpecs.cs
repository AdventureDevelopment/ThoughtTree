using LambdaTale;
using ThoughtTree.Client.Diagnostics;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Diagnostics;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-033")]
[Trait("ADR", "ADR-051")]
[Trait("ADR", "ADR-064")]
[Collection(SharedBrowser.Name)]
public sealed class KeepingTheLogScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_205_After_a_reload_the_log_shows_what_was_before()
    {
        PhoneAppLog log = default!;

        "Given a preview in which the user opened and closed the app log, then reloaded the page"
            .x(async () =>
            {
                log = await PhoneAppLog.OpenInAPreviewAsync(browser);
                await log.OpenAsync();
                await log.CloseAsync();
                await log.Phone.ReloadAsync();
            })
            .Teardown(async () => await log.Phone.CloseAsync());

        "When the user opens the log"
            .x(async () => await log.OpenAsync());

        "Then the lines before the reload are there, and the new loading knows that the page was closed"
            .x(async () => await log.ShouldHoldLinesLikeAsync(@"app\.page\.open previous=none[\s\S]+user\.page\.close-sheet[\s\S]+app\.page\.close\n\n0\.000 app\.page\.open previous=closed"));
    }

    [Scenario]
    public void D_205_Where_the_browser_stops_keeping_the_log_one_line_and_the_sheet_say_so()
    {
        PhoneAppLog log = default!;

        "Given a preview in a browser that no longer stores anything"
            .x(async () =>
            {
                log = await PhoneAppLog.OpenInAPreviewAsync(browser);
                await log.RefuseTheStorageOnceStoredAsync();
            })
            .Teardown(async () => await log.Phone.CloseAsync());

        "When the user opens the log a second time"
            .x(async () =>
            {
                await log.OpenAsync();
                await log.CloseAsync();
                await log.OpenAsync();
            });

        "Then the sheet says that nothing is kept, and the log has one error"
            .x(async () =>
            {
                await log.ShouldSayAsync(AppLogTexts.NotKept);
                await log.ShouldHoldOnceAsync("app.page.error type=");
            });
    }

    [Scenario]
    public void D_205_What_was_cleared_does_not_come_back_with_a_reload()
    {
        PhoneAppLog log = default!;

        "Given a preview whose log the user cleared before reloading the page"
            .x(async () =>
            {
                log = await PhoneAppLog.OpenInAPreviewAsync(browser);
                await log.Phone.WriteAsync("Ideas");
                await log.OpenAsync();
                await log.ClearAsync();
                await log.CloseAsync();
                await log.Phone.ReloadAsync();
            })
            .Teardown(async () => await log.Phone.CloseAsync());

        "When the user opens the log"
            .x(async () => await log.OpenAsync());

        "Then it has the clearing and nothing from before"
            .x(async () =>
            {
                await log.ShouldHoldAsync("user.log.clear by=tap");
                await log.ShouldNotHoldAsync("app.item.create");
            });
    }
}
