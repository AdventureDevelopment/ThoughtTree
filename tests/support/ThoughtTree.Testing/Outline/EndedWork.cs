using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Testing.Outline;

public static class EndedWork
{
    public static object With(ScreenMessage message) => new WorkEnded(message);
}
