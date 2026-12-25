namespace ThoughtTree.Client.App.Diagnostics;

public sealed record UserInput(InputKind Kind, LogWord Part, RowNumber? Row, TimeSpan Waited, KeyRepeat Repeat)
{
    private static readonly TimeSpan LongEnoughToTell = TimeSpan.FromMilliseconds(100);

    public LogLine DescribeIn(LogLine line)
    {
        var described = line.With(LogKeys.By, KindWord(this.Kind)).With(LogKeys.On, this.Part);
        described = this.Row is { } row ? described.With(LogKeys.Row, row) : described;
        return this.Waited >= LongEnoughToTell ? described.With(LogKeys.Waited, this.Waited) : described;
    }

    internal static LogWord KindWord(InputKind kind) => kind switch
    {
        InputKind.Tap => Kinds.Tap,
        InputKind.Click => Kinds.Click,
        InputKind.Key => Kinds.Key,
        InputKind.Drag => Kinds.Drag,
        InputKind.Touch => Kinds.Touch,
        InputKind.Wheel => Kinds.Wheel,
    };

    private static class Kinds
    {
        public static LogWord Tap { get; } = LogWord.Of(nameof(Tap));

        public static LogWord Click { get; } = LogWord.Of(nameof(Click));

        public static LogWord Key { get; } = LogWord.Of(nameof(Key));

        public static LogWord Drag { get; } = LogWord.Of(nameof(Drag));

        public static LogWord Touch { get; } = LogWord.Of(nameof(Touch));

        public static LogWord Wheel { get; } = LogWord.Of(nameof(Wheel));
    }
}
