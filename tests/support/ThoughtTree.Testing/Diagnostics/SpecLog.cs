using ThoughtTree.Client.App.Diagnostics;

namespace ThoughtTree.Testing.Diagnostics;

public static class SpecLog
{
    public static ActionLog NotKept(TimeProvider time) => new(new AppLog(time, new CountingIds(), new FakeLogStore()), new FakePageReports());
}
