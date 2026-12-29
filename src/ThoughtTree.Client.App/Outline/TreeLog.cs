using Fluxor;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Outline;

internal sealed class TreeLog : Listener<TreeWritten>
{
    private readonly FeatureLog log;
    private readonly TreeLines lines;

    public TreeLog(FeatureLog log, TreeLines lines, ListenerErrors errors)
        : base(errors)
    {
        this.log = log;
        this.lines = lines;
    }

    protected override void Hear(TreeWritten heard, IDispatcher appStore) => this.log.TellCounted(this.lines.Of(heard.Events.Kind), heard.Events.Times.ForTheLog());
}
