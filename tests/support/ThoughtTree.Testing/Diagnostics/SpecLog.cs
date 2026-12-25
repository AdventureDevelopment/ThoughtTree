using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Testing.Diagnostics;

public static class SpecLog
{
    private static readonly AppBuild Build = new(AppPlace.Unknown, LogWord.Unknown, LogWord.Unknown);

    public static FeatureLog NotKept(TimeProvider time)
    {
        var log = new AppLog(time, new CountingIds(), new FakeLogStore(), Build);
        var pictures = new PictureLog(log, new FakePageReports());
        return new FeatureLog(log, new ActionLog(log, pictures, new FakeInputCause()), pictures);
    }
}
