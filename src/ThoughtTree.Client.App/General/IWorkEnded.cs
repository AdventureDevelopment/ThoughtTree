using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.General;

internal interface IWorkEnded : IAppEvent
{
    public ScreenMessage Message { get; }
}
