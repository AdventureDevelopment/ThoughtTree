using System.Globalization;
using System.Text;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Export;

public readonly record struct ReadableFileName
{
    private const string Mark = "-UNENCRYPTED";

    private const string NameWithoutTitle = "Thought";

    private const char Separator = '-';

    private const int LongestInBytes = 255;

    private const int ZeroWidthJoiner = 0x200D;

    private const string RefusedByFileSystems = "/\\:*?\"<>|";

    private readonly string? text;

    public ReadableFileName(string text)
    {
        ArgumentNullException.ThrowIfNull(text);
        this.text = text;
    }

    public static ReadableFileName Empty { get; } = new("");

    public string Text => this.text ?? "";

    public static ReadableFileName Of(TitleText title, FormatChoice format)
    {
        var ending = Mark + format.Ending();
        var name = Shortened(SafePartOf(title.WithoutMarkers().Text), LongestInBytes - Encoding.UTF8.GetByteCount(ending));
        return new((name.Length > 0 ? name : NameWithoutTitle) + ending);
    }

    public override string ToString() => $"File name of {this.Text.Length} characters";

    private static string SafePartOf(string title)
    {
        var visible = string.Concat(title.EnumerateRunes().Where(rune => !IsHidden(rune)).Select(rune => rune.ToString()));
        var words = visible.Split([.. RefusedByFileSystems, ' ', '\u00A0', Separator], StringSplitOptions.RemoveEmptyEntries);
        return string.Join(Separator, words).TrimStart('.');
    }

    private static bool IsHidden(Rune rune) =>
        rune.Value != ZeroWidthJoiner
        && Rune.GetUnicodeCategory(rune) is UnicodeCategory.Control or UnicodeCategory.Format or UnicodeCategory.LineSeparator or UnicodeCategory.ParagraphSeparator;

    private static string Shortened(string name, int bytes)
    {
        var kept = new StringBuilder();
        var characters = StringInfo.GetTextElementEnumerator(name);
        while (characters.MoveNext())
        {
            var character = characters.GetTextElement();
            bytes -= Encoding.UTF8.GetByteCount(character);
            if (bytes < 0)
            {
                break;
            }

            kept.Append(character);
        }

        return kept.ToString();
    }
}
