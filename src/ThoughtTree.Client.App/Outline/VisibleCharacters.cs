using System.Globalization;
using System.Text;

namespace ThoughtTree.Client.App.Outline;

internal static class VisibleCharacters
{
    private const int ZeroWidthJoiner = 0x200D;

    public static IEnumerable<Rune> In(string text) => text.EnumerateRunes().Where(IsVisibleOrJoinsVisibleOnes);

    public static string Joined(IEnumerable<Rune> characters) => string.Concat(characters.Select(rune => rune.ToString()));

    private static bool IsVisibleOrJoinsVisibleOnes(Rune rune) =>
        rune.Value == ZeroWidthJoiner
        || Rune.GetUnicodeCategory(rune) is not (UnicodeCategory.Control or UnicodeCategory.Format or UnicodeCategory.LineSeparator or UnicodeCategory.ParagraphSeparator);
}
