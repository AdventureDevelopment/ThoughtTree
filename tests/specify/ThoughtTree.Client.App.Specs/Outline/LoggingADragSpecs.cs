using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-051")]
public sealed class LoggingADragSpecs
{
    [Scenario]
    public void D_205_Holding_a_row_while_another_is_edited_is_a_refused_lift()
    {
        Device device = default!;

        "Given a preview with 'Ideas' and 'Plans', in which 'Ideas' is being edited"
            .x(async () => device = (await Device.InAPreviewAsync()).Write("Ideas", "Plans").Edit("Ideas"));

        "When the user holds 'Plans'"
            .x(() => device.Lift("Plans"));

        "Then the log says that it was not lifted"
            .x(() => device.LinesWithoutTime.Last(IsOfADrag).ShouldBe("app.item.lift outcome=refused"));
    }

    [Scenario]
    public void D_205_Holding_the_inbox_is_a_refused_lift()
    {
        Device device = default!;

        "Given a preview"
            .x(async () => device = await Device.InAPreviewAsync());

        "When the user holds the inbox"
            .x(() => device.Lift("Inbox"));

        "Then the log says that it was not lifted"
            .x(() => device.LinesWithoutTime.Last(IsOfADrag).ShouldBe("app.item.lift outcome=refused"));
    }

    [Scenario]
    public void D_205_A_row_that_is_lifted_says_so_without_an_outcome()
    {
        Device device = default!;

        "Given a preview with 'Ideas'"
            .x(async () => device = (await Device.InAPreviewAsync()).Write("Ideas"));

        "When the user holds 'Ideas'"
            .x(() => device.Lift("Ideas"));

        "Then the log has the lift"
            .x(() => device.LinesWithoutTime.Last(IsOfADrag).ShouldBe("app.item.lift"));
    }

    private static bool IsOfADrag(string line) => line.Contains(".item.lift", StringComparison.Ordinal);
}
