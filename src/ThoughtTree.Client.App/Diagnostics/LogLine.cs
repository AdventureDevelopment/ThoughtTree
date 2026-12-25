using System.Globalization;
using ThoughtTree.Client.App.Import;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Diagnostics;

public sealed record LogLine
{
    private const double BytesPerMegabyte = 1024 * 1024;

    private readonly string text;

    private LogLine(string text) => this.text = text;

    public static LogLine Named(LogWord name) => new(name.Text);

    public LogLine With(LogWord key, LogWord word) => this.With(key, word.Text);

    public LogLine With(LogWord key, ItemCount number) => this.With(key, number.Value.ToString(CultureInfo.InvariantCulture));

    public LogLine With(LogWord key, RowNumber row) => this.With(key, row.Value.ToString(CultureInfo.InvariantCulture));

    public LogLine With(LogWord key, ByteCount size) => this.With(key, string.Create(CultureInfo.InvariantCulture, $"{size.Value / BytesPerMegabyte:0.0#}MB"));

    public LogLine With(LogWord key, TimeSpan duration) => this.With(key, string.Create(CultureInfo.InvariantCulture, $"{duration.TotalSeconds:0.0##}s"));

    public override string ToString() => this.text;

    private LogLine With(LogWord key, string value) => new($"{this.text} {key.Text}={value}");
}
