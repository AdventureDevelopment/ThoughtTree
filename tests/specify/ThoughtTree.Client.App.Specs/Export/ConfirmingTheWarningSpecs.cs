using LambdaTale;
using ThoughtTree.Client.App.Export;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Export;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-019")]
[Trait("ADR", "ADR-041")]
public sealed class ConfirmingTheWarningSpecs
{
    [Scenario]
    public void D_180_Nothing_is_exported_before_the_full_warning_is_ticked()
    {
        var device = new Device();

        "Given the first export of 'Ideas' open with its warning not ticked"
            .x(() => device.Write("Ideas").OpenExport("Ideas"));

        "When the user asks to export"
            .x(async () => await device.ExportAsync());

        "Then no file is saved and the sheet stays open"
            .x(() =>
            {
                device.SavedFiles.ShouldBeEmpty();
                device.ExportSheet.ShouldNotBeNull();
            });
    }

    [Scenario]
    public void D_180_Ticking_the_warning_allows_the_export_and_a_second_tick_takes_it_back()
    {
        var device = new Device();
        var afterOneTick = false;

        "Given the first export of 'Ideas' open"
            .x(() => device.Write("Ideas").OpenExport("Ideas"));

        "When the user ticks the warning and then ticks it again"
            .x(() =>
            {
                afterOneTick = device.TickTheWarning().ExportSheet?.MayExport() is true;
                device.TickTheWarning();
            });

        "Then the export was allowed after the first tick and is not after the second"
            .x(() =>
            {
                afterOneTick.ShouldBeTrue();
                device.ExportSheet?.MayExport().ShouldBeFalse();
            });
    }

    [Scenario]
    public void D_180_What_this_means_unfolds_the_full_text_and_the_export_stays_allowed()
    {
        var device = new Device();

        "Given a later export of 'Ideas' open with the short warning"
            .x(async () =>
            {
                await device.Write("Ideas").ExportAsync("Ideas");
                device.OpenExport("Ideas");
            });

        "When the user asks what this means"
            .x(() => device.AskWhatThisMeans());

        "Then the short warning is explained and the export is still allowed"
            .x(() =>
            {
                device.ExportSheet?.Warning.ShouldBe(ExportWarning.BriefExplained);
                device.ExportSheet?.MayExport().ShouldBeTrue();
            });
    }

    [Scenario]
    public void D_207_Asking_what_this_means_a_second_time_leaves_the_full_text_unfolded()
    {
        var device = new Device();

        "Given a later export of 'Ideas' open with its short warning explained"
            .x(async () =>
            {
                await device.Write("Ideas").ExportAsync("Ideas");
                device.OpenExport("Ideas").AskWhatThisMeans();
            });

        "When the user asks what this means again"
            .x(() => device.AskWhatThisMeans());

        "Then the short warning is still explained"
            .x(() => device.ExportSheet.ShouldNotBeNull().Warning.ShouldBe(ExportWarning.BriefExplained));
    }

    [Scenario]
    public void D_180_Nothing_is_exported_after_the_tick_was_taken_back()
    {
        var device = new Device();

        "Given the first export of 'Ideas' open with its warning ticked and unticked again"
            .x(() => device.Write("Ideas").OpenExport("Ideas").TickTheWarning().TickTheWarning());

        "When the user asks to export"
            .x(async () => await device.ExportAsync());

        "Then no file is saved"
            .x(() => device.SavedFiles.ShouldBeEmpty());
    }
}
