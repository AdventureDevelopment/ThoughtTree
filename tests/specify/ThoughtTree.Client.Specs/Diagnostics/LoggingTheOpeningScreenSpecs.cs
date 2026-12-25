using LambdaTale;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Diagnostics;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-033")]
[Trait("ADR", "ADR-051")]
[Trait("ADR", "ADR-064")]
[Collection(SharedBrowser.Name)]
public sealed class LoggingTheOpeningScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_205_The_log_shows_what_the_opening_of_the_page_consisted_of()
    {
        PhoneAppLog log = default!;

        "Given a preview that the user reloaded"
            .x(async () =>
            {
                log = await PhoneAppLog.OpenInAPreviewAsync(browser);
                await log.Phone.ReloadAsync();
            })
            .Teardown(async () => await log.Phone.CloseAsync());

        "When the user opens the log"
            .x(async () => await log.OpenAsync());

        "Then it has the first answer, the files, the start of the app and the first picture with the tree"
            .x(async () =>
            {
                await log.ShouldHoldLinesLikeAsync(@"\n\n0\.000 app\.page\.open[\s\S]+\n\d+\.\d{3} app\.page\.get-first-answer\n\d+\.\d{3} app\.page\.fetch-files from=(network|cache|both)\n");
                await log.ShouldHoldLinesLikeAsync(@"\n\n0\.000 app\.page\.open[\s\S]+\n\d+\.\d{3} app\.page\.start-app\n");
                await log.ShouldHoldLinesLikeAsync(@"\n\n0\.000 app\.page\.open[\s\S]+\n\d+\.\d{3} app\.tree\.show rows=\d+\n");
            });
    }
}
