using LambdaTale;
using ThoughtTree.Client.App.Specs.Support;

namespace ThoughtTree.Client.App.Specs.Outline;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-105")]
public sealed class ReadingStoredEventsSpecs
{
    [Scenario]
    public void A_feature_reads_the_inbox_and_the_tutorial_from_the_start()
    {
        Device device = default!;

        "When the app starts for the first time, with the tutorial 'Welcome' and 'Ready'"
            .x(() => device = Device.FirstStart("Welcome", "Ready"));

        "Then a feature has read the inbox and both items, in the order they were stored"
            .x(() => device.TitlesAFeatureHasRead.ShouldBe(["Inbox", "Welcome", "Ready"]));
    }

    [Scenario]
    public void A_feature_reads_every_item_of_an_import_in_the_agreed_order()
    {
        Device device = default!;

        "Given a tree with 'Ideas'"
            .x(() => device = Device.FirstStart("Ideas"));

        "When the user imports 'Plan' with 'Step' and 'Goal' inside into it"
            .x(async () => await device.ImportFileAsync("Ideas", "plan.opml", """<opml><body><outline text="Plan"><outline text="Step"/><outline text="Goal"/></outline></body></opml>"""));

        "Then a feature has read the three items after what was there before"
            .x(() => device.TitlesAFeatureHasRead.ShouldBe(["Inbox", "Ideas", "Plan", "Step", "Goal"]));
    }
}
