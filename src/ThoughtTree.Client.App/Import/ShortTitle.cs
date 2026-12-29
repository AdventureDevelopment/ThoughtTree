using System.Globalization;
using ThoughtTree.Client.App.Formatting;
using ThoughtTree.Client.App.General;
using ThoughtTree.Client.App.Markdown;

namespace ThoughtTree.Client.App.Import;

internal static class ShortTitle
{
    private const int MostCharacters = 40;

    private const string Shortened = "…";

    private const char Space = ' ';

    public static TitleText Of(string title) => new(Shorten(new TitleText(title).WithoutMarkers().Text));

    public static string Shorten(string text)
    {
        var characters = new StringInfo(text);
        if (characters.LengthInTextElements <= MostCharacters)
        {
            return text;
        }

        var start = characters.SubstringByTextElements(0, MostCharacters);
        var lastSpace = start.LastIndexOf(Space);
        return (lastSpace > 0 ? start[..lastSpace] : start) + Shortened;
    }
}
