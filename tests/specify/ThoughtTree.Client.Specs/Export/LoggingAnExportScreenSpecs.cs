using LambdaTale;
using ThoughtTree.Client.Specs.Support;

namespace ThoughtTree.Client.Specs.Export;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-042")]
[Trait("ADR", "ADR-051")]
[Collection(SharedBrowser.Name)]
public sealed class LoggingAnExportScreenSpecs(BrowserFixture browser)
{
    private const string Between = @"[^\n]*\n(?:(?!user\.)[\s\S])*";

    private static readonly string[] KeysFromTheSheetToItsAnswer = ["Tab", "Tab", "Tab", "Space", "Tab"];

    [Scenario]
    public void D_205_The_taps_of_an_export_are_logged_in_order_with_the_parts_they_hit()
    {
        PhoneAppLog log = default!;

        "Given a preview in which the user exported 'Ideas' as OPML with the finger"
            .x(async () =>
            {
                log = await PhoneAppLog.OpenInAPreviewAsync(browser, "Ideas\n  Draft");
                var export = new PhoneExport(log.Phone);
                await export.OpenExportOfAsync("Ideas");
                await export.ChooseOpmlAsync();
                await export.TickTheWarningAsync();
                await export.ExportAsync();
            })
            .Teardown(async () => await log.Phone.CloseAsync());

        "When the user opens the log"
            .x(async () => await log.OpenAsync());

        "Then the log has each tap with its part, then the event and the message"
            .x(async () => await log.ShouldHoldLinesLikeAsync(string.Join(
                Between,
                @"user\.export\.open by=tap on=open-export",
                @"user\.export\.choose-format by=tap on=sheet-option",
                @"user\.export\.confirm-warning by=tap on=sheet-option",
                @"user\.export\.save by=tap on=sheet-answer") + @"[^\n]*\n[\s\S]*app\.item\.export\n[\s\S]*app\.page\.show-message kind=exported\n"));
    }

    [Scenario]
    public void D_205_The_tap_on_What_this_means_is_logged_with_its_part()
    {
        PhoneAppLog log = default!;

        "Given a preview in which the user asked what the warning means in a later export of 'Ideas'"
            .x(async () =>
            {
                log = await PhoneAppLog.OpenInAPreviewAsync(browser, "Ideas\n  Draft");
                var export = new PhoneExport(log.Phone);
                await export.ExportForTheFirstTimeAsync("Ideas");
                await export.OpenExportOfAsync("Ideas");
                await export.AskWhatThisMeansAsync();
                await export.TapCloseAsync();
            })
            .Teardown(async () => await log.Phone.CloseAsync());

        "When the user opens the log"
            .x(async () => await log.OpenAsync());

        "Then the log has the question with its tap"
            .x(async () => await log.ShouldHoldAsync("user.export.explain-warning by=tap on=sheet-link"));
    }

    [Scenario]
    public void D_205_An_export_with_the_keyboard_is_logged_with_the_key_as_its_cause()
    {
        PhoneAppLog log = default!;

        "Given a preview in which the user ticked the warning of 'Ideas' with Space and saved with Enter"
            .x(async () =>
            {
                log = await PhoneAppLog.OpenInAPreviewAsync(browser, "Ideas\n  Draft");
                var export = new PhoneExport(log.Phone);
                await export.OpenExportOfAsync("Ideas");
                foreach (var key in KeysFromTheSheetToItsAnswer)
                {
                    await log.Phone.PressAsync(key);
                }

                await export.SaveWhileAsync(async () => await log.Phone.PressAsync("Enter"));
            })
            .Teardown(async () => await log.Phone.CloseAsync());

        "When the user opens the log"
            .x(async () => await log.OpenAsync());

        "Then the confirming and the saving have the key"
            .x(async () => await log.ShouldHoldLinesLikeAsync(@"user\.export\.confirm-warning by=key on=sheet-option[\s\S]+user\.export\.save by=key on=sheet-answer"));
    }
}
