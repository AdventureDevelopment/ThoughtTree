using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-066")]
public sealed class StartingWithTheInboxSpecs
{
    [Scenario]
    public void D_68_A_first_start_shows_the_inbox_last_at_the_top_level()
    {
        Device device = default!;

        "When the app starts for the first time with a tutorial of the lessons 'Welcome' and 'Ready'"
            .x(() => device = Device.FirstStart("Welcome", "Ready"));

        "Then the inbox stands last at the top level, after the tutorial"
            .x(() => device.OutlineWithInbox.ShouldBe("- Welcome\n- Ready\n- Inbox"));
    }

    [Scenario]
    public void D_68_The_tree_is_not_named_after_its_inbox()
    {
        Device device = default!;

        "When the app starts with an empty tutorial"
            .x(() => device = new Device());

        "Then the tree has no name yet, although its inbox is its only item"
            .x(() => device.TreeName.ShouldBe(""));
    }
}
