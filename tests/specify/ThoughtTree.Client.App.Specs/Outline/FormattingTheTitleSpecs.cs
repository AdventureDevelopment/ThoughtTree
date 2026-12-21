using LambdaTale;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
public sealed class FormattingTheTitleSpecs
{
    [Scenario]
    public void D_152_Bold_wraps_the_selected_words_of_a_title_in_two_stars()
    {
        var device = new Device();

        "Given 'Read slowly' being edited with 'slowly' selected"
            .x(() => device.Write("Read slowly").Edit("Read slowly").SelectInTitle("Read «slowly»"));

        "When the user formats the selection bold"
            .x(() => device.FormatTitle(TitleCommand.Bold));

        "Then the title reads 'Read **slowly**' with 'slowly' still selected"
            .x(() => device.TitleWithSelection.ShouldBe("Read **«slowly»**"));
    }

    [Scenario]
    public void D_152_Italic_wraps_the_selected_words_of_a_title_in_one_star()
    {
        var device = new Device();

        "Given 'Read slowly' being edited with 'slowly' selected"
            .x(() => device.Write("Read slowly").Edit("Read slowly").SelectInTitle("Read «slowly»"));

        "When the user formats the selection italic"
            .x(() => device.FormatTitle(TitleCommand.Italic));

        "Then the title reads 'Read *slowly*' with 'slowly' still selected"
            .x(() => device.TitleWithSelection.ShouldBe("Read *«slowly»*"));
    }

    [Scenario]
    public void D_152_Bold_on_bold_words_of_a_title_removes_the_stars()
    {
        var device = new Device();

        "Given 'Read **slowly**' being edited with 'slowly' selected"
            .x(() => device.Write("Read **slowly**").Edit("Read **slowly**").SelectInTitle("Read **«slowly»**"));

        "When the user formats the selection bold"
            .x(() => device.FormatTitle(TitleCommand.Bold));

        "Then the title reads 'Read slowly' with 'slowly' still selected"
            .x(() => device.TitleWithSelection.ShouldBe("Read «slowly»"));
    }
}
