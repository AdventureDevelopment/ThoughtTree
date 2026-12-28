using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-051")]
public sealed class LoggingMessagesSpecs
{
    private static readonly Dictionary<string, Func<Device, Task>> Actions = new()
    {
        ["captured"] = device => Task.FromResult(device.Capture().Type("Call Anna").Enter().CloseCapture()),
        ["moved"] = device => Task.FromResult(device.Write("Ideas", "Travel").Lift("Travel").DragOverMiddleOf("Ideas").Drop()),
        ["imported"] = device => device.Write("Ideas").ImportFileAsync("Ideas", "garden.md", "# Garden\n"),
        ["log-copied"] = device => device.OpenAppLog().CopyTheLogAsync(),
    };

    public static TheoryData<string> Kinds => [.. Actions.Keys];

    [Scenario]
    [MemberData(nameof(Kinds))]
    public void D_205_A_message_is_in_the_log_by_its_kind(string kind)
    {
        Device device = default!;

        "Given a preview"
            .x(async () => device = await Device.InAPreviewAsync());

        "When the user does what ends in a message of this kind"
            .x(async () => await Actions[kind](device));

        "Then the log has the kind of the message"
            .x(() => device.LinesWithoutTime.Where(line => line.StartsWith("app.page.show-message", StringComparison.Ordinal)).ShouldBe([$"app.page.show-message kind={kind}"]));
    }
}
