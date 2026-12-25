using System.Globalization;

namespace ThoughtTree.Client.App.Diagnostics;

public sealed record LogLine
{
    private const double BytesPerMegabyte = 1024 * 1024;

    private readonly string text;

    private LogLine(string text) => this.text = text;

    public LogLine With(LogWord key, LogWord word) => this.With(key, word.Text);

    public LogLine With(LogWord key, LogCount number) => this.With(key, number.Value.ToString(CultureInfo.InvariantCulture));

    public LogLine With(LogWord key, LogSize size) => this.With(key, string.Create(CultureInfo.InvariantCulture, $"{size.Bytes / BytesPerMegabyte:0.0#}MB"));

    public LogLine With(LogWord key, TimeSpan duration) => this.With(key, string.Create(CultureInfo.InvariantCulture, $"{duration.TotalSeconds:0.0##}s"));

    public override string ToString() => this.text;

    internal static LogLine Of(string areaAndAction) => new(areaAndAction);

    private LogLine With(LogWord key, string value) => new($"{this.text} {key.Text}={value}");
}
