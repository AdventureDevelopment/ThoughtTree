using System.Globalization;

namespace ThoughtTree.Client.App.Diagnostics;

public readonly record struct LogPageKey
{
    private const string FormatVersion = "1";

    private const char Separator = '-';

    private const string EightDigits = "D8";

    private readonly string? text;

    public LogPageKey(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        this.text = text;
    }

    public static LogPageKey Empty { get; } = new("");

    public string Text => this.text ?? "";

    public override string ToString() => this.Text;

    internal static LogPageKey Of(LoadingKey loading, int page) =>
        new(string.Join(Separator, FormatVersion, EightDigitsOf(loading.Number), loading.Random, EightDigitsOf(page)));

    internal PlaceInTheLog? Place() =>
        this.Text.Split(Separator) is [FormatVersion, var loading, var random, var page] && NumberIn(loading) is { } loadingNumber && NumberIn(page) is { } pageNumber
            ? new PlaceInTheLog(new LoadingKey(loadingNumber, random), pageNumber)
            : null;

    private static string EightDigitsOf(int number) => number.ToString(EightDigits, CultureInfo.InvariantCulture);

    private static int? NumberIn(string digits) => int.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, out var number) ? number : null;
}
