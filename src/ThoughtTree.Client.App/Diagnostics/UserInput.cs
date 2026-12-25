namespace ThoughtTree.Client.App.Diagnostics;

public sealed record UserInput(InputKind Kind, LogWord Part, RowNumber? Row, TimeSpan Waited, KeyRepeat Repeat)
{
    private static readonly TimeSpan LongEnoughToTell = TimeSpan.FromMilliseconds(100);

    public LogLine DescribeIn(LogLine line)
    {
        var described = line.With(LogKeys.By, LogWord.OfCase(this.Kind)).With(LogKeys.On, this.Part);
        described = this.Row is { } row ? described.With(LogKeys.Row, new LogCount(row.Value)) : described;
        return this.Waited >= LongEnoughToTell ? described.With(LogKeys.Waited, this.Waited) : described;
    }
}
