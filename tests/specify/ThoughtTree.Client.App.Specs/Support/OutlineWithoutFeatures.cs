using ThoughtTree.Client.App.Outline;
using ThoughtTree.Testing;
using ThoughtTree.Testing.Diagnostics;
using ThoughtTree.Testing.Framework.Parts;
using ThoughtTree.Testing.Outline;

namespace ThoughtTree.Client.App.Specs.Support;

internal static class OutlineWithoutFeatures
{
    public static OutlineScreen StartedWith(string tree)
    {
        var clock = new SpecClock();
        var none = FeaturesInSpecs.ThrowingErrors(_ => { });
        return new OutlineScreen(clock, new CountingIds(), new TreeStart(IndentedTree.Parse(tree), new TitleText("Inbox")), SpecLog.NotKept(clock), none.Follower, none.AppEvents);
    }
}
