using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Focus;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
public sealed class ShowingTheTitleSpecs
{
    [Scenario]
    public void D_70_D_202_Focus_shows_its_title_formatted_without_markers()
    {
        var device = new Device();

        "Given the item 'Read **slowly**, then *write*'"
            .x(() => device.Write("Read **slowly**, then *write*"));

        "When the user focuses it"
            .x(() => device.Focus("Read **slowly**, then *write*"));

        "Then Focus shows the title formatted, without its markers"
            .x(() => device.FocusTitleShownAs.ShouldBe("Read <strong>slowly</strong>, then <em>write</em>"));
    }

    [Scenario]
    public void D_70_D_202_A_link_in_the_Focus_title_stays_typed_text()
    {
        var device = new Device();

        "Given the item 'Slides: [the talk](https://example.org/talk)'"
            .x(() => device.Write("Slides: [the talk](https://example.org/talk)"));

        "When the user focuses it"
            .x(() => device.Focus("Slides: [the talk](https://example.org/talk)"));

        "Then Focus shows the link as typed text"
            .x(() => device.FocusTitleShownAs.ShouldBe("Slides: [the talk](https://example.org/talk)"));
    }
}
