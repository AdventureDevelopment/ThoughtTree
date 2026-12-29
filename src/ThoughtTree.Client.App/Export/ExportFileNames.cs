using System.Globalization;
using System.Text;
using ThoughtTree.Client.App.Files;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Markdown;
using ThoughtTree.Client.App.Outline;

namespace ThoughtTree.Client.App.Export;

public static class ExportFileNames
{
    private const string Mark = "-UNENCRYPTED";

    private const string NameWithoutTitle = "Thought";

    private const char Separator = '-';

    private const int LongestInBytes = 255;

    private const string RefusedByFileSystems = "/\\:*?\"<>|";

    extension(ReadableFileName)
    {
        public static ReadableFileName Of(TitleText title, FormatChoice format)
        {
            var ending = Mark + format.Ending();
            var name = Shortened(SafePartOf(title.WithoutMarkers().Text), LongestInBytes - Encoding.UTF8.GetByteCount(ending));
            return new ReadableFileName((name.Length > 0 ? name : NameWithoutTitle) + ending);
        }
    }

    private static string SafePartOf(string title)
    {
        var visible = VisibleCharacters.Joined(VisibleCharacters.In(title));
        var words = visible.Split([.. RefusedByFileSystems, ' ', '\u00A0', Separator], StringSplitOptions.RemoveEmptyEntries);
        return string.Join(Separator, words).TrimStart('.');
    }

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
