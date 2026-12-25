using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Export;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-051")]
public sealed class LoggingAnExportSpecs
{
    [Scenario]
    public void D_205_An_export_is_logged_with_its_event_and_its_message()
    {
        Device device = default!;
        var before = 0;

        "Given a preview with 'Ideas'"
            .x(async () =>
            {
                device = (await Device.InAPreviewAsync()).Write("Ideas");
                before = device.LinesWithoutTime.Count;
            });

        "When the user exports 'Ideas'"
            .x(async () => await device.ExportAsync("Ideas"));

        "Then the log has the kind of event and the kind of message, and nothing of the title"
            .x(() =>
            {
                device.LinesWithoutTime.Skip(before).ShouldContain("app.item.export");
                device.LinesWithoutTime.Skip(before).ShouldContain("app.page.show-message kind=exported");
                device.Log.ShouldNotContain("Ideas");
            });
    }
}
