using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.General;

internal sealed record WorkEnded(ScreenMessage Message) : IWorkEnded;
