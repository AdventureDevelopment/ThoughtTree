using System.Globalization;

namespace ThoughtTree.Client.App.Diagnostics;

public readonly record struct LogBlockKey
{
    private const string FormatVersion = "1";

    private const char Separator = '-';

    private const string EightDigits = "D8";

    private readonly string? text;

    public LogBlockKey(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        this.text = text;
    }

    public static LogBlockKey Empty { get; } = new("");

    public string Text => this.text ?? "";

    public override string ToString() => this.Text;

    internal static LogBlockKey Of(AppRunKey run, int block) =>
        new(string.Join(Separator, FormatVersion, EightDigitsOf(run.Number), run.Random, EightDigitsOf(block)));

    internal PlaceInTheLog? Place() =>
        this.Text.Split(Separator) is [FormatVersion, var run, var random, var block] && NumberIn(run) is { } runNumber && NumberIn(block) is { } blockNumber
            ? new PlaceInTheLog(new AppRunKey(runNumber, random), blockNumber)
            : null;

    private static string EightDigitsOf(int number) => number.ToString(EightDigits, CultureInfo.InvariantCulture);

    private static int? NumberIn(string digits) => int.TryParse(digits, NumberStyles.None, CultureInfo.InvariantCulture, out var number) ? number : null;
}
