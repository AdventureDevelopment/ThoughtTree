using System.Globalization;

namespace ThoughtTree.Client.App.Diagnostics;

internal sealed class LogEntry
{
    private readonly TimeSpan first;
    private readonly LogActor actor;
    private readonly LogLine line;
    private TimeSpan last;
    private LogCount count;
    private string? text;

    public LogEntry(TimeSpan at, LogActor actor, LogLine line, LogCount times)
    {
        this.first = at;
        this.last = at;
        this.actor = actor;
        this.line = line;
        this.count = times;
    }

    public bool Repeats(LogActor actor, LogLine other) => this.actor == actor && this.line == other;

    public bool IsAfter(LogEntry other) => this.first > other.first;

    public void Repeat(TimeSpan at, LogCount times)
    {
        this.last = at;
        this.count = this.count.And(times);
        this.text = null;
    }

    public override string ToString() => this.text ??= $"{Seconds(this.first)} {LogWord.OfCase(this.actor)}.{this.line}{this.Repetition()}";

    private static string Seconds(TimeSpan time) => time.TotalSeconds.ToString("0.000", CultureInfo.InvariantCulture);

    private string Repetition()
    {
        if (this.count == LogCount.One)
        {
            return "";
        }

        var counted = string.Create(CultureInfo.InvariantCulture, $" {LogKeys.Count}={this.count.Value}");
        return Seconds(this.last) == Seconds(this.first) ? counted : $"{counted} {LogKeys.Until}={Seconds(this.last)}";
    }
}
