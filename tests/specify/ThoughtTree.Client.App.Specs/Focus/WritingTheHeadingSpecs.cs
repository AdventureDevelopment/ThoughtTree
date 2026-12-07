using LambdaTale;
using ThoughtTree.Client.App.Focus;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Focus;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
public sealed class WritingTheHeadingSpecs
{
    [Scenario]
    public void D_77_Enter_in_the_heading_saves_the_new_title_and_ends_writing()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with its heading being written"
            .x(() => device.Write("Ideas").Focus("Ideas").StartWritingHeading());

        "When the user changes it to 'Ideas and plans' and presses Enter"
            .x(() => device.WriteHeading("Ideas and plans\n"));

        "Then the heading reads 'Ideas and plans' and nothing is written any more"
            .x(() =>
            {
                device.Heading.ShouldBe("Ideas and plans");
                device.Writing.ShouldBe(Writing.Nothing);
            });

        "And the heading gets a fresh field, without the line break"
            .x(() => device.HeadingRevision.ShouldBe(FieldRevision.First.Next()));

        "And the outline shows 'Ideas and plans'"
            .x(() => device.Outline.ShouldBe("- Ideas and plans"));
    }

    [Scenario]
    public void D_94_Escape_in_the_heading_brings_back_the_title()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with its heading changed to 'Plans'"
            .x(() => device.Write("Ideas").Focus("Ideas").StartWritingHeading().WriteHeading("Plans"));

        "When the user presses Escape"
            .x(() => device.CancelHeading());

        "Then the heading reads 'Ideas' and nothing is written any more"
            .x(() =>
            {
                device.Heading.ShouldBe("Ideas");
                device.Writing.ShouldBe(Writing.Nothing);
            });
    }

    [Scenario]
    public void D_100_An_erased_heading_keeps_the_thought_with_an_empty_title()
    {
        var device = new Device();

        "Given Focus on 'Ideas' with 'Draft' inside and its heading being written"
            .x(() => device.Write("Ideas", "  Draft").Focus("Ideas").StartWritingHeading());

        "When the user erases the heading and taps Done"
            .x(() => device.WriteHeading("").Done());

        "Then the thought keeps 'Draft' inside with an empty title"
            .x(() =>
            {
                device.Heading.ShouldBe("");
                device.Outline.ShouldBe("- (untitled)\n  - Draft");
            });
    }
}
