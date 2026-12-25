using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Testing.Diagnostics;

public static class SpecLog
{
    private static readonly AppBuild Build = new(AppPlace.Unknown, LogWord.Unknown, LogWord.Unknown);

    public static ActionLog NotKept(TimeProvider time) => new(new AppLog(time, new CountingIds(), new FakeLogStore(), Build), new FakePageReports());
}
