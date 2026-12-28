using Fluxor;
using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Parts.CommandLog;

internal sealed class UserCommandLog : Listener<IUserCommand>
{
    private readonly FeatureLog log;

    public UserCommandLog(FeatureLog log, ListenerErrors errors)
        : base(errors) => this.log = log;

    protected override void Hear(IUserCommand heard, IDispatcher appStore) => this.log.Did(CommandLines.Of(heard.Name));
}
