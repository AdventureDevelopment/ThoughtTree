using Fluxor;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Outline;

internal sealed class TreeLog : Listener<TreeWritten>
{
    private readonly FeatureLog log;

    public TreeLog(FeatureLog log, ListenerErrors errors)
        : base(errors) => this.log = log;

    protected override void Hear(TreeWritten heard, IDispatcher appStore) => this.log.TellCounted(TreeLines.Of(heard.Events.Kind), heard.Events.Times.ForTheLog());
}
