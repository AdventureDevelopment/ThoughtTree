using LambdaTale;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Focus;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
public sealed class WritingTheTitleSpecs
{
    [Scenario]
    public void D_77_Enter_in_the_title_saves_it_and_ends_writing()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with its title being written"
            .x(() => device.Write("Ideas").Focus("Ideas").StartWritingTitle());

        "When the user changes it to 'Ideas and plans' and presses Enter"
            .x(() => device.WriteTitle("Ideas and plans\n"));

        "Then the title reads 'Ideas and plans' and nothing is written any more"
            .x(() =>
            {
                device.FocusTitle.ShouldBe("Ideas and plans");
                device.Writing.ShouldBe(Writing.Nothing);
            });

        "And the title gets a fresh field, without the line break"
            .x(() => device.TitleRevision.ShouldBe(FieldRevision.First.Next()));

        "And the outline shows 'Ideas and plans'"
            .x(() => device.Outline.ShouldBe("- Ideas and plans"));
    }

    [Scenario]
    public void D_94_Escape_in_the_title_brings_back_the_saved_title()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with its title changed to 'Plans'"
            .x(() => device.Write("Ideas").Focus("Ideas").StartWritingTitle().WriteTitle("Plans"));

        "When the user presses Escape"
            .x(() => device.CancelTitle());

        "Then the title reads 'Ideas' and nothing is written any more"
            .x(() =>
            {
                device.FocusTitle.ShouldBe("Ideas");
                device.Writing.ShouldBe(Writing.Nothing);
            });
    }

    [Scenario]
    public void D_100_An_erased_title_keeps_the_thought_with_an_empty_title()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with 'Draft' inside and its title being written"
            .x(() => device.Write("Ideas", "  Draft").Focus("Ideas").StartWritingTitle());

        "When the user erases the title and taps Done"
            .x(() => device.WriteTitle("").Done());

        "Then the thought keeps 'Draft' inside with an empty title"
            .x(() =>
            {
                device.FocusTitle.ShouldBe("");
                device.Outline.ShouldBe("- (untitled)\n  - Draft");
            });
    }
}
