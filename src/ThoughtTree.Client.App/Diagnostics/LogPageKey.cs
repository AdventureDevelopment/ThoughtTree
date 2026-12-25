using System.Globalization;

namespace ThoughtTree.Client.App.Diagnostics;

public readonly record struct LogPageKey
{
    private const string FormatVersion = "1";

    private const char Separator = '-';

    private readonly string? text;

    public LogPageKey(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        this.text = text;
    }

    public static LogPageKey Empty { get; } = new("");

    public string Text => this.text ?? "";

    public override string ToString() => this.Text;

    internal static LogPageKey Of(LoadingKey loading, int page) => new(string.Create(CultureInfo.InvariantCulture, $"{FormatVersion}{Separator}{loading.Number:D8}{Separator}{loading.Random}{Separator}{page:D8}"));

    internal bool IsReadable() => this.Text.Split(Separator) is [FormatVersion, var number, _, var page] && int.TryParse(number, out _) && int.TryParse(page, out _);

    internal LoadingKey Loading()
    {
        var parts = this.Text.Split(Separator);
        return new LoadingKey(int.Parse(parts[1], CultureInfo.InvariantCulture), parts[2]);
    }

    internal int Page() => int.Parse(this.Text.Split(Separator)[3], CultureInfo.InvariantCulture);
}
