using System.Globalization;
using System.Text;
using ThoughtTree.Client.App.Outline;
using ThoughtTree.Domain.Outline;

namespace ThoughtTree.Client.App.Import;

internal static class FileTitle
{
    public static string Of(ChosenFileName file, TitleText unnamed)
    {
        var visible = Path.GetFileNameWithoutExtension(file.Text).EnumerateRunes().Where(IsVisible).Take(Title.Longest.Characters);
        var title = string.Concat(visible.Select(rune => rune.ToString())).Trim();
        return title.Length > 0 ? title : unnamed.Text;
    }

    private static bool IsVisible(Rune rune) =>
        Rune.GetUnicodeCategory(rune) is not (UnicodeCategory.Control or UnicodeCategory.Format or UnicodeCategory.LineSeparator or UnicodeCategory.ParagraphSeparator);
}
