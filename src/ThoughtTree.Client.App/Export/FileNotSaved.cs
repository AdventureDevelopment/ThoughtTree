using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Export;

internal sealed record FileNotSaved : IWorkEnded
{
    public ScreenMessage Message => new NotSavedMessage();
}
