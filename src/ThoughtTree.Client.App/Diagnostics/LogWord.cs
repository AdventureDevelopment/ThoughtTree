using System.Text;

namespace ThoughtTree.Client.App.Diagnostics;

public readonly record struct LogWord
{
    private const string UnknownText = "unknown";

    private const string PartsOfAWord = "-.";

    private readonly string? text;

    private LogWord(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        this.text = text;
    }

    public static LogWord Empty { get; } = new("");

    public static LogWord Unknown { get; } = new(UnknownText);

    public string Text => this.text ?? "";

    public static LogWord Of(string fixedWord) => IsOneWord(fixedWord) ? new(InSmallLetters(fixedWord)) : Unknown;

    public static LogWord OfCase<TCase>(TCase named)
        where TCase : struct, Enum => Of(named.ToString());

    public static LogWord Exactly(string fixedWord) => IsOneWord(fixedWord) ? new(fixedWord) : Unknown;

    public static LogWord OfType(Type type) => Exactly(type.Name);

    public override string ToString() => this.Text;

    private static bool IsOneWord(string candidate) => candidate.Length > 0 && candidate.All(sign => char.IsAsciiLetterOrDigit(sign) || PartsOfAWord.Contains(sign));

    private static string InSmallLetters(string fixedWord)
    {
        var small = new StringBuilder();
        foreach (var sign in fixedWord)
        {
            if (char.IsAsciiLetterUpper(sign) && small.Length > 0)
            {
                small.Append('-');
            }

            small.Append(char.ToLowerInvariant(sign));
        }

        return small.ToString();
    }
}
