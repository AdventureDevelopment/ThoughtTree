using LambdaTale;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
public sealed class ShowingTitlesSpecs
{
    [Scenario]
    public void D_70_A_title_shows_bold_italic_strikethrough_and_code_formatted()
    {
        var device = new Device();

        "When the user writes the title 'Read **slowly**, then *write* ~~twice~~ `git`'"
            .x(() => device.Write("Read **slowly**, then *write* ~~twice~~ `git`"));

        "Then the row shows the title formatted, without its markers"
            .x(() => device.TitleShownAs("Read **slowly**, then *write* ~~twice~~ `git`")
                .ShouldBe("Read <strong>slowly</strong>, then <em>write</em> <s>twice</s> <code>git</code>"));
    }

    [Scenario]
    public void D_70_A_link_in_a_title_stays_typed_text()
    {
        var device = new Device();

        "When the user writes the title 'Slides: [the talk](https://example.org/talk)'"
            .x(() => device.Write("Slides: [the talk](https://example.org/talk)"));

        "Then the row shows the link as typed text"
            .x(() => device.TitleShownAs("Slides: [the talk](https://example.org/talk)").ShouldBe("Slides: [the talk](https://example.org/talk)"));
    }

    [Scenario]
    public void D_70_A_picture_in_a_title_stays_typed_text()
    {
        var device = new Device();

        "When the user writes the title 'Chart ![a chart](https://example.org/chart.png)'"
            .x(() => device.Write("Chart ![a chart](https://example.org/chart.png)"));

        "Then the row shows the picture as typed text"
            .x(() => device.TitleShownAs("Chart ![a chart](https://example.org/chart.png)").ShouldBe("Chart ![a chart](https://example.org/chart.png)"));
    }

    [Scenario]
    public void D_70_A_title_being_edited_keeps_its_markers()
    {
        var device = new Device();

        "Given the item 'Read **slowly**'"
            .x(() => device.Write("Read **slowly**"));

        "When the user edits it"
            .x(() => device.Edit("Read **slowly**"));

        "Then the field holds the title with its markers"
            .x(() => device.Outline.ShouldBe("- Read **slowly**|"));
    }

    [Scenario]
    public void D_70_The_message_after_a_drop_names_the_new_parent_without_markers()
    {
        var device = new Device();

        "Given the items '**Plans**' and 'Travel', with 'Travel' dragged over the middle of '**Plans**'"
            .x(() => device.Write("**Plans**", "Travel").Lift("Travel").DragOverMiddleOf("**Plans**"));

        "When the user lets go"
            .x(() => device.Drop());

        "Then the message names 'Plans' without its markers"
            .x(() => device.Message.ShouldBe(new MoveMessage(new TitleText("Plans"))));
    }
}
