using LambdaTale;
using ThoughtTree.Client.General;
using ThoughtTree.Client.Outline;

namespace ThoughtTree.Client.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-041")]
public sealed class ShowingOfferedCommandsSpecs
{
    private static readonly CommandName Archive = CommandName.Of("planted.archive");

    [Scenario]
    public void An_offered_command_shows_with_the_look_its_feature_brought()
    {
        var look = new OfferedLook(Archive, BarIconShape.Of("M4 4h16"), FeatureText.Of<OutlineTexts>(OutlineTexts.Done), "open-archive");
        OfferedLooks looks = default!;
        ItemMenuEntryLook? shown = null;

        "Given a feature that offers a command and brings its look"
            .x(() => looks = new OfferedLooks(new Offering(Archive), [look]));

        "When the menu asks how the command looks"
            .x(() => shown = looks.Of(Archive));

        "Then it is the look the feature brought"
            .x(() => shown.ShouldBe(new ItemMenuEntryLook(look.Icon, look.Text, null, look.TestId)));
    }

    [Scenario]
    public void The_app_does_not_start_with_an_offered_command_that_has_no_look()
    {
        Offering offering = default!;
        Exception? refusal = null;

        "Given a feature that offers a command and forgot its look"
            .x(() => offering = new Offering(Archive));

        "When the app starts"
            .x(() => refusal = Record.Exception(() => new OfferedLooks(offering, [])));

        "Then the error names the command"
            .x(() => refusal.ShouldBeOfType<InvalidOperationException>().Message.ShouldContain("planted.archive"));
    }

    private sealed class Offering : IItemCommands
    {
        public Offering(params IReadOnlyList<CommandName> names) => this.Names = names;

        public IReadOnlyList<CommandName> Names { get; }

        public IReadOnlyList<IUserCommand> AvailableFor(ItemsInQuestion items) => [];
    }
}
