using Fluxor;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Outline;

internal sealed class MessageLog : Listener<IWorkEnded>
{
    private readonly FeatureLog log;

    public MessageLog(FeatureLog log, ListenerErrors errors)
        : base(errors) => this.log = log;

    protected override void Hear(IWorkEnded heard, IDispatcher appStore) => this.log.Tell(MessageLines.Of(heard.Message));
}
