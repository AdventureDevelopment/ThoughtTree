using System.Globalization;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Diagnostics;

internal sealed class DroppedLines
{
    private const char BeforeTheNumber = '=';

    private static readonly LogLine Line = LogLine.Named(LogWord.Of("log.dropped"));

    private int count;

    public static LoadingKey Key { get; } = new(0, "dropped");

    public LogLoading Shown { get; private set; } = new(Key);

    public static DroppedLines From(LogLoading stored)
    {
        var number = stored.Lines.LastOrDefault()?.Split(BeforeTheNumber)[^1];
        return new DroppedLines { count = int.TryParse(number, NumberStyles.None, CultureInfo.InvariantCulture, out var lines) ? lines : 0, Shown = stored };
    }

    public StoredPage Add(int lines, TimeSpan at)
    {
        this.count += lines;
        this.Shown = new LogLoading(Key);
        this.Shown.Head.Add(new LogEntry(at, Line.With(LogKeys.Lines, new ItemCount(this.count))));
        return this.Shown.Stored(this.Shown.Head);
    }
}
