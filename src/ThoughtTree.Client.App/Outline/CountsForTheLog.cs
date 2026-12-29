using ThoughtTree.Client.App.Diagnostics;
using ThoughtTree.Client.App.General;

namespace ThoughtTree.Client.App.Outline;

internal static class CountsForTheLog
{
    public static LogCount ForTheLog(this ItemCount count) => new(count.Value);
}
