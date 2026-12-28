using LambdaTale;
using ThoughtTree.Client.Specs.Support;
using ThoughtTree.Testing;

namespace ThoughtTree.Client.Specs.SpecHost;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-034")]
[Collection(SharedBrowser.Name)]
public sealed class SpecHostSpecs(BrowserFixture browser)
{
    private const string Ideas = "Ideas\n  Draft\nPlans";

    private const string IdeasShown = "- Ideas\n  - Draft\n- Plans";

    private const string Reading = "Reading list";

    [Scenario]
    public void The_app_starts_with_the_tree_the_spec_loads()
    {
        Phone phone = default!;

        "When the app starts on a phone with the tree 'Ideas' with one child, then 'Plans'"
            .x(async () => phone = await Phone.OpenWithTreeAsync(browser, Ideas))
            .Teardown(async () => await phone.CloseAsync());

        "Then it shows that tree"
            .x(async () => await phone.ShouldShowAsync($"{IdeasShown}\n{Texts.InboxLine}"));
    }

    [Scenario]
    public void Loading_a_tree_replaces_the_one_shown()
    {
        Phone phone = default!;

        "Given the app open on a phone with the tree 'Ideas' with one child, then 'Plans'"
            .x(async () => phone = await Phone.OpenWithTreeAsync(browser, Ideas))
            .Teardown(async () => await phone.CloseAsync());

        "When the spec loads a tree with only 'Reading list'"
            .x(async () => await phone.LoadAsync(Reading));

        "Then the app shows only 'Reading list'"
            .x(async () => await phone.ShouldShowAsync($"- {Reading}\n{Texts.InboxLine}"));
    }

    [Scenario]
    public void Resetting_starts_the_app_as_on_its_first_start()
    {
        Phone phone = default!;

        "Given the app open on a phone with the tree 'Ideas' with one child, then 'Plans'"
            .x(async () => phone = await Phone.OpenWithTreeAsync(browser, Ideas))
            .Teardown(async () => await phone.CloseAsync());

        "When the spec resets the app"
            .x(async () => await phone.ResetAsync());

        "Then the app shows the tutorial first"
            .x(async () => await phone.ShouldShowFirstItemAsync(Texts.TutorialFirstLine));
    }

    [Scenario]
    public void Resetting_takes_the_message_of_the_run_before_away()
    {
        Phone phone = default!;

        "Given the message about an export showing on a phone"
            .x(async () =>
            {
                phone = await Phone.OpenWithTreeAsync(browser, Reading);
                var export = new PhoneExport(phone);
                await export.ExportForTheFirstTimeAsync(Reading);
                await export.ShouldAnnounceTheFileAsync("Reading-list-UNENCRYPTED.md", 1);
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the spec resets the app"
            .x(async () => await phone.ResetAsync());

        "Then no message shows"
            .x(async () => await phone.Messages.ShouldShowNoMessageAsync());
    }

    [Scenario]
    public void Resetting_takes_the_open_sheet_of_the_run_before_away()
    {
        Phone phone = default!;
        PhoneExport export = default!;

        "Given the export of 'Reading list' open on a phone"
            .x(async () =>
            {
                phone = await Phone.OpenWithTreeAsync(browser, Reading);
                export = new PhoneExport(phone);
                await export.OpenExportOfAsync(Reading);
            })
            .Teardown(async () => await phone.CloseAsync());

        "When the spec resets the app"
            .x(async () => await phone.ResetAsync());

        "Then no sheet is open"
            .x(async () => await export.ShouldShowNoSheetAsync());
    }

    [Scenario]
    public void Every_run_starts_at_the_same_time()
    {
        Phone phone = default!;

        "When the app starts on a phone"
            .x(async () => phone = await Phone.OpenAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "Then its clock reads the start time of every run"
            .x(async () => await phone.ShouldKeepTimeAsync(SpecClock.StartOfEveryRun));
    }

    [Scenario]
    public void Time_moves_only_when_the_spec_moves_it()
    {
        Phone phone = default!;

        "Given the app open on a phone"
            .x(async () => phone = await Phone.OpenAsync(browser))
            .Teardown(async () => await phone.CloseAsync());

        "When the spec moves the time on by five minutes"
            .x(async () => await phone.AdvanceTimeAsync(TimeSpan.FromMinutes(5)));

        "Then the app's clock reads five minutes after the start"
            .x(async () => await phone.ShouldKeepTimeAsync(SpecClock.StartOfEveryRun.AddMinutes(5)));
    }
}
