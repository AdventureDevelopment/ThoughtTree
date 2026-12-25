using LambdaTale;
using ThoughtTree.Client.Diagnostics;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Diagnostics;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-033")]
[Trait("ADR", "ADR-051")]
[Trait("ADR", "ADR-064")]
[Collection(SharedBrowser.Name)]
public sealed class ClearingTheLogScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_205_Clear_empties_the_sheet_and_says_so()
    {
        PhoneAppLog log = default!;

        "Given the log of a preview open"
            .x(async () =>
            {
                log = await PhoneAppLog.OpenInAPreviewAsync(browser);
                await log.OpenAsync();
            })
            .Teardown(async () => await log.Phone.CloseAsync());

        "When the user taps Clear log"
            .x(async () => await log.ClearAsync());

        "Then the sheet says that it is cleared, and the lines are gone"
            .x(async () =>
            {
                await log.ShouldSayAsync(AppLogTexts.Cleared);
                await log.ShouldNotHoldAsync("user.menu.open-more");
            });
    }
}
