using LambdaTale;
using ThoughtTree.Client.App.Export;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Export;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
public sealed class ShowingTheExportMessageSpecs
{
    [Scenario]
    public void D_180_After_the_export_a_message_names_the_file_and_the_number_of_items()
    {
        var device = new Device();

        "Given 'Ideas' with 'Draft' inside it"
            .x(() => device.Write("Ideas", "  Draft"));

        "When the user exports 'Ideas'"
            .x(async () => await device.ExportAsync("Ideas"));

        "Then the message names two items and the file"
            .x(() => device.Message.ShouldBe(new ExportMessage(new ItemCount(2), new ReadableFileName("Ideas-UNENCRYPTED.md"))));
    }

    [Scenario]
    public void D_128_A_file_that_could_not_be_saved_is_said()
    {
        var device = new Device();

        "Given a device that cannot save files"
            .x(() => device.Write("Ideas").RefuseToSave());

        "When the user exports 'Ideas'"
            .x(async () => await device.ExportAsync("Ideas"));

        "Then the message says that the file was not saved"
            .x(() => device.Message.ShouldBe(new NotSavedMessage()));
    }
}
