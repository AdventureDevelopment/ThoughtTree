using System.Globalization;

namespace ThoughtTree.Client.App.Diagnostics;

internal sealed class DroppedLines
{
    private const char BeforeTheNumber = '=';

    private LogCount count;

    public static LoadingKey Key { get; } = new(0, "dropped");

    public LogLoading Shown { get; private set; } = new(Key);

    public static DroppedLines From(LogLoading stored)
    {
        var number = stored.Lines.LastOrDefault()?.Split(BeforeTheNumber)[^1];
        return new DroppedLines { count = int.TryParse(number, NumberStyles.None, CultureInfo.InvariantCulture, out var lines) ? new LogCount(lines) : LogCount.None, Shown = stored };
    }

    public StoredPage Add(LogCount lines, TimeSpan at)
    {
        this.count = this.count.And(lines);
        this.Shown = new LogLoading(Key);
        this.Shown.Head.Add(new LogEntry(at, LogActor.App, AppLogLines.Dropped(this.count), LogCount.One));
        return this.Shown.Stored(this.Shown.Head);
    }
}
