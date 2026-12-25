using LambdaTale;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Diagnostics;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-033")]
[Trait("ADR", "ADR-051")]
[Trait("ADR", "ADR-064")]
[Collection(SharedBrowser.Name)]
public sealed class OpeningTheAppLogScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_205_The_keyboard_opens_the_log_from_More_and_Escape_closes_it()
    {
        PhoneAppLog log = default!;

        "Given the app open on a phone"
            .x(async () => log = await PhoneAppLog.OpenAsync(browser))
            .Teardown(async () => await log.Phone.CloseAsync());

        "When the user opens the log from More with the keyboard"
            .x(async () =>
            {
                await log.Phone.More.TapMoreAsync();
                await log.Phone.PressAsync("ArrowUp");
                await log.Phone.PressAsync("Enter");
            });

        "Then the sheet has the keyboard and shows the log off"
            .x(async () =>
            {
                await log.ShouldHaveTheKeyboardAsync();
                await log.ShouldBeOffAsync();
            });

        "When the user presses Escape"
            .x(async () => await log.Phone.PressAsync("Escape"));

        "Then the sheet is closed"
            .x(async () => await log.ShouldBeGoneAsync());
    }
}
