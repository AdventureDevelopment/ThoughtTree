using System.Globalization;

namespace ThoughtTree.Client.App.Diagnostics;

internal sealed class LogEntry
{
    private readonly TimeSpan first;
    private readonly LogLine line;
    private TimeSpan last;
    private int count;
    private string? text;

    public LogEntry(TimeSpan at, LogLine line, int count = 1)
    {
        this.first = at;
        this.last = at;
        this.line = line;
        this.count = count;
    }

    public bool Repeats(LogLine other) => this.line == other;

    public bool IsAfter(LogEntry other) => this.first > other.first;

    public void Repeat(TimeSpan at, int times)
    {
        this.last = at;
        this.count += times;
        this.text = null;
    }

    public override string ToString() => this.text ??= $"{Seconds(this.first)} {this.line}{this.Repetition()}";

    private static string Seconds(TimeSpan time) => time.TotalSeconds.ToString("0.000", CultureInfo.InvariantCulture);

    private string Repetition()
    {
        if (this.count == 1)
        {
            return "";
        }

        var counted = string.Create(CultureInfo.InvariantCulture, $" {LogKeys.Count}={this.count}");
        return Seconds(this.last) == Seconds(this.first) ? counted : $"{counted} {LogKeys.Until}={Seconds(this.last)}";
    }
}
