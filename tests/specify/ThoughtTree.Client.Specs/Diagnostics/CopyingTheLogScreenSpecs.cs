using LambdaTale;
using ThoughtTree.Client.Diagnostics;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Diagnostics;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-033")]
[Trait("ADR", "ADR-051")]
[Trait("ADR", "ADR-064")]
[Collection(SharedBrowser.Name)]
public sealed class CopyingTheLogScreenSpecs(BrowserFixture browser)
{
    [Scenario]
    public void D_205_Copy_takes_the_text_as_the_user_changed_it()
    {
        PhoneAppLog log = default!;

        "Given the log of a preview open, with its text changed to 'only this'"
            .x(async () =>
            {
                log = await PhoneAppLog.OpenInAPreviewAsync(browser);
                await log.OpenAsync();
                await log.ReplaceTheTextAsync("only this");
            })
            .Teardown(async () => await log.Phone.CloseAsync());

        "When the user taps Copy"
            .x(async () => await log.CopyAsync());

        "Then the changed text is copied, the sheet is closed, and a message says that nothing was sent"
            .x(async () =>
            {
                await log.ShouldAnnounceTheCopyAsync();
                await log.ShouldBeGoneAsync();
                await log.ShouldHaveCopiedAsync("only this");
            });
    }

    [Scenario]
    public void D_205_Where_the_browser_refuses_the_text_is_selected()
    {
        PhoneAppLog log = default!;

        "Given the log of a preview open"
            .x(async () =>
            {
                log = await PhoneAppLog.OpenInAPreviewAsync(browser);
                await log.OpenAsync();
            })
            .Teardown(async () => await log.Phone.CloseAsync());

        "When the user taps Copy in a browser that refuses the clipboard"
            .x(async () => await log.CopyInABrowserThatRefusesAsync());

        "Then the sheet says so, with the whole text selected"
            .x(async () =>
            {
                await log.ShouldSayAsync(AppLogTexts.CopyRefused);
                await log.ShouldHaveTheTextSelectedAsync();
            });
    }
}
