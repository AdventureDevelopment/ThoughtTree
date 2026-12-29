using Fluxor;
using LambdaTale;
using Microsoft.Extensions.DependencyInjection;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Client.App.Specs.Support;
using ThoughtTree.Domain.Outline;
using ThoughtTree.Testing;
using ThoughtTree.Testing.Diagnostics;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Client.App.Specs.General;

[Trait("Intent", "Specify")]
[Trait("ADR", "ADR-002")]
public sealed class HearingAChangedTreeSpecs
{
    [Scenario]
    public void A_feature_hears_a_change_of_the_tree_together_with_the_changed_tree()
    {
        var clock = new SpecClock();
        var changes = new HeardChanges();
        SpecApp app = default!;

        "Given an app that started with 'Ideas' and has a feature that listens to changes of the tree"
            .x(() => app = new SpecApp(clock, new TreeStart(IndentedTree.Parse("Ideas"), new TitleText("Inbox")), SpecLog.NotKept(clock), new FakeReadableFiles(), changes));

        "When 'Ideas' is renamed to 'Plans'"
            .x(() =>
            {
                app.Screen.SelectFirst();
                app.Screen.Open();
                app.Screen.Type(new TitleText("Plans"));
                app.Screen.Done();
            });

        "Then the feature heard this one change, with 'Plans' in its tree"
            .x(() => TitlesIn(changes.Trees.ShouldHaveSingleItem()).ShouldContain("Plans"));
    }

    private static IEnumerable<string> TitlesIn(Tree tree) => tree.ChildrenOf(null).Select(item => tree.Get(item).Title.Text);

    private sealed class HeardChanges : IAppPart
    {
        public List<Tree> Trees { get; } = [];

        public void Register(PartsRegistry parts) => parts.Hears(typeof(HearingChanges)).Services.AddSingleton(this);
    }

    private sealed class HearingChanges : Listener<TreeWritten>
    {
        private readonly HeardChanges changes;

        public HearingChanges(HeardChanges changes, ListenerErrors errors)
            : base(errors) => this.changes = changes;

        protected override void Hear(TreeWritten heard, IDispatcher appStore) => this.changes.Trees.Add(heard.Tree);
    }
}
