using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Export;

internal sealed record FileNotSaved : IWorkEnded
{
    public ScreenMessage Message => new NotSavedMessage();
}
